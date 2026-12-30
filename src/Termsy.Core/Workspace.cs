using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net;
using System.Runtime.CompilerServices;
namespace Termsy.Core;
public record Host(string Name, string Address, string User, int Port = 22, bool Favorite = false, string Auth = "Password")
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string? KeyPath { get; init; }
    public Guid? SecretId { get; init; }
    public DateTimeOffset? LastConnectedAt { get; init; }
}
public class Tab { public string View { get; set; } = "Home"; public Host? Host { get; set; } }
public record Preferences(string Theme = "System", string Language = "pl", string Font = "Cascadia Code", int FontSize = 14, string Color = "#9970FF", bool KeepTabs = false);
public interface IPreferencesStore { Preferences Load(); void Save(Preferences value); }
public class Workspace : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    readonly ObservableCollection<Host> hosts = new();
    readonly IHostRepository repository; readonly ISecretStore secrets;
    readonly SemaphoreSlim mutations = new(1,1);
    CatalogData data = CatalogData.Empty;
    public ReadOnlyObservableCollection<Host> Hosts { get; }
    public bool IsLoaded { get; private set; }
    public bool LoadFailed { get; private set; }
    public bool CanEdit => IsLoaded && !LoadFailed;
    public bool SecretCleanupPending => data.PendingSecretDeletes.Count > 0;
    public ObservableCollection<Tab> Tabs { get; } = new([new()]);
    public Tab Active { get; private set; }
    public Workspace(IHostRepository? repository = null,ISecretStore? secrets = null)
    {
        this.repository=repository??new VolatileHostRepository(); this.secrets=secrets??new UnavailableSecretStore();
        Hosts=new(hosts);Active=Tabs[0];IsLoaded=repository is null;
    }
    public async Task LoadAsync()
    {
        await mutations.WaitAsync();
        try { var loaded=await repository.LoadAsync(); data=loaded; Apply();IsLoaded=true;LoadFailed=false;await CleanupAsync(); }
        catch { IsLoaded=true;LoadFailed=true;throw; }
        finally { mutations.Release();Changed(); }
    }
    public void Select(Tab tab) { if(!Tabs.Contains(tab)) return; Active = tab; Changed(); }
    public void Add() { var tab = new Tab(); Tabs.Add(tab); Select(tab); }
    public void MoveTab(Tab tab, int destination) { var source = Tabs.IndexOf(tab); if(source < 0 || destination < 0 || destination >= Tabs.Count || source == destination) return; Tabs.Move(source,destination); Changed(); }
    public void Close(Tab tab) { var index = Tabs.IndexOf(tab); if (index < 0) return; Tabs.Remove(tab); if (Tabs.Count == 0) Tabs.Add(new()); if (Active == tab) Active = Tabs[Math.Min(index,Tabs.Count-1)]; Changed(); }
    public void Navigate(string view) { Active.View = view; Changed(); }
    // The view owns each session; the workspace owns the host/tab association.
    public void Connect(Host host) { Active.Host = host; Navigate("Terminal"); }
    public void Restore(IReadOnlyList<Tab> tabs, Tab? active)
    {
        Tabs.Clear(); if (tabs.Count == 0) Tabs.Add(new()); else foreach (var tab in tabs) Tabs.Add(tab);
        Active = active is not null && Tabs.Contains(active) ? active : Tabs[0]; Changed();
    }
    public async Task<int> ImportHostsAsync(IReadOnlyList<Host> hosts)
    {
        await mutations.WaitAsync();
        try
        {
            EnsureWritable(); var next = data.Hosts.ToList(); var added = 0;
            foreach (var host in hosts)
            {
                if (next.Any(h => SameIdentity(h, host))) continue;
                next.Add(host with { Id = Guid.NewGuid(), SecretId = null, LastConnectedAt = null }); added++;
            }
            if (added > 0) { await CommitAsync(next, []); Changed(); }
            return added;
        }
        finally { mutations.Release(); }
    }
    static bool SameIdentity(Host a, Host b) =>
        string.Equals(a.Address, b.Address, StringComparison.OrdinalIgnoreCase) && a.Port == b.Port &&
        string.Equals(a.User, b.User, StringComparison.Ordinal) && a.Auth == b.Auth &&
        string.Equals(a.KeyPath, b.KeyPath, StringComparison.OrdinalIgnoreCase);
    public void Refresh() => Changed();
    public async Task RecordSuccessfulConnectionAsync(Host connected)
    {
        await mutations.WaitAsync();
        try {
            EnsureWritable();var current=data.Hosts.FirstOrDefault(h=>h.Id==connected.Id);
            if(current is null||current.Address!=connected.Address||current.Port!=connected.Port||current.User!=connected.User||current.Auth!=connected.Auth||current.KeyPath!=connected.KeyPath)return;
            await CommitAsync(data.Hosts.Select(h=>h.Id==connected.Id?h with{LastConnectedAt=DateTimeOffset.UtcNow}:h).ToArray(),[]);Changed();
        }finally{mutations.Release();}
    }
    public IEnumerable<Host> Search(string query) => Hosts.Where(h => $"{h.Name} {h.Address} {h.User} {h.Port}".Contains(query.Trim(), StringComparison.OrdinalIgnoreCase));
    public static bool Valid(string name, string host, string user, string port)
    {
        if(string.IsNullOrWhiteSpace(name)||name.Length>200||name.Any(char.IsControl)||string.IsNullOrWhiteSpace(user)||user.Length>200||user.Any(char.IsWhiteSpace)||!int.TryParse(port,out var p)||p is <1 or >65535) return false;
        return host.Length<=253 && !host.Any(c=>char.IsWhiteSpace(c)||char.IsControl(c)) && (IPAddress.TryParse(host,out _) || Uri.CheckHostName(host)==UriHostNameType.Dns);
    }
    public async Task SaveHostAsync(Host host,bool rememberSecret=false,string? secret=null)
    {
        if(!Valid(host.Name,host.Address,host.User,host.Port.ToString())||host.Id==Guid.Empty||host.Auth is not ("Password" or "Key") || (host.Auth=="Key"&&string.IsNullOrWhiteSpace(host.KeyPath))) throw new ArgumentException("Invalid host.");
        await mutations.WaitAsync();Guid? created=null;bool committed=false;
        try {
            EnsureWritable();var old=data.Hosts.FirstOrDefault(h=>h.Id==host.Id);
            var sameIdentity=old is not null && old.Address==host.Address && old.Port==host.Port && old.User==host.User && old.Auth==host.Auth && old.KeyPath==host.KeyPath;
            Guid? reference=rememberSecret&&sameIdentity?old?.SecretId:null;
            if(rememberSecret&&!string.IsNullOrEmpty(secret)) {created=Guid.NewGuid();await secrets.StoreAsync(created.Value,secret);reference=created;}
            if(rememberSecret&&reference is null) throw new ArgumentException("A secret is required to remember credentials.");
            var saved=host with {Name=host.Name.Trim(),Address=host.Address.Trim(),User=host.User.Trim(),SecretId=reference};
            var next=data.Hosts.Where(h=>h.Id!=host.Id).Append(saved).ToArray();
            await CommitAsync(next,old?.SecretId is {} previous && previous!=reference?[previous]:[]);
            committed=true;created=null;await CleanupAsync();
        }
        finally {
            if(created is {} orphan) {try {await secrets.DeleteAsync(orphan);} catch(SecretStoreUnavailableException) { /* Orphan remains only in the protected system vault. */ }}
            mutations.Release();if(committed)Changed();
        }
    }
    public async Task ToggleFavoriteAsync(Host host)
    {
        await mutations.WaitAsync();try {EnsureWritable();var current=data.Hosts.Single(h=>h.Id==host.Id);await CommitAsync(data.Hosts.Select(h=>h.Id==host.Id?current with {Favorite=!current.Favorite}:h).ToArray(),[]);Changed();} finally {mutations.Release();}
    }
    public Task DuplicateAsync(Host host) => SaveHostAsync(host with {Id=Guid.NewGuid(),Name=host.Name[..Math.Min(host.Name.Length,196)]+" (2)",SecretId=null,LastConnectedAt=null});
    public async Task DeleteAsync(Host host)
    {
        await mutations.WaitAsync();try {EnsureWritable();var current=data.Hosts.Single(h=>h.Id==host.Id);await CommitAsync(data.Hosts.Where(h=>h.Id!=host.Id).ToArray(),current.SecretId is {} id?[id]:[]);await CleanupAsync();Changed();} finally {mutations.Release();}
    }
    async Task CommitAsync(IReadOnlyList<Host> next,IEnumerable<Guid> obsolete)
    {
        var snapshot=new CatalogData(next,data.PendingSecretDeletes.Concat(obsolete).Distinct().ToArray());
        await repository.SaveAsync(snapshot);data=snapshot;Apply();
    }
    async Task CleanupAsync()
    {
        if(data.PendingSecretDeletes.Count==0)return;
        var pending=new List<Guid>();
        foreach(var id in data.PendingSecretDeletes) {try {await secrets.DeleteAsync(id);}catch(SecretStoreUnavailableException){pending.Add(id);}}
        if(pending.Count==data.PendingSecretDeletes.Count)return;
        var cleaned=data with {PendingSecretDeletes=pending};
        try {await repository.SaveAsync(cleaned);data=cleaned;} catch(IOException) { /* Retry idempotent cleanup after the next load. */ }
    }
    void EnsureWritable() {if(!CanEdit)throw new InvalidOperationException("Catalog is read-only until successfully loaded.");}
    void Apply() {hosts.Clear();foreach(var h in data.Hosts)hosts.Add(h);}
    void Changed([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this,new(name));
}
