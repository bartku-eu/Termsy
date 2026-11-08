using Termsy.Core;
using Termsy.Infrastructure;
using Xunit;
namespace Termsy.Tests;
public class SecretTests
{
    sealed class MemoryVault : ISecretStore
    {
        public Dictionary<Guid,string> Values=new();public bool Available=true;
        void Check(){if(!Available)throw new SecretStoreUnavailableException();}
        public Task StoreAsync(Guid id,string value,CancellationToken ct=default){Check();Values[id]=value;return Task.CompletedTask;}
        public Task<string?> ReadAsync(Guid id,CancellationToken ct=default){Check();return Task.FromResult(Values.GetValueOrDefault(id));}
        public Task DeleteAsync(Guid id,CancellationToken ct=default){Check();Values.Remove(id);return Task.CompletedTask;}
    }
    sealed class FailingRepository : IHostRepository
    {
        public Task<CatalogData> LoadAsync(CancellationToken ct=default)=>Task.FromResult(CatalogData.Empty);
        public Task SaveAsync(CatalogData data,CancellationToken ct=default)=>Task.FromException(new IOException("Test failure"));
    }
    [Fact] public async Task CredentialsAreReferencedNeverSerializedAndDuplicatesHaveNoCredential()
    {
        var dir=Path.Combine(Path.GetTempPath(),"TermsyTests",Guid.NewGuid().ToString("N"));var vault=new MemoryVault();
        try {
            var w=new Workspace(new JsonHostRepository(dir),vault);await w.LoadAsync();var host=new Host("Test","localhost","tester");
            await w.SaveHostAsync(host,true,"sensitive-test-value");var saved=w.Hosts[0];Assert.NotNull(saved.SecretId);
            Assert.DoesNotContain("sensitive-test-value",await File.ReadAllTextAsync(Path.Combine(dir,"hosts.json")));
            await w.DuplicateAsync(saved);Assert.Null(w.Hosts.Single(h=>h.Id!=saved.Id).SecretId);Assert.Single(vault.Values);
            await w.SaveHostAsync(saved with {Name="Renamed"},true);Assert.Single(vault.Values);
            await w.SaveHostAsync(w.Hosts.Single(h=>h.Id==saved.Id),false);Assert.Empty(vault.Values);
        } finally {if(Directory.Exists(dir))Directory.Delete(dir,true);}
    }
    [Fact] public async Task UnavailableVaultHasNoPlaintextFallback()
    {
        var w=new Workspace();await Assert.ThrowsAsync<SecretStoreUnavailableException>(()=>w.SaveHostAsync(new("Test","localhost","tester"),true,"secret"));Assert.Empty(w.Hosts);
        await w.SaveHostAsync(new("Metadata only","localhost","tester"));Assert.Null(w.Hosts[0].SecretId);
    }
    [Fact] public async Task FailedHostSaveRollsBackNewVaultEntry()
    {
        var vault=new MemoryVault();var w=new Workspace(new FailingRepository(),vault);await w.LoadAsync();
        await Assert.ThrowsAsync<IOException>(()=>w.SaveHostAsync(new("Test","localhost","tester"),true,"secret"));Assert.Empty(vault.Values);Assert.Empty(w.Hosts);
    }
    [Fact] public async Task DeletingHostRetriesCredentialCleanupAfterVaultReturns()
    {
        var repository=new VolatileHostRepository();var vault=new MemoryVault();var w=new Workspace(repository,vault);await w.LoadAsync();await w.SaveHostAsync(new("Test","localhost","tester"),true,"secret");
        vault.Available=false;await w.DeleteAsync(w.Hosts[0]);Assert.Empty(w.Hosts);Assert.True(w.SecretCleanupPending);Assert.Single(vault.Values);
        vault.Available=true;await w.LoadAsync();Assert.False(w.SecretCleanupPending);Assert.Empty(vault.Values);
    }
    [Fact] public async Task ChangingIdentityCannotReuseSavedCredential()
    {
        var w=new Workspace(secrets:new MemoryVault());await w.SaveHostAsync(new("Test","localhost","tester"),true,"secret");var h=w.Hosts[0];
        await Assert.ThrowsAsync<ArgumentException>(()=>w.SaveHostAsync(h with {Address="another.example"},true));Assert.Equal("localhost",w.Hosts[0].Address);
    }
    [WindowsFact] public async Task WindowsVaultRoundTripAndDeletion()
    {
        var vault=new WindowsSecretStore();var id=Guid.NewGuid();var secret="Termsy-test-"+Guid.NewGuid()+"-ą\n";
        try {await vault.StoreAsync(id,secret);Assert.Equal(secret,await vault.ReadAsync(id));await vault.DeleteAsync(id);Assert.Null(await vault.ReadAsync(id));}
        finally {await vault.DeleteAsync(id);}
    }
    sealed class WindowsFactAttribute : FactAttribute {public WindowsFactAttribute(){if(!OperatingSystem.IsWindows())Skip="Windows Credential Manager integration requires Windows.";}}
}
