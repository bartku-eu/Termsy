using System.Text.Json;
using Termsy.Core;
namespace Termsy.Infrastructure;
public class PreferencesStore : IPreferencesStore
{
    readonly string path;
    public PreferencesStore() { var root = OperatingSystem.IsWindows() ? Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) : Environment.GetEnvironmentVariable("XDG_CONFIG_HOME") ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config"); path = Path.Combine(root,"Termsy","preferences.json"); }
    public Preferences Load() { try { if (!File.Exists(path)) return new(); var data = JsonSerializer.Deserialize<Envelope>(File.ReadAllText(path)); return data?.Schema == 1 ? data.Value : new(); } catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException) { return new(); } }
    public void Save(Preferences value) { Directory.CreateDirectory(Path.GetDirectoryName(path)!); var temp = path + "." + Guid.NewGuid() + ".tmp"; try { File.WriteAllText(temp,JsonSerializer.Serialize(new Envelope(1,value))); File.Move(temp,path,true); } finally { if(File.Exists(temp)) File.Delete(temp); } }
    record Envelope(int Schema, Preferences Value);
}
