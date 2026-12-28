using System.Text.Json;
using System.Text.Json.Serialization;
using Termsy.Core;
namespace Termsy.Infrastructure;

public sealed class SessionStore : ISessionStore
{
    readonly string path;
    static readonly JsonSerializerOptions Options = new() { UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow, WriteIndented=true };
    public SessionStore(string? directory=null) => path=Path.Combine(directory??LocalFiles.DirectoryPath,"session.json");
    public SessionState? Load()
    {
        using var fileLock=LocalFiles.Lock(path);var text=LocalFiles.Read(path);if(text is null)return null;
        try {
            var state=JsonSerializer.Deserialize<SessionState>(text,Options);
            if(state is null||state.Schema!=1||state.Tabs is null||state.Tabs.Count is <1 or >64||state.ActiveIndex<0||state.ActiveIndex>=state.Tabs.Count)throw new InvalidDataException("Invalid session.");
            foreach(var tab in state.Tabs)
                if(tab is null||tab.View is not ("Home" or "Hosts" or "Settings" or "Terminal")||(tab.View=="Terminal"&&tab.HostId is null)||(tab.View!="Terminal"&&tab.HostId is not null))throw new InvalidDataException("Invalid session tab.");
            return state;
        } catch(JsonException) { throw new InvalidDataException("Session data is invalid; original file preserved."); }
    }
    public void Save(SessionState state)
    {
        if(state.Schema!=1||state.Tabs.Count is <1 or >64||state.ActiveIndex<0||state.ActiveIndex>=state.Tabs.Count)throw new ArgumentException("Invalid session state.");
        using var fileLock=LocalFiles.Lock(path);LocalFiles.WriteAtomic(path,JsonSerializer.Serialize(state,Options));
    }
}
