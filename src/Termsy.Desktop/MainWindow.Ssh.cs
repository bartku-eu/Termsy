using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Termsy.Core;
namespace Termsy.Desktop;
public partial class MainWindow
{
    readonly ISshConnector? sshConnector;readonly ISecretStore sshSecrets;
    readonly Dictionary<Tab,TerminalPane> panes=new();readonly List<Task> cleanup=new();bool allowClose,closing;
    void OpenSettings(){var existing=vm.Tabs.FirstOrDefault(t=>t.View=="Settings");if(existing is not null){vm.Select(existing);return;}if(vm.Active.Host is not null)vm.Add();vm.Navigate("Settings");}
    string TabTitle(Tab tab) => tab.View!="Terminal"?L(tab.View):$"{(panes.TryGetValue(tab,out var p)?p.State switch {ConnectionState.Connected=>"●",ConnectionState.Connecting or ConnectionState.AwaitingCredentials=>"◌",ConnectionState.Error=>"!",_=>"○"}:"○")}  {tab.Host?.Name}";
    string TabHint(Tab tab)=>tab.View=="Terminal"?$"{tab.Host?.Name} ({tab.Host?.Address}:{tab.Host?.Port}) · {L(panes.TryGetValue(tab,out var p)?p.State.ToString():"Disconnected")}":L(tab.View);
    void RequestConnect(Host host)
    {
        if(closing)return;if(sshConnector is null){_=NoticeAsync("SshUnavailable");return;}
        var tab=vm.Active;if(panes.ContainsKey(tab))return;
        var useSaved=true;
        async Task ReportError(Exception error,CancellationToken ct){if(error is SshFailureException {Kind:SshFailureKind.Authentication or SshFailureKind.InvalidKey})useSaved=false;await ShowSshErrorAsync(error,ct);}
        var pane=new TerminalPane(host,sshConnector,ct=>GetSecretAsync(host,ct,useSaved),ApproveKeyAsync,vm.RecordSuccessfulConnectionAsync,ReportError,L,prefs);
        pane.Changed+=OnSessionChanged;panes.Add(tab,pane);vm.Connect(host);pane.Start();
    }
    void OnSessionChanged(){if(!closing)Render();}
    void SynchronizeSessions()
    {
        foreach(var tab in panes.Keys.Where(t=>!vm.Tabs.Contains(t)).ToArray()){var pane=panes[tab];panes.Remove(tab);pane.Changed-=OnSessionChanged;TrackCleanup(pane.DisposeAsync().AsTask());}
    }
    void TrackCleanup(Task task){cleanup.Add(task);_=RemoveCompletedAsync(task);}
    async Task RemoveCompletedAsync(Task task){try{await task;}catch(Exception e) when(e is IOException or SshFailureException or OperationCanceledException or InvalidOperationException){}finally{cleanup.Remove(task);}}
    async Task CloseTabAsync(Tab tab){if(closing||!vm.Tabs.Contains(tab))return;if(vm.Tabs.Count==1){Close();return;}vm.Close(tab);try{await Task.WhenAll(cleanup.ToArray());}catch(Exception e) when(e is IOException or SshFailureException or OperationCanceledException or InvalidOperationException){}}
    async void OnClosingSsh(object? sender,WindowClosingEventArgs e)
    {
        if(allowClose)return;e.Cancel=true;if(closing)return;closing=true;root.IsEnabled=false;
        try{foreach(var pane in panes.Values){pane.Changed-=OnSessionChanged;TrackCleanup(pane.DisposeAsync().AsTask());}await Task.WhenAll(cleanup.ToArray());}
        catch(Exception error) when(error is IOException or SshFailureException or OperationCanceledException or InvalidOperationException){}
        finally{SaveSessionNow();allowClose=true;Close();}
    }
    async Task<T?> ShowCancelableAsync<T>(Window dialog,CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        DecorateDialog(dialog);
        using var registration=token.Register(()=>Dispatcher.UIThread.Post(()=>{if(dialog.IsVisible)dialog.Close(default(T));}));
        var result=await dialog.ShowDialog<T?>(this);token.ThrowIfCancellationRequested();return result;
    }
    async Task<string?> GetSecretAsync(Host host,CancellationToken token,bool useSaved=true)
    {
        var warning="SecretTemporary";
        if(useSaved&&host.SecretId is {} id){try{var saved=await sshSecrets.ReadAsync(id,token);if(saved is not null)return saved;warning="SavedSecretMissing";}catch(SecretStoreUnavailableException){warning="SavedSecretUnavailable";}}
        var dialog=new Window{RequestedThemeVariant=RequestedThemeVariant,Title=L(host.Auth=="Key"?"Passphrase":"Password"),Width=500,SizeToContent=SizeToContent.Height,CanResize=false,WindowStartupLocation=WindowStartupLocation.CenterOwner};
        var input=new TextBox {Name="SshSecret",PasswordChar='●',MaxLength=1280,MinHeight=40,Watermark=L(host.Auth=="Key"?"PassphraseOptional":"Password")};
        var explanation=Text(L(warning),13,Muted);explanation.TextWrapping=TextWrapping.Wrap;
        var connect=Button(L("Connect"),()=>{var secret=input.Text??"";input.Text="";dialog.Close(secret);},true);connect.IsDefault=true;
        var cancel=Button(L("Cancel"),()=>dialog.Close(null));cancel.IsCancel=true;
        dialog.Content=new Border{Padding=new Thickness(24),Child=Stack(Text($"{host.User}@{host.Address}:{host.Port}"),explanation,input,connect,cancel)};
        dialog.Opened+=(_,_)=>input.Focus();
        try{return await ShowCancelableAsync<string>(dialog,token);}finally{input.Text="";}
    }
    Task<bool> ApproveKeyAsync(HostKeyChallenge challenge,CancellationToken token) => Dispatcher.UIThread.InvokeAsync(async()=>{
        var dialog=new Window{RequestedThemeVariant=RequestedThemeVariant,Title=L("VerifyHostKey"),Width=560,SizeToContent=SizeToContent.Height,CanResize=false,WindowStartupLocation=WindowStartupLocation.CenterOwner};
        var help=Text(L("UnknownHostKey"));help.TextWrapping=TextWrapping.Wrap;
        var fingerprint=new TextBox{Text=$"{challenge.Address}:{challenge.Port}\n{challenge.Algorithm}\n{challenge.Fingerprint}",IsReadOnly=true,AcceptsReturn=true,TextWrapping=TextWrapping.Wrap};
        var approve=Button(L("TrustAndConnect"),()=>dialog.Close(true),true);var reject=Button(L("Cancel"),()=>dialog.Close(false));reject.IsCancel=true;
        dialog.Content=new Border{Padding=new Thickness(24),Child=Stack(help,fingerprint,approve,reject)};dialog.Opened+=(_,_)=>reject.Focus();
        return await ShowCancelableAsync<bool>(dialog,token);
    });
    async Task ShowSshErrorAsync(Exception error,CancellationToken token)
    {
        if(token.IsCancellationRequested||closing)return;
        var key=error is SshFailureException ssh?"Ssh"+ssh.Kind:"SshStorageError";
        var message=L(key);
        if(error is HostKeyChangedException changed)message+=$"\n\n{changed.Current.Address}:{changed.Current.Port}\n{L("PreviousFingerprint")}: {changed.PreviousFingerprint}\n{L("CurrentFingerprint")}: {changed.Current.Fingerprint}";
        var dialog=new Window{RequestedThemeVariant=RequestedThemeVariant,Title=L("ConnectionError"),Width=580,SizeToContent=SizeToContent.Height,CanResize=false,WindowStartupLocation=WindowStartupLocation.CenterOwner};
        var text=Text(message);text.TextWrapping=TextWrapping.Wrap;var close=Button(L("Close"),()=>dialog.Close(false));close.IsCancel=true;
        var buttons=new StackPanel{Orientation=Orientation.Horizontal,Spacing=12};
        if(error is HostKeyChangedException)buttons.Children.Add(Button(L("ManageTrustedHosts"),()=>{dialog.Close(false);OpenSettings();}));
        buttons.Children.Add(close);
        dialog.Content=new Border{Padding=new Thickness(24),Child=Stack(text,buttons)};
        try{await ShowCancelableAsync<bool>(dialog,token);}catch(OperationCanceledException){}
    }
}
