using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Themes.Fluent;
using Microsoft.Extensions.DependencyInjection;
using Termsy.Core;
using Termsy.Infrastructure;
namespace Termsy.Desktop;
class Program
{
    [STAThread] public static void Main(string[] args) => AppBuilder.Configure<App>().UsePlatformDetect().LogToTrace().StartWithClassicDesktopLifetime(args);
}
public class App : Application
{
    public override void Initialize() => Styles.Add(new FluentTheme());
    public override void OnFrameworkInitializationCompleted() { if(ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) { var services = new ServiceCollection().AddSingleton<IHostRepository>(_=>new JsonHostRepository()).AddSingleton<ISecretStore>(_=>PlatformSecretStore.Create()).AddSingleton(_=>new KnownHostStore()).AddSingleton<IHostKeyVerifier>(sp=>sp.GetRequiredService<KnownHostStore>()).AddSingleton<IKnownHostStore>(sp=>sp.GetRequiredService<KnownHostStore>()).AddSingleton<ISshConnector,SshConnector>().AddSingleton<Workspace>().AddSingleton<IPreferencesStore>(_=>new PreferencesStore()).AddSingleton<ISessionStore>(_=>new SessionStore()).AddSingleton<MainWindow>().BuildServiceProvider(); desktop.MainWindow = services.GetRequiredService<MainWindow>(); desktop.Exit += (_,_) => services.Dispose(); } base.OnFrameworkInitializationCompleted(); }
}
