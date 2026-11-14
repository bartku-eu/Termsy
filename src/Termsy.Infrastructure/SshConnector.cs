using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Renci.SshNet;
using Renci.SshNet.Common;
using Termsy.Core;
namespace Termsy.Infrastructure;

public sealed class SshConnector(IHostKeyVerifier verifier) : ISshConnector
{
    public async Task<ISshSession> ConnectAsync(Host host,string? secret,TerminalSize size,Func<HostKeyChallenge,CancellationToken,Task<bool>> approveUnknown,TimeSpan timeout,CancellationToken cancellationToken=default)
    {
        size.Validate();
        if(!Workspace.Valid(host.Name,host.Address,host.User,host.Port.ToString())||host.Auth is not ("Password" or "Key")||timeout<TimeSpan.FromMilliseconds(100)||timeout>TimeSpan.FromMinutes(5))throw new ArgumentException("Invalid SSH connection options.");
        ArgumentNullException.ThrowIfNull(approveUnknown);cancellationToken.ThrowIfCancellationRequested();
        // An outer worker also covers synchronous key parsing, PTY creation and host-key callbacks.
        return await Task.Run(async()=> {
            using var deadline=CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);deadline.CancelAfter(timeout);
            PrivateKeyFile? key=null;AuthenticationMethod? auth=null;SshClient? client=null;ConnectionInfo? info=null;Exception? verificationError=null;byte[]? trustedKey=null;string? trustedAlgorithm=null;
            try {
                if(host.Auth=="Key") {
                    try {key=string.IsNullOrEmpty(secret)?new PrivateKeyFile(host.KeyPath!):new PrivateKeyFile(host.KeyPath!,secret);}
                    catch(Exception e) when(e is IOException or UnauthorizedAccessException or SshException or ArgumentException or System.Security.Cryptography.CryptographicException) {throw new SshFailureException(SshFailureKind.InvalidKey);}
                    auth=new PrivateKeyAuthenticationMethod(host.User,key);
                } else auth=new PasswordAuthenticationMethod(host.User,secret??string.Empty);
                secret=null;
                info=new ConnectionInfo(host.Address,host.Port,host.User,auth) {Timeout=timeout,Encoding=System.Text.Encoding.UTF8};
                client=new SshClient(info) {KeepAliveInterval=TimeSpan.FromSeconds(30)};
                EventHandler<HostKeyEventArgs> verify=(_,e)=> {
                    e.CanTrust=false;
                    if(trustedKey is not null) {e.CanTrust=trustedAlgorithm==e.HostKeyName&&System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(trustedKey,e.HostKey);return;}
                    try {verifier.VerifyAsync(host.Address,host.Port,e.HostKeyName,e.HostKey,approveUnknown,deadline.Token).GetAwaiter().GetResult();e.CanTrust=!deadline.IsCancellationRequested;if(e.CanTrust){trustedKey=e.HostKey.ToArray();trustedAlgorithm=e.HostKeyName;}}
                    catch(Exception error) {verificationError=error;}
                };
                client.HostKeyReceived+=verify;
                var connectingClient=client;
                using var abort=deadline.Token.Register(()=> {try {connectingClient.Dispose();}catch(ObjectDisposedException){}});
                await client.ConnectAsync(deadline.Token).ConfigureAwait(false);
                deadline.Token.ThrowIfCancellationRequested();
                PinRekeys(client,trustedAlgorithm!,trustedKey!);client.HostKeyReceived-=verify;
                var shell=client.CreateShellStream("xterm-256color",(uint)size.Columns,(uint)size.Rows,0,0,16384);
                abort.Dispose();deadline.Token.ThrowIfCancellationRequested();
                var session=new Session(client,info,auth,key,shell);client=null;info=null;auth=null;key=null;
                return (ISshSession)session;
            } catch(Exception error) {
                if(cancellationToken.IsCancellationRequested)throw new OperationCanceledException(cancellationToken);
                if(verificationError is not null and not OperationCanceledException)System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(verificationError).Throw();
                if(deadline.IsCancellationRequested||error is SshOperationTimeoutException)throw new SshFailureException(SshFailureKind.Timeout);
                if(verificationError is not null)System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(verificationError).Throw();
                if(error is SshFailureException)throw;
                throw new SshFailureException(error is SshAuthenticationException?SshFailureKind.Authentication:error is SocketException or SshConnectionException?SshFailureKind.Network:SshFailureKind.Protocol);
            } finally {client?.Dispose();auth?.Dispose();key?.Dispose();}
        },cancellationToken).ConfigureAwait(false);
    }
    static void PinRekeys(SshClient client,string algorithm,byte[] key)
    {client.HostKeyReceived+=(_,e)=>e.CanTrust=e.HostKeyName==algorithm&&System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(key,e.HostKey);}
    sealed class Session : ISshSession
    {
        readonly SshClient client;readonly ConnectionInfo info;readonly AuthenticationMethod auth;readonly PrivateKeyFile? key;readonly ShellStream shell;
        readonly Channel<ReadOnlyMemory<byte>> output=Channel.CreateBounded<ReadOnlyMemory<byte>>(new BoundedChannelOptions(64){SingleReader=true,SingleWriter=true});
        readonly SemaphoreSlim io=new(1,1);readonly Task pump;int disposed,ended,resourcesDisposed,closeSignaled,connectionFailed;
        public bool IsConnected=>Volatile.Read(ref disposed)==0&&Volatile.Read(ref ended)==0&&client.IsConnected;
        public Session(SshClient client,ConnectionInfo info,AuthenticationMethod auth,PrivateKeyFile? key,ShellStream shell)
        {
            this.client=client;this.info=info;this.auth=auth;this.key=key;this.shell=shell;
            client.ErrorOccurred+=(_,_)=>SignalClosed(true);
            shell.ErrorOccurred+=(_,_)=>SignalClosed(true);
            shell.Closed+=(_,_)=>SignalClosed(false);
            pump=Task.Run(()=> {
                Exception? failure=null;
                try {var buffer=new byte[16384];int count;while((count=shell.Read(buffer,0,buffer.Length))>0) {if(!output.Writer.TryWrite(buffer.AsMemory(0,count).ToArray()))throw new SshFailureException(SshFailureKind.OutputOverflow);}}
                catch(Exception e) {if(Volatile.Read(ref disposed)==0)failure=e is SshFailureException?e:new SshFailureException(SshFailureKind.Network);}
                finally {Interlocked.Exchange(ref ended,1);if(Volatile.Read(ref disposed)==0&&Volatile.Read(ref connectionFailed)!=0)failure=new SshFailureException(SshFailureKind.Network);output.Writer.TryComplete(failure);DisposeResources();}
            });
        }
        void SignalClosed(bool failed)
        {
            if(failed)Interlocked.Exchange(ref connectionFailed,1);
            if(Interlocked.Exchange(ref closeSignaled,1)!=0)return;
            // SSH.NET can leave Read waiting after a transport error. Unblock on a worker,
            // never synchronously dispose a channel from the SSH receive thread.
            _=Task.Run(()=>{try{shell.Dispose();}catch(ObjectDisposedException){}catch(SshException){}});
        }
        public async IAsyncEnumerable<ReadOnlyMemory<byte>> ReadAllAsync([EnumeratorCancellation]CancellationToken cancellationToken=default)
        {await foreach(var bytes in output.Reader.ReadAllAsync(cancellationToken).ConfigureAwait(false))yield return bytes;}
        public Task WriteAsync(ReadOnlyMemory<byte> bytes,CancellationToken cancellationToken=default)
        {
            if(bytes.Length>65536)throw new ArgumentOutOfRangeException(nameof(bytes));var copy=bytes.ToArray();
            return PerformAsync(()=>{shell.Write(copy,0,copy.Length);shell.Flush();},cancellationToken);
        }
        public Task ResizeAsync(TerminalSize size,CancellationToken cancellationToken=default) {size.Validate();return PerformAsync(()=>shell.ChangeWindowSize((uint)size.Columns,(uint)size.Rows,0,0),cancellationToken);}
        async Task PerformAsync(Action action,CancellationToken ct)
        {
            await io.WaitAsync(ct).ConfigureAwait(false);
            try {ObjectDisposedException.ThrowIf(Volatile.Read(ref disposed)!=0,this);await Task.Run(action,ct).ConfigureAwait(false);}
            catch(Exception e) when(e is SshException or IOException or ObjectDisposedException) {throw new SshFailureException(SshFailureKind.Network);}
            finally {io.Release();}
        }
        public async ValueTask DisposeAsync()
        {
            if(Interlocked.Exchange(ref disposed,1)!=0)return;
            // Dispose unblocks a blocking ShellStream read; never wait for the pump first.
            await Task.Run(DisposeResources).ConfigureAwait(false);await pump.ConfigureAwait(false);
            await io.WaitAsync().ConfigureAwait(false);
            io.Release();
        }
        void DisposeResources()
        {
            if(Interlocked.Exchange(ref resourcesDisposed,1)!=0)return;
            try {shell.Dispose();}finally {try {client.Dispose();}finally {auth.Dispose();key?.Dispose();}}
        }
    }
}
