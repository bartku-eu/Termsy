using System.Text.Json;
using System.Text.Json.Serialization;
namespace Termsy.Core;

/// <summary>Portable host export: metadata only, never credentials or vault references.</summary>
public static class HostTransfer
{
    public const int CurrentSchema = 1;
    static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = false, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, WriteIndented = true };

    public sealed record Document(int Schema, IReadOnlyList<Item> Hosts);
    public sealed record Item(string Name, string Address, string User, int Port = 22, bool Favorite = false, string Auth = "Password", string? KeyPath = null);

    public static string Serialize(IEnumerable<Host> hosts) =>
        JsonSerializer.Serialize(new Document(CurrentSchema, hosts.Select(h => new Item(h.Name, h.Address, h.User, h.Port, h.Favorite, h.Auth, h.KeyPath)).ToArray()), Options);

    public static IReadOnlyList<Host> Parse(string json)
    {
        Document? document;
        try { document = JsonSerializer.Deserialize<Document>(json, Options); }
        catch (JsonException) { throw new InvalidDataException("Invalid host export file."); }
        if (document is null || document.Schema != CurrentSchema || document.Hosts is null || document.Hosts.Count > 10000)
            throw new InvalidDataException("Unsupported host export file.");
        var result = new List<Host>(document.Hosts.Count);
        foreach (var item in document.Hosts)
        {
            if (item is null || item.Auth is not ("Password" or "Key") || !Workspace.Valid(item.Name ?? "", item.Address ?? "", item.User ?? "", item.Port.ToString()) ||
                (item.Auth == "Key" && string.IsNullOrWhiteSpace(item.KeyPath)))
                throw new InvalidDataException("Invalid host entry in export file.");
            result.Add(new Host(item.Name!.Trim(), item.Address!.Trim(), item.User!.Trim(), item.Port, item.Favorite, item.Auth) { KeyPath = item.KeyPath });
        }
        return result;
    }
}
