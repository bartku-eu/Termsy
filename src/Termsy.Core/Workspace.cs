using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace Termsy.Core;
public record Host(string Name, string Address, string User, int Port = 22, bool Favorite = false, string Auth = "Password");
public class Tab { public string View { get; set; } = "Home"; public Host? Host { get; set; } }
public record Preferences(string Theme = "System", string Language = "pl", string Font = "Cascadia Code", int FontSize = 14, string Color = "#9970FF");
public interface IPreferencesStore { Preferences Load(); void Save(Preferences value); }
public class Workspace : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    public ObservableCollection<Host> Hosts { get; } = new([
        new("Home Lab", "192.168.1.10", "bartosz", Favorite:true), new("Prod Server", "prod.example.com", "root", Favorite:true),
        new("NAS", "192.168.1.20", "admin", Favorite:true), new("Dev Server", "dev.example.com", "bartosz"),
        new("Staging", "staging.example.com", "deploy"), new("Debian", "192.168.1.50", "bartosz")]);
    public ObservableCollection<Tab> Tabs { get; } = new([new()]);
    public Tab Active { get; private set; }
    public Workspace() { Active = Tabs[0]; }
    public void Select(Tab tab) { Active = tab; Changed(); }
    public void Add() { var tab = new Tab(); Tabs.Add(tab); Select(tab); }
    public void MoveTab(Tab tab, int destination) { var source = Tabs.IndexOf(tab); if(source < 0 || destination < 0 || destination >= Tabs.Count || source == destination) return; Tabs.Move(source,destination); Changed(); }
    public void Close(Tab tab) { var index = Tabs.IndexOf(tab); if (index < 0) return; Tabs.Remove(tab); if (Tabs.Count == 0) Tabs.Add(new()); if (Active == tab) Active = Tabs[Math.Min(index,Tabs.Count-1)]; Changed(); }
    public void Navigate(string view) { Active.View = view; Changed(); }
    public void Connect(Host host) { Active.Host = host; Navigate("Terminal"); }
    public IEnumerable<Host> Search(string query) => Hosts.Where(h => $"{h.Name} {h.Address} {h.User}".Contains(query, StringComparison.OrdinalIgnoreCase));
    public static bool Valid(string name, string host, string user, string port) => !string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(user) && !string.IsNullOrWhiteSpace(host) && !host.Any(char.IsWhiteSpace) && !host.Contains('/') && int.TryParse(port, out var p) && p is > 0 and <= 65535;
    void Changed([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this,new(name));
}
