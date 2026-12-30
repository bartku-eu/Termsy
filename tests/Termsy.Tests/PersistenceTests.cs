using System.Text.Json;
using Termsy.Core;
using Termsy.Infrastructure;
using Xunit;
namespace Termsy.Tests;
public class PersistenceTests : IDisposable
{
    readonly string root=Path.Combine(Path.GetTempPath(),"TermsyTests",Guid.NewGuid().ToString("N"));
    string HostsPath=>Path.Combine(root,"hosts.json");
    public void Dispose() {if(Directory.Exists(root))Directory.Delete(root,true);}
    [Fact] public async Task FirstStartIsEmptyAndCrudFavoritesPersistAcrossRestarts()
    {
        var w=new Workspace(new JsonHostRepository(root));await w.LoadAsync();Assert.Empty(w.Hosts);
        var host=new Host("Lab","localhost","tester");await w.SaveHostAsync(host);await w.ToggleFavoriteAsync(host);
        var next=new Workspace(new JsonHostRepository(root));await next.LoadAsync();Assert.True(Assert.Single(next.Hosts).Favorite);
        await next.SaveHostAsync(next.Hosts[0] with {Name="Renamed",Port=2200});await next.DuplicateAsync(next.Hosts[0]);
        var third=new Workspace(new JsonHostRepository(root));await third.LoadAsync();Assert.Equal(2,third.Hosts.Count);Assert.Equal(2200,third.Hosts[0].Port);Assert.Equal(2,third.Hosts.Select(h=>h.Id).Distinct().Count());
        foreach(var entry in third.Hosts.ToArray())await third.DeleteAsync(entry);
        var final=new Workspace(new JsonHostRepository(root));await final.LoadAsync();Assert.Empty(final.Hosts);Assert.Empty(Directory.GetFiles(root,"*.tmp"));
    }
    [Fact] public async Task SchemaOneMigratesWithBackupAndStableIdentity()
    {
        Directory.CreateDirectory(root);var original="{\"Schema\":1,\"Hosts\":[{\"Name\":\"Old\",\"Address\":\"localhost\",\"User\":\"tester\",\"Port\":22}]}";
        await File.WriteAllTextAsync(HostsPath,original);var repo=new JsonHostRepository(root);var data=await repo.LoadAsync();
        Assert.Equal(original,await File.ReadAllTextAsync(HostsPath+".schema1.bak"));
        var again=await new JsonHostRepository(root).LoadAsync();Assert.Equal(data.Hosts[0].Id,again.Hosts[0].Id);
        using var json=JsonDocument.Parse(await File.ReadAllTextAsync(HostsPath));Assert.Equal(2,json.RootElement.GetProperty("Schema").GetInt32());
    }
    [Theory][InlineData("{broken")][InlineData("{\"Schema\":99,\"Hosts\":[]}")][InlineData("{\"Schema\":2,\"Hosts\":[null],\"PendingSecretDeletes\":[]}")]
    public async Task CorruptOrFutureDataIsPreservedAndEditingBlocked(string original)
    {
        Directory.CreateDirectory(root);await File.WriteAllTextAsync(HostsPath,original);var w=new Workspace(new JsonHostRepository(root));
        await Assert.ThrowsAsync<InvalidDataException>(w.LoadAsync);Assert.False(w.CanEdit);
        await Assert.ThrowsAsync<InvalidOperationException>(()=>w.SaveHostAsync(new Host("Test","localhost","tester")));
        Assert.Equal(original,await File.ReadAllTextAsync(HostsPath));
    }
    [Fact] public async Task TwoInstancesCannotOverwriteEachOthersChanges()
    {
        var a=new Workspace(new JsonHostRepository(root));var b=new Workspace(new JsonHostRepository(root));await a.LoadAsync();await b.LoadAsync();
        await a.SaveHostAsync(new Host("First","localhost","tester"));
        await Assert.ThrowsAsync<StoreConflictException>(()=>b.SaveHostAsync(new Host("Second","localhost","tester")));Assert.Empty(b.Hosts);
        await b.LoadAsync();Assert.Equal("First",b.Hosts[0].Name);
    }
    [Fact] public void PreferencesPersistAndMigrateWithoutLosingValues()
    {
        Directory.CreateDirectory(root);var expected=new Preferences("Dark","en","Consolas",18,"#39D789");
        File.WriteAllText(Path.Combine(root,"preferences.json"),JsonSerializer.Serialize(new{Schema=0,Value=expected}));
        var store=new PreferencesStore(root);Assert.Equal(expected,store.Load());Assert.True(File.Exists(Path.Combine(root,"preferences.json.schema0.bak")));
        var changed=expected with {Theme="Light"};store.Save(changed);Assert.Equal(changed,new PreferencesStore(root).Load());
    }
    [Fact] public void KeepTabsPreferenceRoundTripsAndDefaultsOffForOlderFiles()
    {
        Directory.CreateDirectory(root);var path=Path.Combine(root,"preferences.json");
        File.WriteAllText(path,"{\"Schema\":1,\"Value\":{\"Theme\":\"Dark\",\"Language\":\"en\",\"Font\":\"Consolas\",\"FontSize\":16,\"Color\":\"#159AFF\"}}");
        var store=new PreferencesStore(root);var loaded=store.Load();
        Assert.False(loaded.KeepTabs);Assert.Equal("Dark",loaded.Theme);
        store.Save(loaded with {KeepTabs=true});
        Assert.True(new PreferencesStore(root).Load().KeepTabs);
    }
    [Theory][InlineData("{bad")][InlineData("{\"Schema\":99,\"Value\":{}}")]
    public void UnreadablePreferencesAreNotSilentlyOverwritten(string original)
    {
        Directory.CreateDirectory(root);var path=Path.Combine(root,"preferences.json");File.WriteAllText(path,original);var store=new PreferencesStore(root);
        Assert.Throws<InvalidDataException>(()=>store.Load());Assert.Throws<InvalidOperationException>(()=>store.Save(new()));Assert.Equal(original,File.ReadAllText(path));
    }
    [Fact] public void ConcurrentPreferenceChangesAreDetected()
    {
        var first=new PreferencesStore(root);var second=new PreferencesStore(root);first.Load();second.Load();first.Save(new(Theme:"Dark"));
        Assert.Throws<StoreConflictException>(()=>second.Save(new(Language:"en")));Assert.Equal("Dark",new PreferencesStore(root).Load().Theme);
    }
    [Fact] public async Task MigrationRejectsUnexpectedSecretFieldsWithoutCreatingCopies()
    {
        Directory.CreateDirectory(root);var original="{\"Schema\":1,\"Hosts\":[{\"Name\":\"Old\",\"Address\":\"localhost\",\"User\":\"tester\",\"Password\":\"must-not-be-copied\"}]}";
        await File.WriteAllTextAsync(HostsPath,original);await Assert.ThrowsAsync<InvalidDataException>(()=>new JsonHostRepository(root).LoadAsync());
        Assert.False(File.Exists(HostsPath+".schema1.bak"));Assert.Equal(original,await File.ReadAllTextAsync(HostsPath));
    }
    [Fact] public async Task SuccessfulConnectionRecordsHistoryButStaleIdentityDoesNot()
    {
        var w=new Workspace(new JsonHostRepository(root));await w.LoadAsync();var host=new Host("History","localhost","tester");await w.SaveHostAsync(host);
        await w.RecordSuccessfulConnectionAsync(host with{Address="different.example"});Assert.Null(w.Hosts[0].LastConnectedAt);
        await w.RecordSuccessfulConnectionAsync(host);Assert.NotNull(w.Hosts[0].LastConnectedAt);
        var reopened=new Workspace(new JsonHostRepository(root));await reopened.LoadAsync();Assert.Equal(w.Hosts[0].LastConnectedAt,reopened.Hosts[0].LastConnectedAt);
    }
    [Fact] public async Task HistoryMetadataSurvivesReloadWithoutInventingConnections()
    {
        var repo=new JsonHostRepository(root);await repo.LoadAsync();var date=DateTimeOffset.UtcNow.AddDays(-2);var host=new Host("History","localhost","tester") {LastConnectedAt=date};
        await repo.SaveAsync(new([host],[]));Assert.Equal(date,(await new JsonHostRepository(root).LoadAsync()).Hosts[0].LastConnectedAt);
    }
}
