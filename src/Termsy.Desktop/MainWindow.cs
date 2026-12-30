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
    ScrollViewer? tabScrollViewer; StackPanel? tabScrollButtons; Button? tabScrollLeftButton, tabScrollRightButton; bool revealActiveTab;
    readonly Border windowFrame = new() { BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(0), ClipToBounds = true };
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
        ExtendClientAreaToDecorationsHint = true; ExtendClientAreaChromeHints = ExtendClientAreaChromeHints.NoChrome; ExtendClientAreaTitleBarHeightHint = 36;
        TransparencyLevelHint = new[] { WindowTransparencyLevel.None };
        windowFrame.Child = root; Content = windowFrame; vm.PropertyChanged += (_,_) => { Render(); ScheduleSessionSave(); }; ActualThemeVariantChanged += (_,_) => Render();
        PropertyChanged += (_, e) => { if (e.Property == WindowStateProperty || e.Property.Name == "RenderScaling") Avalonia.Threading.Dispatcher.UIThread.Post(UpdateWindowInsets); };
        PositionChanged += (_, _) => Avalonia.Threading.Dispatcher.UIThread.Post(UpdateWindowInsets);
        Opened += (_, _) => UpdateWindowInsets();
        SizeChanged+=(_,_)=>{UpdateTabWidths();revealActiveTab=true;};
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
    Button Button(string text, Action action, bool primary = false) { var ink = primary ? Brush(Palette.Accent) : Foreground; var b = new Button { Content = text, MinHeight = primary ? 40 : 36, Padding = new Thickness(primary ? 8 : 14, primary ? 6 : 5), CornerRadius = new CornerRadius(UiTokens.ControlRadius), VerticalContentAlignment=VerticalAlignment.Center, Background = primary ? Brushes.Transparent : Panel, Foreground = ink, BorderBrush = primary ? Brushes.Transparent : Brush(Palette.Hairline), BorderThickness = new Thickness(primary ? 0 : 1) }; b.Click += (_,_)=>action(); ToolTip.SetTip(b,text); return b; }
    Button IconTextButton(string iconKey, string text, Action action, bool primary = false) { var b = Button(text, action, primary); var ink = primary ? Brush(Palette.Accent) : Foreground; var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 }; row.Children.Add(AppIcons.Make(iconKey, 16, ink)); row.Children.Add(new TextBlock { Text = text, VerticalAlignment = VerticalAlignment.Center, Foreground = ink }); b.Content = row; return b; }
    Button AsyncIconButton(string iconKey, Func<Task> action, string? color = null) { var b = IconButton(iconKey, iconKey, ()=>{}, color); b.Click += async (_,_) => { b.IsEnabled = false; try { await action(); } finally { b.IsEnabled = true; } }; return b; }
    void UpdateWindowInsets()
    {
        // Windows keeps resize borders outside the work area when maximized.
        windowFrame.Margin = WindowState == WindowState.Maximized ? OffScreenMargin : new Thickness(0);
        windowFrame.CornerRadius = new CornerRadius(0);
    }
    Button IconButton(string iconKey, string label, Action action, string? color = null, string? name = null, bool compact = false)
    {
        var ink = color is null ? Foreground : Brush(color);
        var button = new Button { Content = AppIcons.Make(iconKey, compact ? 12 : 16, ink, compact ? 1.4 : 1.6), Width = compact ? 28 : 36, Height = compact ? 30 : 36, VerticalAlignment = VerticalAlignment.Center, HorizontalContentAlignment = HorizontalAlignment.Center, VerticalContentAlignment = VerticalAlignment.Center, Padding = new Thickness(0), Background = Brushes.Transparent, BorderThickness = new Thickness(0), Foreground = ink };
        button.Name = name ?? iconKey switch { AppIcons.Plus => "NewTab", AppIcons.Settings => "SettingsButton", AppIcons.Close => "WindowClose", AppIcons.Minimize => "WindowMinimize", AppIcons.Maximize => "WindowMaximize", _ => null };
        button.Template = new FuncControlTemplate<Button>((owner, _) => {
            var highlight = new Border { Name = "IconHighlight", CornerRadius = new CornerRadius(UiTokens.IconRadius), Margin = compact ? new Thickness(0) : new Thickness(2), Background = Brushes.Transparent,
                Child = new ContentPresenter { Background = Brushes.Transparent, Content = owner.Content, Padding = owner.Padding, Foreground = owner.Foreground, HorizontalContentAlignment = owner.HorizontalContentAlignment, VerticalContentAlignment = owner.VerticalContentAlignment } };
            void UpdateHighlight()
            {
                var close = owner.Name == "WindowClose";
                highlight.Background = owner.IsPressed
                    ? Brush(close ? "#66F36678" : Palette.SoftHover)
                    : owner.IsPointerOver ? Brush(close ? "#3DF36678" : Palette.SoftHover) : Brushes.Transparent;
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
    Border Card(Control child, double padding = 16) => new() { Child = child, Padding = new Thickness(padding), Background = Panel, CornerRadius = new CornerRadius(UiTokens.PanelRadius), BorderThickness = new Thickness(1), BorderBrush = Brush(Palette.Hairline) };
    Control TabIcon(Tab tab) => AppIcons.Make(tab.View switch { "Settings"=>AppIcons.Settings, "Hosts"=>AppIcons.Hosts, "Form"=>AppIcons.Form, "Terminal"=>AppIcons.Host, _=>AppIcons.Home }, 14, tab==vm.Active?Brush(Palette.Text):Brush(Palette.IconInk), 1.5);
    void Render()
    {
        SynchronizeSessions();
        var requested=ThemePalette.Resolve(prefs.Theme,ActualThemeVariant==ThemeVariant.Light);
        RequestedThemeVariant = prefs.Theme=="System"?ThemeVariant.Default:requested.IsLight?ThemeVariant.Light:ThemeVariant.Dark;
        light = prefs.Theme=="System"?ActualThemeVariant==ThemeVariant.Light:requested.IsLight;
        Background = Surface; TransparencyBackgroundFallback = Surface; body.Background = Surface;
        windowFrame.Background = Surface; windowFrame.BorderBrush = Brush(Palette.Hairline);
        Foreground = Brush(Palette.Text);ApplyInputStyles(this);
        root.Children.Clear(); tabs = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 0, Margin = new Thickness(0) };
        var bar = new DockPanel { Name = "TitleBar", Height = UiTokens.TitleBarHeight, Background = Brush(Palette.TitleSurface), LastChildFill = true };
        var chrome = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 0, Margin = new Thickness(4,0), VerticalAlignment = VerticalAlignment.Center };
        chrome.Children.Add(IconButton(AppIcons.Settings,L("Settings"),OpenSettings));
        chrome.Children.Add(IconButton(AppIcons.Minimize,L("Minimize"),()=>WindowState = WindowState.Minimized,"#53A7FF","WindowMinimize"));
        chrome.Children.Add(IconButton(AppIcons.Maximize,L("Maximize"),()=>WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized,"#45CD87","WindowMaximize"));
        chrome.Children.Add(IconButton(AppIcons.Close,L("Close"),Close,"#F36678","WindowClose"));
        DockPanel.SetDock(chrome,Dock.Right); bar.Children.Add(chrome);
        var brand = new Image { Source = new Bitmap(AssetLoader.Open(new Uri("avares://Termsy.Desktop/Assets/termsy.ico"))), Width = 22, Height = 22, Margin = new Thickness(10,0,10,0), VerticalAlignment = VerticalAlignment.Center }; DockPanel.SetDock(brand,Dock.Left); bar.Children.Add(brand);
        foreach(var tab in vm.Tabs) {
            var active = tab == vm.Active;
            var row = new DockPanel { Background = Brushes.Transparent, Height = UiTokens.TabHeight, LastChildFill = true };
            var close = IconButton(AppIcons.Close, L("CloseTab"), ()=>_=CloseTabAsync(tab), null, "TabClose", true); close.Margin = new Thickness(0,0,4,0);
            DockPanel.SetDock(close, Dock.Right); row.Children.Add(close);
            var icon = TabIcon(tab); icon.Margin = new Thickness(10,0,7,0); DockPanel.SetDock(icon, Dock.Left); row.Children.Add(icon);
            var caption = new Button { Name = "TabCaption", Tag = tab, Content = new TextBlock { Text = TabTitle(tab), TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center, Foreground = active ? Brush(Palette.Text) : Brush(Palette.Muted), FontSize = 12, FontWeight = active ? FontWeight.SemiBold : FontWeight.Normal }, Padding = new Thickness(0,0,4,0), Height = UiTokens.TabHeight, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left, VerticalContentAlignment = VerticalAlignment.Center, Background = Brushes.Transparent, BorderThickness = new Thickness(0), Foreground = active ? Brush(Palette.Text) : Brush(Palette.Muted) };
            caption.Template = new FuncControlTemplate<Button>((owner, _) => new ContentPresenter { Name = "TabCaptionPresenter", Background = Brushes.Transparent, Content = owner.Content, Padding = owner.Padding, Foreground = owner.Foreground, HorizontalContentAlignment = owner.HorizontalContentAlignment, VerticalContentAlignment = owner.VerticalContentAlignment });
            row.Children.Add(caption);
            var surface = new TabSurface { Name = "TabSurface", IsActive = active, ZIndex = active ? 1 : 0, Child = row, Width = UiTokens.TabWidth, Height = UiTokens.TabHeight, Background = active ? Surface : Brushes.Transparent, HoverBrush = Brush(Palette.SoftHover), SeparatorBrush = Brush(Palette.Hairline), AccentBrush = Brush(Palette.Accent), Margin = new Thickness(0) };
            EnableTabReordering(surface,tab); tabs.Children.Add(surface);
        }
        var addTab=IconButton(AppIcons.Plus,L("NewTab"),vm.Add,null,"NewTab");addTab.Width=36;addTab.Height=36;tabs.Children.Add(addTab);
        var tabScroll = new ScrollViewer { Name = "TabScroll", Content = tabs, Height = UiTokens.TabHeight, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Hidden, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled, VerticalAlignment = VerticalAlignment.Center };
        var scrollLeft = IconButton(AppIcons.ChevronLeft, L("ScrollTabsLeft"), ()=>ScrollTabsBy(-UiTokens.TabWidth), null, "TabScrollLeft");
        var scrollRight = IconButton(AppIcons.ChevronRight, L("ScrollTabsRight"), ()=>ScrollTabsBy(UiTokens.TabWidth), null, "TabScrollRight");
        scrollLeft.Width = 36; scrollLeft.Height = UiTokens.TabHeight; scrollRight.Width = 36; scrollRight.Height = UiTokens.TabHeight;
        var scrollArrows = new StackPanel { Name = "TabScrollButtons", Orientation = Orientation.Horizontal, Spacing = 0, VerticalAlignment = VerticalAlignment.Center, Opacity = 0, IsHitTestVisible = false };
        scrollArrows.Children.Add(scrollLeft); scrollArrows.Children.Add(scrollRight);
        tabScrollViewer = tabScroll; tabScrollButtons = scrollArrows; tabScrollLeftButton = scrollLeft; tabScrollRightButton = scrollRight; revealActiveTab = true;
        tabScroll.ScrollChanged += (_, _) => { if (ReferenceEquals(tabScrollViewer, tabScroll)) UpdateTabScrollState(); };
        tabScroll.AddHandler(PointerWheelChangedEvent, (_, e) => {
            if (!ReferenceEquals(tabScrollViewer, tabScroll) || tabScroll.Extent.Width <= tabScroll.Viewport.Width + 0.5) return;
            var delta = Math.Abs(e.Delta.X) > Math.Abs(e.Delta.Y) ? e.Delta.X : -e.Delta.Y;
            if (Math.Abs(delta) < 0.001) return;
            ScrollTabsBy(delta * 60); e.Handled = true;
        }, RoutingStrategies.Tunnel);
        bar.LayoutUpdated += (_, _) => {
            if (!ReferenceEquals(tabScrollViewer, tabScroll)) return;
            UpdateTabScrollState();
            if (revealActiveTab) { revealActiveTab = false; EnsureActiveTabVisible(); UpdateTabScrollState(); }
        };
        DockPanel.SetDock(scrollArrows, Dock.Right); bar.Children.Add(scrollArrows);
        bar.Children.Add(tabScroll);
        var barFrame = new Border { Name = "TitleBarFrame", Height = UiTokens.TitleBarHeight + 1, Background = Brush(Palette.TitleSurface), BorderBrush = Brush(Palette.Hairline), BorderThickness = new Thickness(0,0,0,1), Child = bar };
        EnableTitleBarDragging(bar);
        DockPanel.SetDock(barFrame,Dock.Top); root.Children.Add(barFrame);
        var status = Text(L(!vm.IsLoaded?"Loading":vm.LoadFailed?"LoadError":vm.SecretCleanupPending?"CleanupPending":!preferencesWritable?"PreferencesError":"Stage3"),11,Muted); status.TextWrapping=TextWrapping.Wrap;status.Margin = new Thickness(22,8); var footer = new Border { Child = status, Background = Surface }; DockPanel.SetDock(footer,Dock.Bottom); root.Children.Add(footer);
        foreach(var pane in panes.Values)pane.Apply(prefs,light);
        body.Content = vm.Active.View switch { "Settings"=>Settings(), "Form"=>Form(), "Hosts"=>Hosts(), "Terminal"=>panes.TryGetValue(vm.Active,out var terminal)?terminal:DisconnectedTerminal(vm.Active), _=>Home() };
        root.Children.Add(body);
    }
    Control Page(Control child) => new TransientScrollViewer { Content = new Border { Padding = new Thickness(30,24), Child = child }, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };
    TextBox SearchField(string watermark, Action<string> changed)
    {
        var search = new TextBox { Watermark = watermark, MinHeight = 40, Height = 40, VerticalContentAlignment = VerticalAlignment.Center, Padding = new Thickness(14,0), CornerRadius = new CornerRadius(UiTokens.ControlRadius) };
        search.TextChanged += (_,_) => changed(search.Text ?? ""); return search;
    }
    Control Home()
    {
        var logo = new Image { Source = new Bitmap(AssetLoader.Open(new Uri("avares://Termsy.Desktop/Assets/termsy.png"))), Width = 28, Height = 28 };
        var title = Text("Termsy",18); title.FontSize = 18; title.FontWeight = FontWeight.SemiBold;
        var brand = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, VerticalAlignment = VerticalAlignment.Center }; brand.Children.Add(logo); brand.Children.Add(title);
        if(vm.LoadFailed)return Page(Stack(brand,Text(L("LoadError")),AsyncButton(L("Reload"),async()=>{await RunAsync(vm.LoadAsync,"LoadError");})));
        if(!vm.IsLoaded)return Page(Stack(brand,Text(L("Loading"))));
        if(vm.Hosts.Count==0)return Page(Stack(brand,Card(Stack(Text(L("EmptyTitle"),24),Text(L("Empty"),16,Muted),IconTextButton(AppIcons.Plus,L("New"),()=>{editing=null;vm.Navigate("Form");},true)))));
        var favorites = new AdaptiveHostPanel(); var recent = new StackPanel { Spacing = 0 }; var recentTitle = Text(L("Recent"),17);
        var recentList = new Border { Background = Panel, BorderBrush = Brush(Palette.Hairline), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(UiTokens.PanelRadius), ClipToBounds = true, Child = recent };
        var favoritesSection = new StackPanel { Spacing = 10 }; favoritesSection.Children.Add(Section("Favorites")); favoritesSection.Children.Add(favorites);
        var recentSection = new StackPanel { Spacing = 10 }; recentSection.Children.Add(recentTitle); recentSection.Children.Add(recentList);
        void Filter(string query) {
            favorites.Children.Clear(); recent.Children.Clear(); var matches = vm.Search(query).ToArray();
            foreach(var host in matches.Where(h=>h.Favorite)) favorites.Children.Add(HostCard(host));
            var searching = !string.IsNullOrWhiteSpace(query); recentTitle.Text = L(searching?"SearchResults":"Recent");
            IEnumerable<Host> rows = searching ? matches : matches.Where(h=>h.LastConnectedAt is not null).OrderByDescending(h=>h.LastConnectedAt);
            var visible = rows.ToArray(); for(var i=0;i<visible.Length;i++) recent.Children.Add(HostRow(visible[i],false,i==visible.Length-1));
            if(recent.Children.Count==0) recent.Children.Add(new Border { Padding = new Thickness(16), Child = Text(L(searching?"NoResults":"NoHistory"),14,Muted) });
            if(favorites.Children.Count==0) favorites.Children.Add(Text(L("NoFavorites"),14,Muted));
        }
        Filter("");
        var header = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), ColumnSpacing = 12 };
        header.Children.Add(brand);
        var search = SearchField(L("Search"), Filter); Grid.SetColumn(search,1); header.Children.Add(search);
        var newButton = IconTextButton(AppIcons.Plus,L("New"),()=>{editing=null;vm.Navigate("Form");},true); newButton.VerticalAlignment = VerticalAlignment.Center; Grid.SetColumn(newButton,2); header.Children.Add(newButton);
        return Page(Stack(header, favoritesSection, recentSection));
    }
    Control Section(string key) { var p = new DockPanel(); var all = Button(L("SeeAll"),()=>vm.Navigate("Hosts")); DockPanel.SetDock(all,Dock.Right); p.Children.Add(all); p.Children.Add(Text(L(key),17)); return p; }
    Control HostCard(Host h)
    {
        var p = new StackPanel { Spacing = 6 };
        var top = new DockPanel(); var star = AsyncIconButton(AppIcons.Star,async()=>{await RunAsync(()=>vm.ToggleFavoriteAsync(h));},"#FFBF3F"); star.Width = 28; star.Height = 28; DockPanel.SetDock(star,Dock.Right); top.Children.Add(star);
        var hostTitle = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 }; hostTitle.Children.Add(AppIcons.Make(AppIcons.Host,18,Foreground)); hostTitle.Children.Add(Text(h.Name,14)); top.Children.Add(hostTitle); p.Children.Add(top);
        var bottom = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        bottom.Children.Add(Text(h.Address,12,Muted));
        var connect = Button(L("Connect"),()=>RequestConnect(h),true); connect.Height = 36; connect.MinHeight = 36; Grid.SetColumn(connect,1); bottom.Children.Add(connect);
        p.Children.Add(bottom);
        return new Border { MinHeight = 100, Padding = new Thickness(12), CornerRadius = new CornerRadius(UiTokens.ControlRadius), Background = Panel, BorderBrush = Brush(Palette.Hairline), BorderThickness = new Thickness(1), Child = p };
    }
    static bool IsInsideButton(Visual? source) { for(var node=source; node is not null; node=node.GetVisualParent()) if(node is Button) return true; return false; }
    Control HostRow(Host h,bool actions,bool last=true)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto,Auto"), ColumnSpacing = 14, Height = 56 };
        var icon = AppIcons.Make(AppIcons.Host,18,Brush(Palette.IconInk)); Grid.SetColumn(icon,0); grid.Children.Add(icon);
        var info = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center, MinWidth = 0 };
        var name = Text(h.Name,14); name.FontWeight = FontWeight.SemiBold; info.Children.Add(name);
        var detail = h.Address + (actions ? "" : h.LastConnectedAt is {} used ? "  ·  " + used.LocalDateTime.ToString("g") : "");
        info.Children.Add(Text(detail,12,Muted)); Grid.SetColumn(info,1); grid.Children.Add(info);
        var meta = Text($"{h.User}:{h.Port}",12,Muted); meta.MaxWidth = 130; Grid.SetColumn(meta,2); grid.Children.Add(meta);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, VerticalAlignment = VerticalAlignment.Center };
        buttons.Children.Add(AsyncIconButton(h.Favorite ? AppIcons.Star : AppIcons.StarOutline,async()=>{await RunAsync(()=>vm.ToggleFavoriteAsync(h));},"#FFBF3F"));
        if(actions) { var menu = new ContextMenu(); foreach(var key in new[]{"Connect","Edit","Duplicate","Delete"}) { var item = new MenuItem { Header = L(key) }; item.Click += async (_,_) => { if(key == "Connect") RequestConnect(h); if(key == "Edit") { editing=h; vm.Navigate("Form"); } if(key=="Duplicate") await RunAsync(()=>vm.DuplicateAsync(h)); if(key=="Delete") { var dialog = new Window { RequestedThemeVariant=RequestedThemeVariant,Title=L("Delete"), Width=390, Height=210, WindowStartupLocation=WindowStartupLocation.CenterOwner, CanResize=false }; var yes=Button(L("Delete"),()=>dialog.Close(true),true); var no=Button(L("Cancel"),()=>dialog.Close(false)); var question=Text(L("Confirm")+"\n"+h.Name);question.TextWrapping=TextWrapping.Wrap;dialog.Content = new Border { Padding=new Thickness(22), Child=Stack(question,yes,no) }; DecorateDialog(dialog);if(await dialog.ShowDialog<bool>(this)) await RunAsync(()=>vm.DeleteAsync(h)); } }; menu.Items.Add(item); } var more=IconButton(AppIcons.More,L("More"),()=>{},null); more.Click += (_,_)=>menu.Open(more); buttons.Children.Add(more); }
        Grid.SetColumn(buttons,3); grid.Children.Add(buttons);
        var row = new Border { Height = 56, BorderBrush = Brush(Palette.Hairline), BorderThickness = new Thickness(0,0,0,last?0:1), Padding = new Thickness(16,0), Child = grid };
        row.PointerPressed += (_, e) => { if (!IsPrimaryPress(e,row) || IsInsideButton(e.Source as Visual)) return; e.Handled = true; RequestConnect(h); };
        return row;
    }
    Control Hosts()
    {
        var rows = new StackPanel { Spacing = 0 }; bool ascending = true; string query = "";
        var list = new Border { Background = Panel, BorderBrush = Brush(Palette.Hairline), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(UiTokens.PanelRadius), ClipToBounds = true, Child = rows };
        void Filter() { rows.Children.Clear(); var hosts=vm.Search(query); hosts=ascending ? hosts.OrderBy(h=>h.Name) : hosts.OrderByDescending(h=>h.Name); var visible=hosts.ToArray(); for(var i=0;i<visible.Length;i++) rows.Children.Add(HostRow(visible[i],true,i==visible.Length-1)); if(visible.Length==0) rows.Children.Add(new Border { Padding = new Thickness(16), Child = Text(L("Empty"),14,Muted) }); }
        var header = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        var titleLine = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, VerticalAlignment = VerticalAlignment.Center };
        var back = IconButton(AppIcons.Back, L("Home"), () => vm.Navigate("Home")); back.Width = 32; back.Height = 32; titleLine.Children.Add(back);
        var pageTitle = Text(L("Hosts"),28); pageTitle.FontWeight = FontWeight.SemiBold; titleLine.Children.Add(pageTitle);
        var titleBlock = new StackPanel { Spacing = 2 }; titleBlock.Children.Add(titleLine);
        titleBlock.Children.Add(Text(string.Format(L("HostsSubtitle"), vm.Hosts.Count),12,Muted)); header.Children.Add(titleBlock);
        var newButton = IconTextButton(AppIcons.Plus,L("New"),()=>{editing=null;vm.Navigate("Form");},true); Grid.SetColumn(newButton,1); header.Children.Add(newButton);
        var toolbar = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 12 };
        toolbar.Children.Add(SearchField(L("SearchHost"), q=>{query=q;Filter();}));
        var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        actions.Children.Add(Button(L("Sort"),()=>{ascending=!ascending;Filter();}));
        actions.Children.Add(Button(L("ImportHosts"),()=>_=ImportHostsAsync()));
        actions.Children.Add(Button(L("ExportHosts"),()=>_=ExportHostsAsync()));
        actions.Children.Add(IconTextButton(AppIcons.Reconnect,L("Reload"),async()=>{await RunAsync(vm.LoadAsync,"LoadError");}));
        Grid.SetColumn(actions,1); toolbar.Children.Add(actions);
        Filter();
        return Page(Stack(header, toolbar, list));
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
        var keepTabs=new CheckBox { Name="KeepTabsSetting", Content=L("KeepTabs"), IsChecked=prefs.KeepTabs };
        keepTabs.IsCheckedChanged+=(_,_)=>Update(prefs with {KeepTabs=keepTabs.IsChecked==true});
        var keepHelp=Text(L("KeepTabsHelp"),12,Muted);keepHelp.TextWrapping=TextWrapping.Wrap;
        var identity=BuildIdentity.FromAssembly(typeof(App).Assembly);
        var aboutSection=new StackPanel { Spacing=10 };
        aboutSection.Children.Add(Text(L("About"),18));
        aboutSection.Children.Add(new AboutPanel(identity,Palette,L,url=>_=OpenLinkAsync(url)) { Name="AboutPanel" });
        var technical=new WrapPanel { Orientation=Orientation.Horizontal };
        var systemInfo=Text($"System: {System.Runtime.InteropServices.RuntimeInformation.OSDescription}",12,Muted);systemInfo.Margin=new Thickness(0,0,22,0);technical.Children.Add(systemInfo);
        technical.Children.Add(Text($".NET: {Environment.Version}",12,Muted));
        return Page(new Border { MaxWidth=720, HorizontalAlignment=HorizontalAlignment.Center, Child=Stack(Text(L("Settings"),28),Card(Stack(Text(L("Appearance"),18),themes,Text(L("Language")),language,Text(L("Font")),font,Text(L("Size")),size,Text(L("Colors")),colors)),Card(Stack(Text(L("TabsSection"),18),keepTabs,keepHelp)),aboutSection,technical,KnownHostsCard()) });
    }
}
