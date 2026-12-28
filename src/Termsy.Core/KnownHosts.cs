namespace Termsy.Core;

public sealed record KnownHostEntry(string Address, int Port, string Algorithm, string Key, string Fingerprint);

/// <summary>User-facing management of trusted server keys. Secrets are never stored here.</summary>
public interface IKnownHostStore
{
    Task<IReadOnlyList<KnownHostEntry>> ListAsync(CancellationToken cancellationToken = default);
    Task RemoveAsync(string address, int port, CancellationToken cancellationToken = default);
    Task ClearAsync(CancellationToken cancellationToken = default);
}
