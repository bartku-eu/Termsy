using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Styling;
using Avalonia.Controls.Templates;
using Avalonia.Controls.Presenters;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Avalonia.VisualTree;
using System.Text;
using System.Text.Json;
using Termsy.Core;
namespace Termsy.Desktop;
public partial class MainWindow : Window
{
    readonly Workspace vm; readonly IPreferencesStore store; Preferences prefs;
    readonly IKnownHostStore? knownHosts; readonly ISessionStore? sessionStore;
    readonly DispatcherTimer sessionSaveTimer = new() { Interval = TimeSpan.FromMilliseconds(500) };
    bool sessionReady;
    Dictionary<string,string[]> strings;
    readonly DockPanel root = new(); StackPanel tabs = new() { Orientation = Orientation.Horizontal, Spacing = 5 };
    readonly ContentControl body = new(); Host? editing; bool light;
    readonly Border windowFrame = new() { BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), ClipToBounds = true };
    bool preferencesWritable = true; bool preferencesBusy;
    ThemePalette Palette=>ThemePalette.Resolve(prefs.Theme,light);
    IBrush Surface => Brush(Palette.Surface);
    IBrush Panel => Brush(Palette.Panel); IBrush Muted => Brush(Palette.Muted);
    static IBrush Brush(string color) => Avalonia.Media.Brush.Parse(color);
    string L(string key) => strings.TryGetValue(key,out var values) ? values[prefs.Language == "en" ? 1 : 0] : key;
    public MainWindow(Workspace workspace, IPreferencesStore preferences, ISshConnector? connector=null,ISecretStore? secretStore=null,IKnownHostStore? knownHosts=null,ISessionStore? sessionStore=null)
    {
        vm = workspace; store = preferences;sshConnector=connector;sshSecrets=secretStore??new UnavailableSecretStore();this.knownHosts=knownHosts;this.sessionStore=sessionStore;
        sessionSaveTimer.Tick+=(_,_)=>{sessionSaveTimer.Stop();SaveSessionNow();};
        try {prefs=store.Load();} catch(Exception e) when(e is IOException or UnauthorizedAccessException or System.Text.Json.JsonException) {prefs=new();preferencesWritable=false;}
        DataContext = vm;
        using var stream = typeof(MainWindow).Assembly.GetManifestResourceStream("Termsy.Desktop.Resources.Strings.json")!;
        strings = JsonSerializer.Deserialize<Dictionary<string,string[]>>(stream)!;
        Title = "Termsy"; FontFamily = new FontFamily("Segoe UI, DejaVu Sans"); Width = 1120; Height = 790; MinWidth = 760; MinHeight = 560;
        Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://Termsy.Desktop/Assets/termsy.ico")));
        ExtendClientAreaToDecorationsHint = true; ExtendClientAreaChromeHints = ExtendClientAreaChromeHints.NoChrome; ExtendClientAreaTitleBarHeightHint = 42;
        TransparencyLevelHint = new[] { WindowTransparencyLevel.AcrylicBlur, WindowTransparencyLevel.Blur, WindowTransparencyLevel.None };
        windowFrame.Child = root; Content = windowFrame; vm.PropertyChanged += (_,_) => { Render(); ScheduleSessionSave(); }; ActualThemeVariantChanged += (_,_) => Render();
        PropertyChanged += (_, e) => { if (e.Property == WindowStateProperty || e.Property.Name == "RenderScaling") Avalonia.Threading.Dispatcher.UIThread.Post(UpdateWindowInsets); };
        PositionChanged += (_, _) => Avalonia.Threading.Dispatcher.UIThread.Post(UpdateWindowInsets);
        Opened += (_, _) => UpdateWindowInsets();
        SizeChanged+=(_,_)=>UpdateTabWidths();
        Opened += async (_, _) => {if(!vm.IsLoaded)await RunAsync(vm.LoadAsync,"LoadError");RestoreSession();};
        Closing+=OnClosingSsh;
        AddHandler(KeyDownEvent,(_,e) => { if(e.KeyModifiers == KeyModifiers.Control) { if(e.Key == Key.T){vm.Add();e.Handled=true;} if(e.Key == Key.W){_=CloseTabAsync(vm.Active);e.Handled=true;} if(e.Key == Key.Tab){vm.Select(vm.Tabs[(vm.Tabs.IndexOf(vm.Active)+1)%vm.Tabs.Count]);e.Handled=true;} } },RoutingStrategies.Tunnel);
        Render();
    }
    TextBlock Text(string value, double size = 14, IBrush? color = null) => new() { Text = value, FontSize = size, Foreground = color ?? Foreground, VerticalAlignment = VerticalAlignment.Center };
    async Task NoticeAsync(string key)
    {
        var dialog=new Window {RequestedThemeVariant=RequestedThemeVariant,Title=L("Notice"),Width=460,SizeToContent=SizeToContent.Height,CanResize=false,WindowStartupLocation=WindowStartupLocation.CenterOwner};
        var message=Text(L(key));message.TextWrapping=TextWrapping.Wrap;
        dialog.Content=new Border {Padding=new Thickness(22),Child=Stack(message,Button(L("Close"),dialog.Close))};
        DecorateDialog(dialog);await dialog.ShowDialog(this);
    }
    async Task<bool> RunAsync(Func<Task> action,string error="SaveError")
    {
        try {await action();return true;}
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or SecretStoreUnavailableException or ArgumentException or InvalidOperationException)
        {await NoticeAsync(e is StoreConflictException?"Conflict":e is SecretStoreUnavailableException?"VaultError":e is ArgumentException?"SecretRequired":error);return false;}
    }
    Button AsyncButton(string label,Func<Task> action,bool primary=false)
    {
        var button=Button(label,()=>{},primary);
        button.Click+=async (_,_)=>{button.IsEnabled=false;try{await action();}finally{button.IsEnabled=true;}};return button;
    }
    Button Button(string text, Action action, bool primary = false) { var b = new Button { Content = text, MinHeight = 40, Padding = new Thickness(14,8), CornerRadius = new CornerRadius(10), VerticalContentAlignment=VerticalAlignment.Center, Background = primary ? Brush(light?Palette.Accent:"#7136D6") : Panel, Foreground = primary ? Brushes.White : Foreground, BorderBrush = Brush(Palette.Border), BorderThickness = new Thickness(1) }; b.Click += (_,_)=>action(); ToolTip.SetTip(b,text); return b; }
    void UpdateWindowInsets()
    {
        // Windows keeps resize borders outside the work area when maximized.
        windowFrame.Margin = WindowState == WindowState.Maximized ? OffScreenMargin : new Thickness(0);
        windowFrame.CornerRadius = WindowState == WindowState.Maximized ? new CornerRadius(0) : new CornerRadius(8);
    }
    Button IconButton(string glyph, string label, Action action, string? color = null)
    {
        var ink = color is null ? Foreground : Brush(color);
        object content = glyph;
        var geometry = glyph switch { "×" => "M 3,3 L 15,15 M 15,3 L 3,15", "−" => "M 2,9 L 16,9", "□" => "M 3,3 L 15,3 L 15,15 L 3,15 Z", "+" => "M 9,2 L 9,16 M 2,9 L 16,9", "⚙" => "M 7,1 L 11,1 L 11.5,3 L 13,4 L 15,3.5 L 17,7 L 15.5,8.5 L 15.5,10 L 17,11 L 15,14.5 L 13,14 L 11.5,15 L 11,17 L 7,17 L 6.5,15 L 5,14 L 3,14.5 L 1,11 L 2.5,10 L 2.5,8.5 L 1,7 L 3,3.5 L 5,4 L 6.5,3 Z M 12,9 A 3,3 0 1 1 6,9 A 3,3 0 1 1 12,9", _ => null };
        if (geometry is not null) content = new Avalonia.Controls.Shapes.Path { Data = Geometry.Parse(geometry), Stroke = ink, StrokeThickness = 1.8, Width = 18, Height = 18, Stretch = Stretch.None, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        var button = new Button { Content = content, Width = 42, Height = 34, VerticalAlignment = VerticalAlignment.Center, HorizontalContentAlignment = HorizontalAlignment.Center, VerticalContentAlignment = VerticalAlignment.Center, Padding = new Thickness(0), Background = Brushes.Transparent, BorderThickness = new Thickness(0), Foreground = ink, FontSize = 22 };
        button.Name = glyph switch { "+" => "NewTab", "⚙" => "SettingsButton", "×" => "WindowClose", "−" => "WindowMinimize", "□" => "WindowMaximize", _ => null };
        button.Template = new FuncControlTemplate<Button>((owner, _) => {
            var highlight = new Border { Name = "IconHighlight", CornerRadius = new CornerRadius(5), Margin = new Thickness(2), Background = Brushes.Transparent,
                Child = new ContentPresenter { Background = Brushes.Transparent, Content = owner.Content, Padding = owner.Padding, Foreground = owner.Foreground, HorizontalContentAlignment = owner.HorizontalContentAlignment, VerticalContentAlignment = owner.VerticalContentAlignment } };
            void UpdateHighlight()
            {
                var close = owner.Name == "WindowClose";
                highlight.Background = owner.Name == "TabCaption" ? Brushes.Transparent : owner.IsPressed
                    ? Brush(close ? "#66F36678" : "#509970FF")
                    : owner.IsPointerOver ? Brush(close ? "#3DF36678" : light ? "#269970FF" : "#339970FF") : Brushes.Transparent;
            }
            owner.PropertyChanged += (_, e) => { if (e.Property == IsPointerOverProperty || e.Property == Avalonia.Controls.Button.IsPressedProperty) UpdateHighlight(); };
            UpdateHighlight(); return highlight;
        });
        button.Click += (_, _) => action(); ToolTip.SetTip(button, label); Avalonia.Automation.AutomationProperties.SetName(button, label); return button;
    }
    internal static bool IsTitleBarDragTarget(Visual? source)
    {
        for (var node = source; node is not null; node = node.GetVisualParent())
            if (node is Button || node is TabSurface) return false;
        return true;
    }
    static bool IsPrimaryPress(PointerPressedEventArgs e, Visual relative) =>
        e.Pointer.Type != PointerType.Mouse || e.GetCurrentPoint(relative).Properties.IsLeftButtonPressed;
    static void ToggleMaximize(Window window) => window.WindowState = window.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    void EnableTitleBarDragging(Control bar)
    {
        PixelPoint? dragStartWindow=null; PixelPoint dragStartScreen=default; bool manualMove=false;
        DateTime lastTap=DateTime.MinValue; Point lastTapPoint=default;
        void EndManual(PointerEventArgs e) { if (!manualMove) return; manualMove=false; dragStartWindow=null; e.Pointer.Capture(null); }
        bar.AddHandler(PointerPressedEvent, (_, e) => {
            if (!IsPrimaryPress(e, bar) || !IsTitleBarDragTarget(e.Source as Visual)) return;
            var isMouse = e.Pointer.Type == PointerType.Mouse;
            if (isMouse && e.ClickCount == 2) { ToggleMaximize(this); e.Handled = true; return; }
            if (!isMouse)
            {
                var now=DateTime.UtcNow; var pos=e.GetPosition(bar);
                if ((now-lastTap).TotalMilliseconds < 450 && Math.Abs(pos.X-lastTapPoint.X) < 24 && Math.Abs(pos.Y-lastTapPoint.Y) < 24)
                { lastTap=DateTime.MinValue; ToggleMaximize(this); e.Handled=true; return; }
                lastTap=now; lastTapPoint=pos;
                if (WindowState != WindowState.Normal) return;
                dragStartWindow=Position; dragStartScreen=this.PointToScreen(e.GetPosition(this)); manualMove=true;
                e.Pointer.Capture(bar); e.Handled=true; return;
            }
            BeginMoveDrag(e); e.Handled = true;
        }, RoutingStrategies.Tunnel, true);
        bar.AddHandler(PointerMovedEvent, (_, e) => {
            if (!manualMove || dragStartWindow is null) return;
            var current=this.PointToScreen(e.GetPosition(this));
            Position = new PixelPoint(dragStartWindow.Value.X + current.X - dragStartScreen.X, dragStartWindow.Value.Y + current.Y - dragStartScreen.Y);
            e.Handled=true;
        }, RoutingStrategies.Tunnel, true);
        bar.AddHandler(PointerReleasedEvent, (_, e) => EndManual(e), RoutingStrategies.Tunnel, true);
        bar.PointerCaptureLost += (_, _) => { manualMove=false; dragStartWindow=null; };
    }
    void EnableTabReordering(TabSurface surface, Tab tab)
    {
        Point? start = null; bool dragging = false, middlePressed = false;
        surface.AddHandler(PointerPressedEvent, (_, e) => {
            if(e.Pointer.Type == PointerType.Mouse && e.GetCurrentPoint(surface).Properties.IsMiddleButtonPressed){middlePressed=true;e.Pointer.Capture(surface);e.Handled=true;return;}
            for(var node=e.Source as Visual;node is not null&&node!=surface;node=node.GetVisualParent())
                if(node is Button {Name:"TabClose"})return;
            if (!IsPrimaryPress(e, surface)) return;
            start = e.GetPosition(tabs); dragging = false; e.Pointer.Capture(surface); e.Handled = true;
        }, RoutingStrategies.Tunnel);
        surface.PointerMoved += (_, e) => {
            if (start is not {} origin) return;
            var dx = e.GetPosition(tabs).X - origin.X;
            if (Math.Abs(dx) > 6) dragging = true;
            if (dragging) { surface.RenderTransform = new TranslateTransform(dx,0); surface.Opacity = .8; surface.ZIndex = 10; }
        };
        surface.AddHandler(PointerReleasedEvent, (_, e) => {
            if(middlePressed){middlePressed=false;e.Pointer.Capture(null);e.Handled=true;_=CloseTabAsync(tab);return;}
            if (start is null) return;
            var x = e.GetPosition(tabs).X;
            var destination = tabs.Children.OfType<TabSurface>().Select((b,i) => (Index:i, Distance:Math.Abs(b.Bounds.Center.X-x))).OrderBy(p=>p.Distance).First().Index;
            var moved = dragging; start = null; dragging = false;
            surface.RenderTransform = null; surface.Opacity = 1; surface.ZIndex = tab == vm.Active ? 1 : 0; e.Pointer.Capture(null); e.Handled = true;
            if (moved) vm.MoveTab(tab,destination); else vm.Select(tab);
        }, RoutingStrategies.Tunnel);
        surface.PointerCaptureLost += (_, _) => { start = null; dragging = false; middlePressed=false; surface.RenderTransform = null; surface.Opacity = 1; surface.ZIndex = tab == vm.Active ? 1 : 0; };
    }
    StackPanel Stack(params Control[] children) { var p = new StackPanel { Spacing = 14 }; foreach(var c in children) p.Children.Add(c); return p; }
    Border Card(Control child, double padding = 18) => new() { Child = child, Padding = new Thickness(padding), Background = Panel, CornerRadius = new CornerRadius(12), BorderThickness = new Thickness(1), BorderBrush = Brush(Palette.Border) };
    void Render()
    {
        SynchronizeSessions();
        var requested=ThemePalette.Resolve(prefs.Theme,ActualThemeVariant==ThemeVariant.Light);
        RequestedThemeVariant = prefs.Theme=="System"?ThemeVariant.Default:requested.IsLight?ThemeVariant.Light:ThemeVariant.Dark;
        light = prefs.Theme=="System"?ActualThemeVariant==ThemeVariant.Light:requested.IsLight;
        Background = Brushes.Transparent; TransparencyBackgroundFallback = Surface; body.Background = Surface;
        windowFrame.BorderBrush = new SolidColorBrush(Color.Parse(Palette.Accent),.55);
        Foreground = Brush(Palette.Text);ApplyInputStyles(this);
        root.Children.Clear(); tabs = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2, Margin = new Thickness(8,0) };
        var bar = new DockPanel { Name = "TitleBar", Height = 40, Background = new SolidColorBrush(Color.Parse(Palette.Chrome),.88), LastChildFill = true };
        var chrome = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 0, Margin = new Thickness(4,0), VerticalAlignment = VerticalAlignment.Center };
        chrome.Children.Add(IconButton("⚙",L("Settings"),OpenSettings)); chrome.Children.Add(IconButton("−",L("Minimize"),()=>WindowState = WindowState.Minimized,"#53A7FF")); chrome.Children.Add(IconButton("□",L("Maximize"),()=>WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized,"#45CD87")); chrome.Children.Add(IconButton("×",L("Close"),Close,"#F36678"));
        DockPanel.SetDock(chrome,Dock.Right); bar.Children.Add(chrome);
        var brand = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 7, Margin = new Thickness(12,0,12,0) }; brand.Children.Add(new Image { Source = new Bitmap(AssetLoader.Open(new Uri("avares://Termsy.Desktop/Assets/termsy.ico"))), Width = 24, Height = 24 }); var brandText = Text("Termsy",14); brandText.FontWeight = FontWeight.Bold; brand.Children.Add(brandText); DockPanel.SetDock(brand,Dock.Left); bar.Children.Add(brand);
        foreach(var tab in vm.Tabs) {
            var active = tab == vm.Active;
            var row = new DockPanel {Background=Brushes.Transparent};
            var close = IconButton("×",L("CloseTab"),()=>_=CloseTabAsync(tab)); close.Name = "TabClose"; close.Width = 24; close.Height = 30; close.Margin=new Thickness(0,0,6,0);
            var closeIcon = (Avalonia.Controls.Shapes.Path)close.Content!; closeIcon.RenderTransform = new ScaleTransform(.5,.5); closeIcon.RenderTransformOrigin = RelativePoint.Center;
            DockPanel.SetDock(close,Dock.Right); row.Children.Add(close);
            var caption = IconButton(TabTitle(tab),TabHint(tab),()=>{}); caption.Name = "TabCaption"; caption.Content=new TextBlock{Text=TabTitle(tab),TextTrimming=TextTrimming.CharacterEllipsis,VerticalAlignment=VerticalAlignment.Center,Foreground=Foreground,FontSize=13};caption.Width = double.NaN; caption.MinWidth = 0;caption.FontSize = 13; caption.Foreground = Foreground; caption.Padding = new Thickness(12,0,8,0); caption.VerticalAlignment = VerticalAlignment.Center; row.Children.Add(caption);
            caption.Tag = tab;
            caption.HorizontalContentAlignment = HorizontalAlignment.Left;
            var nextIsActive=vm.Tabs.IndexOf(tab)+1<vm.Tabs.Count&&vm.Tabs[vm.Tabs.IndexOf(tab)+1]==vm.Active;
            var surface = new TabSurface { Name = "TabSurface", IsActive = active, ZIndex = active ? 1 : 0, Child = row, CornerRadius = new CornerRadius(9,9,0,0), Background = active ? Surface : Brushes.Transparent,HoverBrush=new SolidColorBrush(Color.Parse(Palette.Accent),.09),SeparatorBrush=nextIsActive?null:Brush(Palette.Border), Margin = new Thickness(0,4,0,0), Height = 36 };
            EnableTabReordering(surface,tab); tabs.Children.Add(surface);
        }
        var addTab=IconButton("+",L("NewTab"),vm.Add);addTab.Width=32;tabs.Children.Add(addTab);UpdateTabWidths();
        var tabScroll = new ScrollViewer { Content = tabs, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Hidden, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };
        bar.Children.Add(tabScroll); EnableTitleBarDragging(bar);
        DockPanel.SetDock(bar,Dock.Top); root.Children.Add(bar);
        var status = Text(L(!vm.IsLoaded?"Loading":vm.LoadFailed?"LoadError":vm.SecretCleanupPending?"CleanupPending":!preferencesWritable?"PreferencesError":"Stage3"),11,Muted); status.TextWrapping=TextWrapping.Wrap;status.Margin = new Thickness(22,8); var footer = new Border { Child = status, Background = Surface }; DockPanel.SetDock(footer,Dock.Bottom); root.Children.Add(footer);
        foreach(var pane in panes.Values)pane.Apply(prefs,light);
        body.Content = vm.Active.View switch { "Settings"=>Settings(), "Form"=>Form(), "Hosts"=>Hosts(), "Terminal"=>panes.TryGetValue(vm.Active,out var terminal)?terminal:DisconnectedTerminal(vm.Active), _=>Home() };
        root.Children.Add(body);
    }
    Control Page(Control child) => new TransientScrollViewer { Content = new Border { Padding = new Thickness(30,24), Child = child }, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };
    Control SearchBar(Action<string> changed)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 14 };
        var search = new TextBox { Watermark = L("Search"), Height = 44, VerticalContentAlignment = VerticalAlignment.Center, Padding = new Thickness(14,0), CornerRadius = new CornerRadius(12) };
        search.TextChanged += (_,_)=>changed(search.Text ?? ""); grid.Children.Add(search);
        var add = Button("+  " + L("New"),()=> { editing = null; vm.Navigate("Form"); },true);add.IsEnabled=vm.CanEdit; Grid.SetColumn(add,1); grid.Children.Add(add); return grid;
    }
    Control Home()
    {
        var logo = new Image { Source = new Bitmap(AssetLoader.Open(new Uri("avares://Termsy.Desktop/Assets/termsy.png"))), Width = 94, Height = 94 };
        var title = Text("Termsy",38); title.FontWeight = FontWeight.Bold;
        var heading = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 18 }; heading.Children.Add(logo); heading.Children.Add(Stack(title,Text(L("Tagline"),17,Muted)));
        if(vm.LoadFailed)return Page(Stack(heading,Text(L("LoadError")),AsyncButton(L("Reload"),async()=>{await RunAsync(vm.LoadAsync,"LoadError");})));
        if(!vm.IsLoaded)return Page(Stack(heading,Text(L("Loading"))));
        if(vm.Hosts.Count==0)return Page(Stack(heading,Card(Stack(Text(L("EmptyTitle"),24),Text(L("Empty"),16,Muted),Button("+  "+L("New"),()=>{editing=null;vm.Navigate("Form");},true)))));
        var favorites = new AdaptiveHostPanel(); var recent = new StackPanel { Spacing = 8 };var recentTitle=Text(L("Recent"),18);
        void Filter(string query) {
            favorites.Children.Clear(); recent.Children.Clear();var matches=vm.Search(query).ToArray();
            foreach(var host in matches.Where(h=>h.Favorite)) favorites.Children.Add(HostCard(host));
            var searching=!string.IsNullOrWhiteSpace(query);recentTitle.Text=L(searching?"SearchResults":"Recent");
            IEnumerable<Host> rows=searching?matches:matches.Where(h=>h.LastConnectedAt is not null).OrderByDescending(h=>h.LastConnectedAt);
            foreach(var host in rows) recent.Children.Add(HostRow(host,false));
            if(recent.Children.Count==0)recent.Children.Add(Text(L(searching?"NoResults":"NoHistory"),14,Muted));
            if(favorites.Children.Count==0)favorites.Children.Add(Text(L("NoFavorites"),14,Muted));
        }
        Filter("");
        return Page(Stack(heading,SearchBar(Filter),Card(Stack(Section("Favorites"),favorites)),Card(Stack(recentTitle,recent))));
    }
    Control Section(string key) { var p = new DockPanel(); var all = Button(L("SeeAll"),()=>vm.Navigate("Hosts")); DockPanel.SetDock(all,Dock.Right); p.Children.Add(all); p.Children.Add(Text(L(key),18)); return p; }
    Control HostCard(Host h)
    {
        var p = new StackPanel { Spacing = 10 };
        var top = new DockPanel(); var star = AsyncButton("★",async()=>{await RunAsync(()=>vm.ToggleFavoriteAsync(h));}); star.Foreground = Brush("#FFBF3F"); DockPanel.SetDock(star,Dock.Right); top.Children.Add(star); top.Children.Add(Text("▤   " + h.Name,16)); p.Children.Add(top); p.Children.Add(Text(h.Address,14,Muted)); p.Children.Add(Button(L("Connect"),()=>RequestConnect(h))); return Card(p,14);
    }
    Control HostRow(Host h,bool actions)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 12 };
        grid.Children.Add(Button("▤   " + h.Name + "     ·     " + h.Address + (actions ? "     ·     " + h.User + ":" + h.Port : h.LastConnectedAt is {} used?"     ·     "+used.LocalDateTime.ToString("g"):""),()=>RequestConnect(h)));
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4 }; buttons.Children.Add(AsyncButton(h.Favorite ? "★" : "☆",async()=>{await RunAsync(()=>vm.ToggleFavoriteAsync(h));}));
        if(actions) { var menu = new ContextMenu(); foreach(var key in new[]{"Connect","Edit","Duplicate","Delete"}) { var item = new MenuItem { Header = L(key) }; item.Click += async (_,_) => { if(key == "Connect") RequestConnect(h); if(key == "Edit") { editing=h; vm.Navigate("Form"); } if(key=="Duplicate") await RunAsync(()=>vm.DuplicateAsync(h)); if(key=="Delete") { var dialog = new Window { RequestedThemeVariant=RequestedThemeVariant,Title=L("Delete"), Width=390, Height=210, WindowStartupLocation=WindowStartupLocation.CenterOwner, CanResize=false }; var yes=Button(L("Delete"),()=>dialog.Close(true),true); var no=Button(L("Cancel"),()=>dialog.Close(false)); var question=Text(L("Confirm")+"\n"+h.Name);question.TextWrapping=TextWrapping.Wrap;dialog.Content = new Border { Padding=new Thickness(22), Child=Stack(question,yes,no) }; DecorateDialog(dialog);if(await dialog.ShowDialog<bool>(this)) await RunAsync(()=>vm.DeleteAsync(h)); } }; menu.Items.Add(item); } var more=Button("⋯",()=>{}); more.Click += (_,_)=>menu.Open(more); buttons.Children.Add(more); }
        Grid.SetColumn(buttons,1); grid.Children.Add(buttons); return grid;
    }
    Control Hosts()
    {
        var rows = new StackPanel { Spacing=8 }; bool ascending=true; string query="";
        void Filter() { rows.Children.Clear(); var hosts=vm.Search(query); hosts=ascending ? hosts.OrderBy(h=>h.Name) : hosts.OrderByDescending(h=>h.Name); foreach(var h in hosts) rows.Children.Add(HostRow(h,true)); if(!rows.Children.Any()) rows.Children.Add(Text(L("Empty"),16,Muted)); }
        Filter(); return Page(Stack(Button("←  " + L("Home"),()=>vm.Navigate("Home")),Text(L("Hosts"),28),SearchBar(q=>{query=q;Filter();}),HostTransferButtons(),Button(L("Sort"),()=>{ascending=!ascending;Filter();}),AsyncButton(L("Reload"),async()=>{await RunAsync(vm.LoadAsync,"LoadError");}),rows));
    }
    Control Form()
    {
        TextBox Field(string? value,string key) => new() { Text=value, Watermark=L(key), MinHeight=42 };
        var name=Field(editing?.Name,"Name"); var address=Field(editing?.Address,"Address"); var user=Field(editing?.User,"User"); var port=Field((editing?.Port??22).ToString(),"Port");
        var auth=new ComboBox { ItemsSource=new[]{L("Password"),L("Key")}, SelectedIndex=editing?.Auth=="Key" ? 1 : 0, HorizontalAlignment=HorizontalAlignment.Stretch };
        var secret=Field("",editing?.SecretId is not null?"KeepSecret":"Password"); secret.PasswordChar='●';secret.MaxLength=1280;
        var key=Field(editing?.KeyPath,"KeyPath");key.IsVisible=auth.SelectedIndex==1;
        var remember=new CheckBox {Content=L("RememberSecret"),IsChecked=editing?.SecretId is not null};
        secret.IsEnabled=remember.IsChecked==true;remember.IsCheckedChanged+=(_,_)=>secret.IsEnabled=remember.IsChecked==true;
        auth.SelectionChanged+=(_,_)=>{key.IsVisible=auth.SelectedIndex==1;secret.Watermark=L(auth.SelectedIndex==1?"Passphrase":"Password");secret.Text="";};
        var fav=new CheckBox { Content=L("AddFavorite"), IsChecked=editing?.Favorite??false }; var error=Text("",14,Brush("#FF647E"));error.TextWrapping=TextWrapping.Wrap;
        var save=AsyncButton(L("Save"),async()=> {
            if(!Workspace.Valid(name.Text?.Trim()??"",address.Text?.Trim()??"",user.Text?.Trim()??"",port.Text??"")) {error.Text=L("Invalid");return;}
            var keyPath=key.Text?.Trim();
            if(auth.SelectedIndex==1 && !await Task.Run(()=>Path.IsPathFullyQualified(keyPath??"")&&File.Exists(keyPath))) {error.Text=L("InvalidKeyPath");return;}
            var h=(editing??new Host("","","")) with {Name=name.Text!.Trim(),Address=address.Text!.Trim(),User=user.Text!.Trim(),Port=int.Parse(port.Text!),Favorite=fav.IsChecked==true,Auth=auth.SelectedIndex==1?"Key":"Password",KeyPath=auth.SelectedIndex==1?keyPath:null};
            if(await RunAsync(()=>vm.SaveHostAsync(h,remember.IsChecked==true,secret.Text))) {secret.Text="";editing=null;vm.Navigate("Home");}
        },true);save.IsEnabled=vm.CanEdit;
        var actions=new StackPanel {Orientation=Orientation.Horizontal,Spacing=12,HorizontalAlignment=HorizontalAlignment.Right};actions.Children.Add(Button(L("Cancel"),()=>vm.Navigate("Home")));actions.Children.Add(save);
        var secretHelp=Text(L("SecretHelp"),12,Muted);secretHelp.TextWrapping=TextWrapping.Wrap;
        var content=Stack(Text(L(editing is null?"Form":"Edit"),28),Text(L("Name")),name,Text(L("Address")),address,Text(L("Port")),port,Text(L("User")),user,Text(L("Auth")),auth,key,remember,secret,secretHelp,fav,error,actions);
        return Page(new Border { MaxWidth=660, HorizontalAlignment=HorizontalAlignment.Center, Child=Card(content,24) });
    }
    Control Settings()
    {
        async void Update(Preferences value) {
            if(preferencesBusy)return;
            if(!preferencesWritable) {await NoticeAsync("PreferencesError");return;}
            preferencesBusy=true;
            try {if(await RunAsync(()=>Task.Run(()=>store.Save(value))))prefs=value;}finally{preferencesBusy=false;Render();}
        }
        var themes=new WrapPanel {Orientation=Orientation.Horizontal}; foreach(var theme in ThemePalette.Choices){var choice=Button(L(theme),()=>Update(prefs with {Theme=theme}),prefs.Theme==theme);choice.Width=180;choice.Margin=new Thickness(0,0,10,10);themes.Children.Add(choice);}
        var language=new ComboBox { ItemsSource=new[]{"Polski","English"}, SelectedIndex=prefs.Language=="en"?1:0, HorizontalAlignment=HorizontalAlignment.Stretch }; language.SelectionChanged+=(_,_)=>Update(prefs with {Language=language.SelectedIndex==1?"en":"pl"});
        var font=new ComboBox {ItemsSource=new[]{"Cascadia Code","Consolas","DejaVu Sans Mono"},SelectedItem=prefs.Font,HorizontalAlignment=HorizontalAlignment.Stretch}; font.SelectionChanged+=(_,_)=>Update(prefs with {Font=font.SelectedItem?.ToString()??"Cascadia Code"});
        var size=new ComboBox {ItemsSource=Enumerable.Range(10,19).ToArray(),SelectedItem=prefs.FontSize,HorizontalAlignment=HorizontalAlignment.Stretch,MaxDropDownHeight=240};size.SelectionChanged+=(_,_)=>{if(size.SelectedItem is int value)Update(prefs with {FontSize=value});};
        var colors=new WrapPanel {Orientation=Orientation.Horizontal};
        foreach(var color in new[]{"#9970FF","#159AFF","#39D789","#FFC044","#FF4A80"}) {
            var b=Button(L("Colors")+" "+color,()=>Update(prefs with {Color=color}));b.Name="CursorColorChoice";b.Tag=color;
            b.Width=180;b.Height=80;b.Margin=new Thickness(0,0,10,10);b.Background=Surface;
            b.BorderBrush=Brush(prefs.Color==color?Palette.Accent:Palette.Border);b.BorderThickness=new Thickness(prefs.Color==color?2:1);
            var sample=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center};
            var command=Text("term$ Aa",16);command.FontFamily=new FontFamily(prefs.Font);sample.Children.Add(command);
            var cursor=Text("▏",24,Brush(color));cursor.Name="CursorColorPreview";cursor.FontFamily=new FontFamily(prefs.Font);sample.Children.Add(cursor);
            var label=Text(color,12,Muted);label.HorizontalAlignment=HorizontalAlignment.Center;
            b.Content=new StackPanel{Spacing=2,Children={sample,label}};colors.Children.Add(b);
        }
        var version=typeof(App).Assembly.GetCustomAttributes(typeof(System.Reflection.AssemblyInformationalVersionAttribute),false).Cast<System.Reflection.AssemblyInformationalVersionAttribute>().First().InformationalVersion;
        return Page(new Border { MaxWidth=720, HorizontalAlignment=HorizontalAlignment.Center, Child=Stack(Text(L("Settings"),28),Card(Stack(Text(L("Appearance"),18),themes,Text(L("Language")),language,Text(L("Font")),font,Text(L("Size")),size,Text(L("Colors")),colors)),Card(Stack(Text(L("About"),18),Text("Termsy  " + version),Text(System.Runtime.InteropServices.RuntimeInformation.OSDescription,12,Muted),Text(".NET " + Environment.Version,12,Muted),Text("github.com/bartku-eu/Termsy",13,Muted))),KnownHostsCard()) });
    }
}
