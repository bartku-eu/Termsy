using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using Termsy.Core;
namespace Termsy.Infrastructure;

public sealed class KnownHostStore : IHostKeyVerifier, IKnownHostStore
{
    readonly string path;
    static readonly JsonSerializerOptions WriteOptions = new() { WriteIndented=true };
    public KnownHostStore(string? directory=null) => path=Path.Combine(directory??LocalFiles.DirectoryPath,"known-hosts.json");
    public static string Fingerprint(ReadOnlySpan<byte> key) => "SHA256:"+Convert.ToBase64String(SHA256.HashData(key)).TrimEnd('=');
    static string Normalize(string address) => IPAddress.TryParse(address.Trim('[',']'),out var ip)?ip.ToString():new IdnMapping().GetAscii(address.TrimEnd('.')).ToLowerInvariant();
    public Task<IReadOnlyList<KnownHostEntry>> ListAsync(CancellationToken cancellationToken=default) => Task.Run(() => {
        using var fileLock=LocalFiles.Lock(path);
        return (IReadOnlyList<KnownHostEntry>)Read().Select(e=>new KnownHostEntry(e.Address,e.Port,e.Algorithm,e.Key,Fingerprint(Convert.FromBase64String(e.Key)))).OrderBy(e=>e.Address,StringComparer.OrdinalIgnoreCase).ThenBy(e=>e.Port).ToArray();
    },cancellationToken);
    public Task RemoveAsync(string address,int port,CancellationToken cancellationToken=default)
    {
        if(!Workspace.Valid("host",address,"user",port.ToString())) throw new ArgumentException("Invalid host endpoint.");
        var host=Normalize(address);
        return Task.Run(() => {
            using var fileLock=LocalFiles.Lock(path);var entries=Read();var next=entries.Where(e=>!(e.Address==host&&e.Port==port)).ToList();
            if(next.Count!=entries.Count)LocalFiles.WriteAtomic(path,JsonSerializer.Serialize(new Document(1,next),WriteOptions));
        },cancellationToken);
    }
    public Task ClearAsync(CancellationToken cancellationToken=default) => Task.Run(() => {
        using var fileLock=LocalFiles.Lock(path);var entries=Read();
        if(entries.Count>0)LocalFiles.WriteAtomic(path,JsonSerializer.Serialize(new Document(1,[]),WriteOptions));
    },cancellationToken);
    public async Task VerifyAsync(string address,int port,string algorithm,ReadOnlyMemory<byte> publicKey,Func<HostKeyChallenge,CancellationToken,Task<bool>> approveUnknown,CancellationToken cancellationToken=default)
    {
        if(!Workspace.Valid("host",address,"user",port.ToString())||publicKey.Length is <1 or >16384||string.IsNullOrWhiteSpace(algorithm)||algorithm.Length>128||algorithm.Any(char.IsControl))throw new ArgumentException("Invalid host key.");
        ArgumentNullException.ThrowIfNull(approveUnknown);cancellationToken.ThrowIfCancellationRequested();
        var host=Normalize(address);var key=Convert.ToBase64String(publicKey.Span);var challenge=new HostKeyChallenge(host,port,algorithm,Fingerprint(publicKey.Span));
        var known=await Task.Run(()=> {using var fileLock=LocalFiles.Lock(path);return Read().SingleOrDefault(e=>e.Address==host&&e.Port==port);},cancellationToken);
        if(known is not null) {Check(known,algorithm,key,challenge);return;}
        if(!await approveUnknown(challenge,cancellationToken).WaitAsync(cancellationToken))throw new SshFailureException(SshFailureKind.HostKeyRejected);
        cancellationToken.ThrowIfCancellationRequested();
        await Task.Run(()=> {
            using var fileLock=LocalFiles.Lock(path);var entries=Read();var concurrent=entries.SingleOrDefault(e=>e.Address==host&&e.Port==port);
            cancellationToken.ThrowIfCancellationRequested();
            if(concurrent is not null) {Check(concurrent,algorithm,key,challenge);return;}
            entries.Add(new Entry(host,port,algorithm,key));LocalFiles.WriteAtomic(path,JsonSerializer.Serialize(new Document(1,entries),new JsonSerializerOptions {WriteIndented=true}));
        },cancellationToken);
    }
    static void Check(Entry entry,string algorithm,string key,HostKeyChallenge challenge)
    {
        if(entry.Algorithm!=algorithm||entry.Key!=key)throw new HostKeyChangedException(challenge,Fingerprint(Convert.FromBase64String(entry.Key)));
    }
    List<Entry> Read()
    {
        var text=LocalFiles.Read(path);if(text is null)return [];
        try {
            var doc=JsonSerializer.Deserialize<Document>(text,new JsonSerializerOptions {UnmappedMemberHandling=System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow})??throw new InvalidDataException();
            if(doc.Schema!=1||doc.Entries is null||doc.Entries.Count>10000)throw new InvalidDataException("Unsupported known-host data.");
            foreach(var e in doc.Entries) {
                if(e is null||e.Address is null||!Workspace.Valid("host",e.Address,"user",e.Port.ToString())||e.Address!=Normalize(e.Address)||string.IsNullOrWhiteSpace(e.Algorithm)||e.Algorithm.Length>128||e.Key is null||e.Key.Length>22000||Convert.FromBase64String(e.Key).Length is <1 or >16384)throw new InvalidDataException("Invalid known-host entry.");
            }
            if(doc.Entries.Select(e=>(e.Address,e.Port)).Distinct().Count()!=doc.Entries.Count)throw new InvalidDataException("Duplicate known-host endpoint.");
            return doc.Entries;
        } catch(Exception e) when(e is JsonException or FormatException or ArgumentException) {throw new InvalidDataException("Invalid known-host data; original file preserved.");}
    }
    record Entry(string Address,int Port,string Algorithm,string Key);
    record Document(int Schema,List<Entry> Entries);
}
