namespace Termsy.Core;

public enum SshFailureKind { Network, Timeout, Authentication, HostKeyRejected, HostKeyChanged, InvalidKey, Protocol, OutputOverflow }
public class SshFailureException : Exception
{
    public SshFailureKind Kind { get; }
    public SshFailureException(SshFailureKind kind) : base("SSH: "+kind) => Kind=kind;
}
public record HostKeyChallenge(string Address,int Port,string Algorithm,string Fingerprint);
public sealed class HostKeyChangedException : SshFailureException
{
    public HostKeyChallenge Current { get; }
    public string PreviousFingerprint { get; }
    public HostKeyChangedException(HostKeyChallenge current,string previous) : base(SshFailureKind.HostKeyChanged) {Current=current;PreviousFingerprint=previous;}
}
public interface IHostKeyVerifier
{
    Task VerifyAsync(string address,int port,string algorithm,ReadOnlyMemory<byte> publicKey,Func<HostKeyChallenge,CancellationToken,Task<bool>> approveUnknown,CancellationToken cancellationToken=default);
}
public readonly record struct TerminalSize(int Columns,int Rows)
{
    public void Validate() {if(Columns is <1 or >1000 || Rows is <1 or >1000)throw new ArgumentOutOfRangeException(nameof(Columns));}
}
public interface ISshSession : IAsyncDisposable
{
    bool IsConnected { get; }
    IAsyncEnumerable<ReadOnlyMemory<byte>> ReadAllAsync(CancellationToken cancellationToken=default);
    Task WriteAsync(ReadOnlyMemory<byte> bytes,CancellationToken cancellationToken=default);
    Task ResizeAsync(TerminalSize size,CancellationToken cancellationToken=default);
}
public interface ISshConnector
{
    // The password/passphrase is transient and must never be serialized or logged.
    Task<ISshSession> ConnectAsync(Host host,string? secret,TerminalSize size,Func<HostKeyChallenge,CancellationToken,Task<bool>> approveUnknown,TimeSpan timeout,CancellationToken cancellationToken=default);
}
