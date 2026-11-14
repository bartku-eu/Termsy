using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Termsy.Core;
using Termsy.Infrastructure;
using Xunit;
namespace Termsy.Tests;
public class SshTests : IDisposable
{
    readonly string directory=Path.Combine(Path.GetTempPath(),"TermsySshTests",Guid.NewGuid().ToString("N"));
    public void Dispose(){if(Directory.Exists(directory))Directory.Delete(directory,true);}
    static Task<bool> Yes(HostKeyChallenge key,CancellationToken ct)=>Task.FromResult(true);
    [Fact] public async Task UnknownRequiresApprovalKnownDoesNotAndChangeIsRejected()
    {
        var store=new KnownHostStore(directory);var key=RandomNumberGenerator.GetBytes(32);var calls=0;
        Task<bool> Approve(HostKeyChallenge challenge,CancellationToken ct){calls++;Assert.StartsWith("SHA256:",challenge.Fingerprint);return Task.FromResult(true);}
        await store.VerifyAsync("Example.COM",22,"ssh-ed25519",key,Approve);
        await new KnownHostStore(directory).VerifyAsync("example.com",22,"ssh-ed25519",key,Approve);Assert.Equal(1,calls);
        var original=await File.ReadAllTextAsync(Path.Combine(directory,"known-hosts.json"));
        await Assert.ThrowsAsync<HostKeyChangedException>(()=>store.VerifyAsync("example.com",22,"ssh-ed25519",RandomNumberGenerator.GetBytes(32),Approve));
        Assert.Equal(original,await File.ReadAllTextAsync(Path.Combine(directory,"known-hosts.json")));Assert.Equal(1,calls);
    }
    [Fact] public async Task DenialAndCancelledApprovalNeverStoreTrust()
    {
        var store=new KnownHostStore(directory);var key=new byte[]{1,2,3};
        var error=await Assert.ThrowsAsync<SshFailureException>(()=>store.VerifyAsync("localhost",22,"test-key",key,(_,_)=>Task.FromResult(false)));Assert.Equal(SshFailureKind.HostKeyRejected,error.Kind);
        using var cts=new CancellationTokenSource(80);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>store.VerifyAsync("localhost",22,"test-key",key,(_,_)=>new TaskCompletionSource<bool>().Task,cts.Token));
        Assert.False(File.Exists(Path.Combine(directory,"known-hosts.json")));
    }
    [Fact] public async Task PortIsPartOfTrustAndCorruptDataFailsClosed()
    {
        var store=new KnownHostStore(directory);var calls=0;Task<bool> Accept(HostKeyChallenge _,CancellationToken ct){calls++;return Task.FromResult(true);}
        await store.VerifyAsync("localhost",22,"key",new byte[]{1},Accept);await store.VerifyAsync("localhost",2222,"key",new byte[]{2},Accept);Assert.Equal(2,calls);
        await File.WriteAllTextAsync(Path.Combine(directory,"known-hosts.json"),"corrupt");await Assert.ThrowsAsync<InvalidDataException>(()=>store.VerifyAsync("localhost",22,"key",new byte[]{1},Yes));
    }
    [Fact] public async Task SilentLoopbackPeerCanBeCancelledAndTimesOut()
    {
        using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var host=new Host("Fixture","127.0.0.1","tester",((IPEndPoint)listener.LocalEndpoint).Port);
        var connector=new SshConnector(new KnownHostStore(directory));using var ct=new CancellationTokenSource(150);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>connector.ConnectAsync(host,"ephemeral",new(80,24),Yes,TimeSpan.FromSeconds(3),ct.Token));
        var error=await Assert.ThrowsAsync<SshFailureException>(()=>connector.ConnectAsync(host,"ephemeral",new(80,24),Yes,TimeSpan.FromMilliseconds(200)));Assert.Equal(SshFailureKind.Timeout,error.Kind);
    }
    [LocalSshFact] public async Task PasswordPtyRawAnsiUnicodeCtrlCResizeAndPrivateKey()
    {
        await using var server=await Server.StartAsync();var store=new KnownHostStore(directory);var connector=new SshConnector(store);
        var host=new Host("Fixture","127.0.0.1","termsy-test",server.Port);
        await using(var session=await connector.ConnectAsync(host,server.Password,new(80,24),Yes,TimeSpan.FromSeconds(8))) {
            await using var output=session.ReadAllAsync(new CancellationTokenSource(TimeSpan.FromSeconds(5)).Token).GetAsyncEnumerator();
            Assert.Contains("\u001b[32mready ą",await ReadUntil(output,"\r\n"));
            await session.WriteAsync(Encoding.UTF8.GetBytes("hello ✓"));Assert.Contains("hello ✓",await ReadUntil(output,"✓"));
            await session.WriteAsync(new byte[]{3});Assert.Contains("^C",await ReadUntil(output,"\r\n"));
            await session.ResizeAsync(new(100,35));Assert.Contains("resize:100,35",await ReadUntil(output,"\r\n"));
        }
        var keyPath=Path.Combine(directory,"test-key.pem");await File.WriteAllTextAsync(keyPath,server.EncryptedKey);
        await using var keySession=await connector.ConnectAsync(host with {Auth="Key",KeyPath=keyPath},"test-passphrase",new(80,24),(_,_)=>throw new Exception("Known key should not prompt"),TimeSpan.FromSeconds(8));Assert.True(keySession.IsConnected);
    }
    [LocalSshFact] public async Task RejectedAndChangedHostKeysAndBadPasswordFail()
    {
        await using var server=await Server.StartAsync();var host=new Host("Fixture","127.0.0.1","termsy-test",server.Port);var store=new KnownHostStore(directory);var connector=new SshConnector(store);
        var denied=await Assert.ThrowsAsync<SshFailureException>(()=>connector.ConnectAsync(host,server.Password,new(80,24),(_,_)=>Task.FromResult(false),TimeSpan.FromSeconds(8)));Assert.Equal(SshFailureKind.HostKeyRejected,denied.Kind);
        var timed=await Assert.ThrowsAsync<SshFailureException>(()=>connector.ConnectAsync(host,server.Password,new(80,24),(_,_)=>new TaskCompletionSource<bool>().Task,TimeSpan.FromSeconds(1)));Assert.Equal(SshFailureKind.Timeout,timed.Kind);
        var bad=await Assert.ThrowsAsync<SshFailureException>(()=>connector.ConnectAsync(host,"incorrect",new(80,24),Yes,TimeSpan.FromSeconds(8)));Assert.Equal(SshFailureKind.Authentication,bad.Kind);
        var path=Path.Combine(directory,"known-hosts.json");using var doc=JsonDocument.Parse(await File.ReadAllTextAsync(path));var algorithm=doc.RootElement.GetProperty("Entries")[0].GetProperty("Algorithm").GetString();
        await File.WriteAllTextAsync(path,JsonSerializer.Serialize(new{Schema=1,Entries=new[]{new{Address="127.0.0.1",Port=server.Port,Algorithm=algorithm,Key=Convert.ToBase64String(new byte[]{8,9})}}}));
        await Assert.ThrowsAsync<HostKeyChangedException>(()=>connector.ConnectAsync(host,server.Password,new(80,24),Yes,TimeSpan.FromSeconds(8)));
    }
    [LocalSshFact] public async Task SessionsAreIndependentCanReconnectAndSurvivePeerShutdownWithoutHanging()
    {
        await using var server=await Server.StartAsync();var host=new Host("Fixture","127.0.0.1","termsy-test",server.Port);var connector=new SshConnector(new KnownHostStore(directory));
        var first=await connector.ConnectAsync(host,server.Password,new(80,24),Yes,TimeSpan.FromSeconds(5));
        await using var second=await connector.ConnectAsync(host,server.Password,new(90,30),Yes,TimeSpan.FromSeconds(5));
        await first.DisposeAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(2));Assert.True(second.IsConnected);
        await using var reconnected=await connector.ConnectAsync(host,server.Password,new(80,24),Yes,TimeSpan.FromSeconds(5));Assert.True(reconnected.IsConnected);
        await server.DisposeAsync();using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(3));
        try {await foreach(var _ in second.ReadAllAsync(timeout.Token)){} }catch(SshFailureException){}
        Assert.False(second.IsConnected);
    }
    static async Task<string> ReadUntil(IAsyncEnumerator<ReadOnlyMemory<byte>> output,string marker)
    {
        var decoder=Encoding.UTF8.GetDecoder();var text=new StringBuilder();
        while(await output.MoveNextAsync()){var chars=new char[Encoding.UTF8.GetMaxCharCount(output.Current.Length)];var count=decoder.GetChars(output.Current.Span,chars,false);text.Append(chars,0,count);if(text.ToString().Contains(marker))return text.ToString();}throw new IOException("Fixture ended early.");
    }
    internal sealed class LocalSshFactAttribute : FactAttribute {public LocalSshFactAttribute(){if(string.IsNullOrEmpty(Environment.GetEnvironmentVariable("TERMSY_TEST_NODE")))Skip="Set TERMSY_TEST_NODE to explicitly enable isolated loopback SSH fixture.";}}
    internal sealed class Server : IAsyncDisposable
    {
        readonly Process process;public int Port;public string Password=Guid.NewGuid().ToString("N");public string EncryptedKey="";
        Server(Process process)=>this.process=process;
        public static async Task<Server> StartAsync()
        {
            var root=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../../"));
            var start=new ProcessStartInfo(Environment.GetEnvironmentVariable("TERMSY_TEST_NODE")!) {UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true};
            start.ArgumentList.Add(Path.Combine(root,"tests","ssh-server.cjs"));start.ArgumentList.Add(Path.Combine(root,".local","ssh-tests","node_modules","ssh2"));
            var fixture=new Server(new Process{StartInfo=start});using var key=RSA.Create(2048);fixture.EncryptedKey=key.ExportEncryptedPkcs8PrivateKeyPem("test-passphrase",new PbeParameters(PbeEncryptionAlgorithm.Aes256Cbc,HashAlgorithmName.SHA256,10000));
            try {fixture.process.Start();await fixture.process.StandardInput.WriteLineAsync(JsonSerializer.Serialize(new{password=fixture.Password,clientKey=key.ExportRSAPrivateKeyPem()}));
                var line=await fixture.process.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(10));if(line is null)throw new IOException("Loopback fixture did not start.");
                using var json=JsonDocument.Parse(line);fixture.Port=json.RootElement.GetProperty("port").GetInt32();return fixture;
            }catch{await fixture.DisposeAsync();throw;}
        }
        bool disposed;
        public ValueTask DisposeAsync(){if(disposed)return ValueTask.CompletedTask;disposed=true;try{if(!process.HasExited)process.Kill(true);}catch(InvalidOperationException){}process.Dispose();return ValueTask.CompletedTask;}
    }
}
