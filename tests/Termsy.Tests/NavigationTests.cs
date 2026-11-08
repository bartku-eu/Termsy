using Avalonia;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Termsy.Core;
using Termsy.Desktop;
using Xunit;
[assembly: AvaloniaTestApplication(typeof(Termsy.Tests.TestApp))]
namespace Termsy.Tests;
public class TestApp { public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UseHeadless(new AvaloniaHeadlessPlatformOptions()); }
public class NavigationTests
{
    class MemoryStore : IPreferencesStore { public Preferences Value = new(); public Preferences Load()=>Value; public void Save(Preferences value)=>Value=value; }
    [AvaloniaFact] public void EveryViewSurvivesRepeatedNavigationAndTabChanges()
    {
        var vm=TestWorkspace.Create();var window=new MainWindow(vm,new MemoryStore());window.Show();
        try { foreach(var view in new[]{"Home","Settings","Hosts","Form","Home"}) {vm.Navigate(view);Dispatcher.UIThread.RunJobs();} vm.Add();Dispatcher.UIThread.RunJobs();vm.Connect(vm.Hosts.Last());Dispatcher.UIThread.RunJobs();vm.Close(vm.Active);Dispatcher.UIThread.RunJobs(); Assert.Single(vm.Tabs); } finally {window.Close();}
    }
    [AvaloniaTheory][InlineData("Light","pl")][InlineData("Dark","en")][InlineData("System","pl")]
    public void ThemesAndLanguagesRenderAtMinimumSize(string theme,string language)
    {
        var vm=TestWorkspace.Create();var window=new MainWindow(vm,new MemoryStore { Value=new Preferences(Theme:theme,Language:language) });window.Width=760;window.Height=560;window.Show();
        try { foreach(var view in new[]{"Home","Settings","Hosts","Form"}) { vm.Navigate(view);Dispatcher.UIThread.RunJobs(); } } finally {window.Close();}
    }
}
