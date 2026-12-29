using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Termsy.Core;
using Termsy.Desktop;
using Termsy.Infrastructure;
using Xunit;
namespace Termsy.Tests;
public class TerminalUiTests
{
    sealed class PreferencesMemory:IPreferencesStore {public Preferences Load()=>new();public void Save(Preferences p){}}
    sealed class Vault(string value):ISecretStore
    {
        public Task StoreAsync(Guid id,string secret,CancellationToken ct=default)=>Task.CompletedTask;
        public Task<string?> ReadAsync(Guid id,CancellationToken ct=default)=>Task.FromResult<string?>(value);
        public Task DeleteAsync(Guid id,CancellationToken ct=default)=>Task.CompletedTask;
    }
    static Button FindButton(Window w,string text)=>w.GetVisualDescendants().OfType<Button>().Single(b=>Equals(b.Content,text));
    static void Click(Button b)=>b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    static async Task Until(Func<bool> condition)
    {for(var i=0;i<300&&!condition();i++){await Task.Delay(10);Dispatcher.UIThread.RunJobs();}Assert.True(condition());}
    [AvaloniaFact] public async Task VtHandlesCursorAnsiAlternateScreenFragmentedUnicodeAndKeyboard()
    {
        var view=new SshTerminalView();view.Apply(new());var w=new Window{Width=800,Height=500,Content=view};w.Show();
        try {
            view.Feed(Encoding.UTF8.GetBytes("abcdef\rXY\u001b[K"));Assert.StartsWith("XY",view.Emulator.GetLine(0));Assert.DoesNotContain("cdef",view.Emulator.GetLine(0));
            var bytes=Encoding.UTF8.GetBytes("\r\n\u001b[31mżółw ✓\u001b[0m");foreach(var b in bytes)view.Feed(new byte[]{b});
            Assert.Contains("żółw ✓",string.Join("\n",view.Emulator.GetVisibleLines()));
            view.Feed(Encoding.UTF8.GetBytes("\u001b[?1049h\u001b[2Jalternate"));Assert.True(view.Emulator.IsAlternateBufferActive);Assert.Contains("alternate",string.Join("\n",view.Emulator.GetVisibleLines()));
            view.Feed(Encoding.UTF8.GetBytes("\u001b[?1049l"));Assert.False(view.Emulator.IsAlternateBufferActive);Assert.Contains("żółw",string.Join("\n",view.Emulator.GetVisibleLines()));
            var input=new StringBuilder();view.Input+=text=>input.Append(text);view.Focus();
            view.RaiseEvent(new KeyEventArgs {RoutedEvent=InputElement.KeyDownEvent,Key=Key.C,KeyModifiers=KeyModifiers.Control});Assert.Equal("\u0003",input.ToString());input.Clear();
            view.RaiseEvent(new KeyEventArgs {RoutedEvent=InputElement.KeyDownEvent,Key=Key.Up});Assert.Contains("\u001b[",input.ToString());
            view.Emulator.Selection.SelectAll();await view.CopyAsync();input.Clear();await view.PasteAsync();Assert.Contains("żółw",input.ToString());
        }finally{w.Close();view.Dispose();}
    }
#if SSH_UI_TESTS
    const string? UiSkip=null;
#else
    const string UiSkip="Set TERMSY_TEST_NODE before building to enable the isolated SSH UI test.";
#endif
    [AvaloniaFact(Skip=UiSkip)] public async Task MainWindowConnectsThroughFingerprintDialogKeepsSessionAcrossTabsAndCleansUp()

    {
        await using var server=await SshTests.Server.StartAsync();
        var root=Path.Combine(Path.GetTempPath(),"TermsyUiSsh",Guid.NewGuid().ToString("N"));MainWindow? w=null;
        try {
            var vm=new Workspace(new JsonHostRepository(root),new Vault(server.Password));await vm.LoadAsync();
            await vm.SaveHostAsync(new("Loopback","127.0.0.1","termsy-test",server.Port,Favorite:true),true,server.Password);
            w=new MainWindow(vm,new PreferencesMemory(),new SshConnector(new KnownHostStore(root)),new Vault(server.Password));w.Show();
            Click(FindButton(w,"Połącz"));await Until(()=>w.OwnedWindows.Any());
            var dialog=w.OwnedWindows.Single();Assert.Equal("Zweryfikuj klucz serwera",dialog.Title);
            Assert.Contains(dialog.GetVisualDescendants().OfType<TextBox>(),t=>t.Text?.Contains("SHA256:")==true);
            Click(FindButton(dialog,"Zaufaj kluczowi i połącz"));
            await Until(()=>w.GetVisualDescendants().OfType<TerminalPane>().Any(p=>p.State==ConnectionState.Connected));
            var pane=w.GetVisualDescendants().OfType<TerminalPane>().Single();await Until(()=>string.Join("\n",pane.Terminal.Emulator.GetVisibleLines()).Contains("ready ą"));
            Assert.Equal(new Thickness(0),FindButton(w,"Rozłącz").BorderThickness);Assert.Equal(0,((Avalonia.Media.ISolidColorBrush)FindButton(w,"Rozłącz").Background!).Color.A);
            var retained=string.Join("\n",pane.Terminal.Emulator.GetVisibleLines());
            pane.Apply(new(Theme:"Light"),true);Assert.Equal(Avalonia.Media.Color.Parse(ThemePalette.Resolve("Light").Surface),((Avalonia.Media.ISolidColorBrush)pane.Terminal.TerminalBackground).Color);
            pane.Apply(new(Theme:"Forest"),false);Assert.Equal(retained,string.Join("\n",pane.Terminal.Emulator.GetVisibleLines()));Assert.Equal(ConnectionState.Connected,pane.State);
            var tab=vm.Active;vm.Add();Dispatcher.UIThread.RunJobs();Assert.Equal(ConnectionState.Connected,pane.State);
            Click(FindButton(w,"Połącz"));await Until(()=>w.GetVisualDescendants().OfType<TerminalPane>().Any(p=>p.State==ConnectionState.Connected));
            var second=w.GetVisualDescendants().OfType<TerminalPane>().Single();Assert.NotSame(pane,second);
            vm.Select(tab);Dispatcher.UIThread.RunJobs();Assert.Same(pane,w.GetVisualDescendants().OfType<TerminalPane>().Single());
            pane.Terminal.Focus();await Until(()=>pane.Terminal.IsFocused);Dispatcher.UIThread.RunJobs();w.KeyTextInput("hello ✓");await Until(()=>string.Join("\n",pane.Terminal.Emulator.GetVisibleLines()).Contains("hello ✓"));
            Assert.NotNull(vm.Hosts[0].LastConnectedAt);
            Click(FindButton(w,"Rozłącz"));await Until(()=>pane.Completion.IsCompleted);Assert.Equal(ConnectionState.Disconnected,pane.State);Assert.Equal(ConnectionState.Connected,second.State);
            Click(FindButton(w,"Połącz ponownie"));await Until(()=>pane.State==ConnectionState.Connected);Assert.Empty(w.OwnedWindows);
            vm.Close(tab);await Until(()=>pane.Completion.IsCompleted);Assert.Single(vm.Tabs);
        }finally {if(w is not null){w.Close();await Until(()=>!w.IsVisible);}if(Directory.Exists(root))Directory.Delete(root,true);}
    }
    [AvaloniaFact] public async Task ClosingTabCancelsPasswordDialogWithoutConnecting()
    {
        var vm=TestWorkspace.Create();var connector=new NeverConnect();var w=new MainWindow(vm,new PreferencesMemory(),connector);w.Show();
        try{
            Click(w.GetVisualDescendants().OfType<Button>().First(b=>Equals(b.Content,"Połącz")));await Until(()=>w.OwnedWindows.Any());var tab=vm.Active;
            Assert.Contains(w.OwnedWindows.Single().GetVisualDescendants().OfType<TextBox>(),t=>t.Name=="SshSecret"&&t.PasswordChar=='●');
            vm.Close(tab);await Until(()=>!w.OwnedWindows.Any());Assert.Equal(0,connector.Calls);Assert.All(vm.Hosts,h=>Assert.Null(h.LastConnectedAt));
        }finally{w.Close();}
    }
    sealed class NeverConnect:ISshConnector
    {
        public int Calls;
        public Task<ISshSession> ConnectAsync(Host h,string? secret,TerminalSize size,Func<HostKeyChallenge,CancellationToken,Task<bool>> approve,TimeSpan timeout,CancellationToken ct=default){Calls++;throw new InvalidOperationException("Unexpected connection");}
    }
}
