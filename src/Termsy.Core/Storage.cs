namespace Termsy.Core;
public record CatalogData(IReadOnlyList<Host> Hosts, IReadOnlyList<Guid> PendingSecretDeletes)
{
    public static CatalogData Empty => new(Array.Empty<Host>(),Array.Empty<Guid>());
}
public interface IHostRepository
{
    Task<CatalogData> LoadAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(CatalogData data, CancellationToken cancellationToken = default);
}
public interface ISecretStore
{
    Task StoreAsync(Guid id, string secret, CancellationToken cancellationToken = default);
    Task<string?> ReadAsync(Guid id, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
public class SecretStoreUnavailableException : Exception { public SecretStoreUnavailableException() : base("System secret store unavailable.") {} }
public class StoreConflictException : IOException { public StoreConflictException() : base("Data changed in another application instance. Reload before saving.") {} }
public class VolatileHostRepository : IHostRepository
{
    CatalogData data = CatalogData.Empty;
    public Task<CatalogData> LoadAsync(CancellationToken cancellationToken = default) => Task.FromResult(data);
    public Task SaveAsync(CatalogData value,CancellationToken cancellationToken = default) { data = value; return Task.CompletedTask; }
}
public class UnavailableSecretStore : ISecretStore
{
    public Task StoreAsync(Guid id,string secret,CancellationToken cancellationToken = default) => Task.FromException(new SecretStoreUnavailableException());
    public Task<string?> ReadAsync(Guid id,CancellationToken cancellationToken = default) => Task.FromException<string?>(new SecretStoreUnavailableException());
    public Task DeleteAsync(Guid id,CancellationToken cancellationToken = default) => Task.FromException(new SecretStoreUnavailableException());
}
