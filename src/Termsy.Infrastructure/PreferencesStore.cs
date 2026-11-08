using System.Text.Json;
using Termsy.Core;
namespace Termsy.Infrastructure;
public class PreferencesStore : IPreferencesStore
{
    readonly string path;string? fingerprint;bool loaded;
    static readonly JsonSerializerOptions Strict = new() {UnmappedMemberHandling=System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow};
    public PreferencesStore(string? directory=null) => path=Path.Combine(directory??LocalFiles.DirectoryPath,"preferences.json");
    public Preferences Load()
    {
        using var fileLock=LocalFiles.Lock(path);var text=LocalFiles.Read(path);
        if(text is null) {loaded=true;fingerprint=null;return new();}
        try {
            var envelope=JsonSerializer.Deserialize<Envelope>(text,Strict)??throw new InvalidDataException();
            if(envelope.Schema is not (0 or 1))throw new InvalidDataException("Unsupported preferences schema.");
            Validate(envelope.Value);
            if(envelope.Schema==0) {LocalFiles.Backup(path,0);text=JsonSerializer.Serialize(new Envelope(1,envelope.Value));LocalFiles.WriteAtomic(path,text);}
            loaded=true;fingerprint=LocalFiles.Fingerprint(text);return envelope.Value;
        } catch(JsonException) {throw new InvalidDataException("Preferences are invalid; original file preserved.");}
    }
    public void Save(Preferences value)
    {
        if(!loaded)throw new InvalidOperationException("Load preferences before saving.");Validate(value);
        using var fileLock=LocalFiles.Lock(path);
        if(LocalFiles.Fingerprint(LocalFiles.Read(path))!=fingerprint)throw new StoreConflictException();
        var text=JsonSerializer.Serialize(new Envelope(1,value));LocalFiles.WriteAtomic(path,text);fingerprint=LocalFiles.Fingerprint(text);
    }
    static void Validate(Preferences p)
    {
        if(p is null||p.Theme is not ("Light" or "Dark" or "System")||p.Language is not ("pl" or "en")||p.FontSize is <10 or >28||p.Font is not ("Cascadia Code" or "Consolas" or "DejaVu Sans Mono")||p.Color is not ("#9970FF" or "#159AFF" or "#39D789" or "#FFC044" or "#FF4A80"))throw new InvalidDataException("Invalid preferences.");
    }
    record Envelope(int Schema,Preferences Value);
}
