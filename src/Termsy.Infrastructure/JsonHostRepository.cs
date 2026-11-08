using System.Text.Json;
using Termsy.Core;
namespace Termsy.Infrastructure;
public class JsonHostRepository : IHostRepository
{
    readonly string path; string? fingerprint; bool loaded;
    static readonly JsonSerializerOptions Options = new() { WriteIndented=true,UnmappedMemberHandling=System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow };
    public JsonHostRepository(string? directory=null) => path=Path.Combine(directory??LocalFiles.DirectoryPath,"hosts.json");
    public Task<CatalogData> LoadAsync(CancellationToken cancellationToken=default) => Task.Run(()=> {
        using var fileLock=LocalFiles.Lock(path);var text=LocalFiles.Read(path);
        if(text is null) {fingerprint=null;loaded=true;return CatalogData.Empty;}
        try {
            using var json=JsonDocument.Parse(text);var root=json.RootElement;
            var schema=root.GetProperty("Schema").GetInt32();
            if(schema is not (1 or 2))throw new InvalidDataException("Unsupported host data schema.");
            if(schema==2 && root.GetProperty("Hosts").EnumerateArray().Any(h=>!h.TryGetProperty("Id",out _)))throw new InvalidDataException("Missing host identity.");
            var entries=root.GetProperty("Hosts").Deserialize<Host[]>(Options)??throw new InvalidDataException("Missing hosts.");
            var pending=schema==2?root.GetProperty("PendingSecretDeletes").Deserialize<Guid[]>()??[]:Array.Empty<Guid>();
            var data=new CatalogData(entries,pending);Validate(data);
            if(schema==1) {LocalFiles.Backup(path,1);text=Serialize(data);LocalFiles.WriteAtomic(path,text);}
            fingerprint=LocalFiles.Fingerprint(text);loaded=true;return data;
        } catch(Exception e) when(e is JsonException or KeyNotFoundException or InvalidOperationException or FormatException) {throw new InvalidDataException("Host data is invalid; original file preserved.");}
    },cancellationToken);
    public Task SaveAsync(CatalogData data,CancellationToken cancellationToken=default) => Task.Run(()=> {
        if(!loaded)throw new InvalidOperationException("Load catalog before saving.");Validate(data);
        using var fileLock=LocalFiles.Lock(path);
        if(LocalFiles.Fingerprint(LocalFiles.Read(path))!=fingerprint)throw new StoreConflictException();
        var text=Serialize(data);LocalFiles.WriteAtomic(path,text);fingerprint=LocalFiles.Fingerprint(text);
    },cancellationToken);
    static string Serialize(CatalogData data) => JsonSerializer.Serialize(new {Schema=2,data.Hosts,data.PendingSecretDeletes},Options);
    static void Validate(CatalogData data)
    {
        if(data.Hosts.Count>10000||data.Hosts.Any(h=>h is null||h.Name is null||h.Address is null||h.User is null)||data.Hosts.Select(h=>h.Id).Distinct().Count()!=data.Hosts.Count||data.Hosts.Any(h=>h.Id==Guid.Empty||!Workspace.Valid(h.Name,h.Address,h.User,h.Port.ToString())||h.Auth is not ("Password" or "Key")||h.SecretId==Guid.Empty||(h.Auth=="Key"&&string.IsNullOrWhiteSpace(h.KeyPath)))||data.PendingSecretDeletes.Any(id=>id==Guid.Empty||data.Hosts.Any(h=>h.SecretId==id))) throw new InvalidDataException("Invalid host catalog.");
    }
}
