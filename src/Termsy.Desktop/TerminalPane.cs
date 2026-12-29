using System.IO;
using System.Text;
using System.Threading.Channels;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Controls.Presenters;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Termsy.Core;
namespace Termsy.Desktop;

public enum ConnectionState { AwaitingCredentials, Connecting, Connected, Disconnected, Error }
public sealed class TerminalPane : DockPanel, IAsyncDisposable
{
    readonly Host host;readonly ISshConnector connector;readonly Func<CancellationToken,Task<string?>> credentials;
    readonly Func<HostKeyChallenge,CancellationToken,Task<bool>> approve;
    readonly Func<Host,Task> recordSuccess;readonly Func<Exception,CancellationToken,Task> showError;readonly Func<string,string> localize;
    readonly TextBlock status=new(){VerticalAlignment=VerticalAlignment.Center,TextWrapping=TextWrapping.Wrap,Foreground=Brushes.White};
    readonly Button stop=new(){MinHeight=28},retry=new(){MinHeight=28};readonly ScrollBar scroll=new(){Orientation=Orientation.Vertical,Width=10,Opacity=0};
    readonly DispatcherTimer scrollIdle=new(){Interval=TimeSpan.FromMilliseconds(750)};
    readonly TextBox searchBox=new(){Watermark="Search terminal...",MinHeight=32,Width=260,VerticalContentAlignment=VerticalAlignment.Center,CornerRadius=new Avalonia.CornerRadius(UiTokens.ControlRadius)};
    readonly TextBlock searchCount=new(){VerticalAlignment=VerticalAlignment.Center,MinWidth=54,FontSize=12};
    readonly Border searchBar; List<TerminalMatch> matches=[]; int matchIndex=-1;
    CancellationTokenSource? attempt;ISshSession? session;Task running=Task.CompletedTask;bool disposed,updatingScroll;TerminalSize size=new(80,24);
    public SshTerminalView Terminal {get;}=new();
    public ConnectionState State {get;private set;}=ConnectionState.Disconnected;
    public string? Warning {get;private set;}
    public event Action? Changed;
    public Task Completion=>running;
    readonly SolidColorBrush accent=new(),hover=new(),pressed=new();
    public TerminalPane(Host host,ISshConnector connector,Func<CancellationToken,Task<string?>> credentials,Func<HostKeyChallenge,CancellationToken,Task<bool>> approve,Func<Host,Task> recordSuccess,Func<Exception,CancellationToken,Task> showError,Func<string,string> localize,Preferences preferences)
    {
        this.host=host;this.connector=connector;this.credentials=credentials;this.approve=approve;this.recordSuccess=recordSuccess;this.showError=showError;this.localize=localize;
        LastChildFill=true;
        StyleAction(stop,"M 8,1 L 8,8 M 4,3 A 6,6 0 1 0 12,3");StyleAction(retry,"M 13,5 A 6,6 0 1 0 14,11 M 13,1 L 13,5 L 9,5");
        var toolbar=new DockPanel{Margin=new Avalonia.Thickness(14,5),LastChildFill=true};
        var actions=new StackPanel{Orientation=Orientation.Horizontal,Spacing=8};actions.Children.Add(stop);actions.Children.Add(retry);
        var more=new Button{Content=AppIcons.Make(AppIcons.More,16,accent),MinHeight=28,Padding=new Avalonia.Thickness(8,4),Background=Brushes.Transparent,BorderThickness=new Avalonia.Thickness(0),Foreground=accent};ToolTip.SetTip(more,localize("More"));
        var menu=new ContextMenu();
        var searchItem=new MenuItem{Header=localize("SearchTerminal")};searchItem.Click+=(_,_)=>ToggleSearch();menu.Items.Add(searchItem);
        var copyItem=new MenuItem{Header=localize("CopyAll")};copyItem.Click+=(_,_)=>_=CopyAllAsync();menu.Items.Add(copyItem);
        var pasteItem=new MenuItem{Header=localize("Paste")};pasteItem.Click+=(_,_)=>_=Terminal.PasteAsync();menu.Items.Add(pasteItem);
        var exportItem=new MenuItem{Header=localize("ExportScrollback")};exportItem.Click+=(_,_)=>_=ExportScrollbackAsync();menu.Items.Add(exportItem);
        more.Click+=(_,_)=>menu.Open(more);actions.Children.Add(more);SetDock(actions,Dock.Right);toolbar.Children.Add(actions);toolbar.Children.Add(status);SetDock(toolbar,Dock.Top);Children.Add(toolbar);
        var searchButtons=new StackPanel{Orientation=Orientation.Horizontal,Spacing=4};
        var prev=new Button{Content=AppIcons.Make(AppIcons.ChevronUp,14,accent),MinHeight=28,Padding=new Avalonia.Thickness(8,2)};prev.Click+=(_,_)=>MoveMatch(-1);
        var next=new Button{Content=AppIcons.Make(AppIcons.ChevronDown,14,accent),MinHeight=28,Padding=new Avalonia.Thickness(8,2)};next.Click+=(_,_)=>MoveMatch(1);
        var close=new Button{Content=AppIcons.Make(AppIcons.Close,14,accent),MinHeight=28,Padding=new Avalonia.Thickness(8,2)};close.Click+=(_,_)=>ToggleSearch();
        searchButtons.Children.Add(prev);searchButtons.Children.Add(next);searchButtons.Children.Add(close);
        searchBar=new Border{Child=new StackPanel{Orientation=Orientation.Horizontal,Spacing=6,Children={searchBox,searchCount,searchButtons}},Padding=new Avalonia.Thickness(14,6),IsVisible=false};
        SetDock(searchBar,Dock.Top);Children.Add(searchBar);
        searchBox.TextChanged+=(_,_)=>UpdateSearch();
        SetDock(scroll,Dock.Right);Children.Add(scroll);Children.Add(new Border{Padding=new Avalonia.Thickness(14,8,12,10),Child=Terminal});
        Terminal.SearchRequested+=ToggleSearch;
        stop.Click+=async(_,_)=>await StopAsync();retry.Click+=(_,_)=>Start();
        Terminal.Input+=QueueInput;Terminal.GridChanged+=s=>{size=s;pendingSize=s;resizeTimer.Stop();resizeTimer.Start();};
        Terminal.ViewportChanged+=UpdateScroll;
        Terminal.UiWarning+=key=>{Warning=key;UpdateStatus();};
        scroll.Scroll+=(_,_)=>{if(!updatingScroll){Terminal.ScrollTo((int)scroll.Value);scroll.Opacity=1;scrollIdle.Stop();scrollIdle.Start();}};
        scrollIdle.Tick+=(_,_)=>{scrollIdle.Stop();scroll.Opacity=0;};
        Terminal.PointerWheelChanged+=(_,_)=>{scroll.Opacity=1;scrollIdle.Stop();scrollIdle.Start();};
        resizeTimer.Tick+=async(_,_)=>{resizeTimer.Stop();if(session is {} current&&State==ConnectionState.Connected){try{await current.ResizeAsync(pendingSize);}catch(Exception e) when(e is SshFailureException or ObjectDisposedException){attempt?.Cancel();}}};
        Apply(preferences);
    }
    readonly DispatcherTimer resizeTimer=new(){Interval=TimeSpan.FromMilliseconds(100)};TerminalSize pendingSize=new(80,24);
    Channel<byte[]>? input;
    void QueueInput(string text)
    {
        if(State!=ConnectionState.Connected||input is null||string.IsNullOrEmpty(text))return;
        var bytes=Encoding.UTF8.GetBytes(text);if(bytes.Length>65536||!input.Writer.TryWrite(bytes)){Warning="InputOverflow";attempt?.Cancel();}
    }
    void UpdateScroll(){updatingScroll=true;scroll.Maximum=Terminal.Emulator.Buffer.YBase;scroll.ViewportSize=Terminal.Emulator.Rows;scroll.Value=Terminal.Emulator.Buffer.ViewportY;scroll.IsVisible=scroll.Maximum>0;updatingScroll=false;}
    public void Apply(Preferences prefs,bool? systemLight=null){var palette=ThemePalette.Resolve(prefs.Theme,systemLight??ActualThemeVariant==Avalonia.Styling.ThemeVariant.Light);Background=Brush.Parse(palette.Surface);status.Foreground=Brush.Parse(palette.Muted);accent.Color=Color.Parse(palette.Accent);hover.Color=Color.FromArgb(24,accent.Color.R,accent.Color.G,accent.Color.B);pressed.Color=Color.FromArgb(42,accent.Color.R,accent.Color.G,accent.Color.B);Terminal.Apply(prefs,systemLight);UpdateStatus();}
    void StyleAction(Button button,string geometry)
    {
        button.Height=32;button.Padding=new Avalonia.Thickness(8,4);button.Background=Brushes.Transparent;button.BorderThickness=new Avalonia.Thickness(0);button.Foreground=accent;
        button.Template=new FuncControlTemplate<Button>((owner,_)=>{
            var icon=new Avalonia.Controls.Shapes.Path{Data=Geometry.Parse(geometry),Stroke=accent,StrokeThickness=1.6,Width=16,Height=16,VerticalAlignment=VerticalAlignment.Center,Effect=new DropShadowEffect{Color=Color.Parse("#8860DB"),BlurRadius=3,Opacity=.2,OffsetY=1}};
            var label=new ContentPresenter{Content=owner.Content,Foreground=accent,VerticalContentAlignment=VerticalAlignment.Center};
            var row=new StackPanel{Orientation=Orientation.Horizontal,Spacing=7,VerticalAlignment=VerticalAlignment.Center};row.Children.Add(icon);row.Children.Add(label);
            var surface=new Border{CornerRadius=new Avalonia.CornerRadius(UiTokens.ControlRadius),Padding=owner.Padding,Background=Brushes.Transparent,Child=row};
            void Update(){label.Content=owner.Content;surface.Background=owner.IsEnabled?(owner.IsPressed?pressed:owner.IsPointerOver?hover:Brushes.Transparent):Brushes.Transparent;surface.Opacity=owner.IsEnabled?1:.4;}
            owner.PropertyChanged+=(_,e)=>{if(e.Property==Button.ContentProperty||e.Property==Button.IsPressedProperty||e.Property==IsPointerOverProperty||e.Property==IsEnabledProperty)Update();};Update();return surface;
        });
    }
    void SetState(ConnectionState value){State=value;UpdateStatus();Changed?.Invoke();}
    void UpdateStatus(){status.Text=$"{host.User}@{host.Address}:{host.Port}  ·  {localize(State.ToString())}"+(Warning is null?"":"  ·  "+localize(Warning));stop.Content=localize(State==ConnectionState.Connected?"Disconnect":"Cancel");retry.Content=localize("Reconnect");stop.IsEnabled=State is ConnectionState.AwaitingCredentials or ConnectionState.Connecting or ConnectionState.Connected;retry.IsEnabled=State is ConnectionState.Disconnected or ConnectionState.Error;}
    public void Start(){if(disposed||!running.IsCompleted)return;running=RunAsync();}
    async Task RunAsync()
    {
        attempt?.Dispose();attempt=new();var token=attempt.Token;Warning=null;input=Channel.CreateBounded<byte[]>(64);Task writes=Task.CompletedTask;
        try {
            SetState(ConnectionState.AwaitingCredentials);var secret=await credentials(token);if(secret is null){SetState(ConnectionState.Disconnected);return;}
            token.ThrowIfCancellationRequested();SetState(ConnectionState.Connecting);
            try{session=await connector.ConnectAsync(host,secret,size,approve,TimeSpan.FromMinutes(1),token);}finally{secret=null;}
            token.ThrowIfCancellationRequested();SetState(ConnectionState.Connected);Terminal.Focus();
            writes=WriteLoop(session,input.Reader,token);
            try{await recordSuccess(host);}catch(Exception e) when(e is IOException or InvalidOperationException or UnauthorizedAccessException){Warning="HistoryError";UpdateStatus();}
            await foreach(var bytes in session.ReadAllAsync(token)) {await Dispatcher.UIThread.InvokeAsync(()=>{if(!disposed)Terminal.Feed(bytes);});}
            SetState(ConnectionState.Disconnected);
        }catch(OperationCanceledException){if(!disposed)SetState(ConnectionState.Disconnected);}
        catch(Exception e) when(e is SshFailureException or IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException){if(!disposed){SetState(ConnectionState.Error);await showError(e,token);}}
        finally {
            attempt.Cancel();input.Writer.TryComplete();
            if(session is {} current){session=null;try{await current.DisposeAsync();}catch(Exception e) when(e is IOException or SshFailureException or ObjectDisposedException){}}
            try{await writes;}catch(OperationCanceledException){}catch(SshFailureException){}
            if(!disposed)UpdateStatus();
        }
    }
    async Task WriteLoop(ISshSession current,ChannelReader<byte[]> reader,CancellationToken token)
    {
        try{await foreach(var bytes in reader.ReadAllAsync(token))await current.WriteAsync(bytes,token);}
        catch(Exception e) when(e is SshFailureException or ObjectDisposedException){Warning="WriteError";attempt?.Cancel();}
    }
    void ToggleSearch()
    {
        if (disposed) return;
        searchBar.IsVisible = !searchBar.IsVisible;
        if (searchBar.IsVisible) { searchBox.Focus(); UpdateSearch(); }
        else { searchBox.Text = ""; matches.Clear(); matchIndex = -1; Terminal.ClearSelection(); Terminal.Focus(); }
    }
    void UpdateSearch()
    {
        var query = searchBox.Text ?? "";
        matches = string.IsNullOrEmpty(query) ? [] : Terminal.FindMatches(query, false).ToList();
        matchIndex = matches.Count > 0 ? 0 : -1;
        if (matchIndex >= 0) Terminal.SelectMatch(matches[matchIndex]); else Terminal.ClearSelection();
        searchCount.Text = matches.Count == 0 ? (string.IsNullOrEmpty(query) ? "" : localize("SearchNoMatches")) : $"1/{matches.Count}";
    }
    void MoveMatch(int delta)
    {
        if (matches.Count == 0) return;
        matchIndex = ((matchIndex + delta) % matches.Count + matches.Count) % matches.Count;
        Terminal.SelectMatch(matches[matchIndex]);
        searchCount.Text = $"{matchIndex + 1}/{matches.Count}";
    }
    async Task CopyAllAsync()
    {
        try { var clipboard = TopLevel.GetTopLevel(this)?.Clipboard; if (clipboard is not null) await clipboard.SetTextAsync(Terminal.GetBufferText()); }
        catch (Exception e) when (e is IOException or InvalidOperationException or NotSupportedException or System.Runtime.InteropServices.ExternalException) { Warning = "ClipboardError"; UpdateStatus(); }
    }
    async Task ExportScrollbackAsync()
    {
        try
        {
            var top = TopLevel.GetTopLevel(this); var provider = top?.StorageProvider; if (provider is null) return;
            var file = await provider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = localize("ExportScrollback"), SuggestedFileName = "termsy-scrollback.txt",
                FileTypeChoices = new[] { new FilePickerFileType("Text") { Patterns = new[] { "*.txt" } } }
            });
            if (file is null) return;
            await using var stream = await file.OpenWriteAsync(); var bytes = Encoding.UTF8.GetBytes(Terminal.GetBufferText());
            await stream.WriteAsync(bytes); await stream.FlushAsync();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException or NotSupportedException) { Warning = "ExportFailed"; UpdateStatus(); }
    }
    public async Task StopAsync(){attempt?.Cancel();await running;}
    public async ValueTask DisposeAsync(){if(disposed)return;disposed=true;Changed=null;resizeTimer.Stop();scrollIdle.Stop();attempt?.Cancel();await running;attempt?.Dispose();Terminal.Dispose();}
}
