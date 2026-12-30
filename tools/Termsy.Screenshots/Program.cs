using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Termsy.Core;
using Termsy.Desktop;

namespace Termsy.Screenshots;

// Generates the documentation screenshots without a display server.
// All data is fictional and the terminal session is a scripted preview; no network connection is made.
static class Program
{
    const string Prompt = "\u001b[1;38;2;86;182;194mdeploy@web-01\u001b[0m:\u001b[1;38;2;97;175;239m~\u001b[0m$ ";
    const string TerminalScript =
        Prompt + "ls -la\r\n" +
        "total 32\r\n" +
        "drwxr-xr-x 6 deploy deploy 4096 Nov 24 09:12 .\r\n" +
        "drwxr-xr-x 3 root   root   4096 Nov 20 18:04 ..\r\n" +
        "drwxr-xr-x 3 deploy deploy 4096 Nov 24 09:10 app\r\n" +
        "-rw-r--r-- 1 deploy deploy  312 Nov 22 14:33 README.md\r\n" +
        "drwxr-xr-x 8 deploy deploy 4096 Nov 24 09:12 releases\r\n" +
        Prompt + "./deploy.sh --env staging\r\n" +
        "\u001b[38;2;152;195;121m✓\u001b[0m Build completed in 12.4s\r\n" +
        "\u001b[38;2;152;195;121m✓\u001b[0m Health check passed \u001b[38;2;98;100;120m(3/3 instances)\u001b[0m\r\n" +
        "\u001b[38;2;229;192;123m→\u001b[0m RC Build 261230009 is live\r\n" +
        Prompt + "docker compose ps\r\n" +
        "\u001b[38;2;98;100;120mNAME       IMAGE            STATUS\u001b[0m\r\n" +
        "web-01     termsy/web:0.3   \u001b[38;2;152;195;121mUp 2 hours (healthy)\u001b[0m\r\n" +
        "worker-01  termsy/jobs:0.3  \u001b[38;2;152;195;121mUp 2 hours (healthy)\u001b[0m\r\n" +
        "db-01      postgres:17     \u001b[38;2;152;195;121mUp 3 days (healthy)\u001b[0m\r\n" +
        Prompt;

    [STAThread]
    static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("pl-PL");
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../"));
        var output = args.Length > 0 ? Path.GetFullPath(args[0]) : Path.Combine(root, "docs", "screenshots");
        Directory.CreateDirectory(output);

        AppBuilder.Configure<App>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
            .UseSkia()
            .SetupWithoutStarting();

        CaptureDashboard(output, "dashboard-dark.png", "Dark");
        CaptureDashboard(output, "dashboard-light.png", "Light");
        CaptureTabsOverflow(output);
        CaptureTabHover(output);
        CaptureHosts(output);
        CaptureForm(output);
        CaptureSettings(output);
        CaptureTerminal(output, "terminal-dark.png", "Dark");
        CaptureTerminal(output, "terminal-light.png", "Light");

        Console.WriteLine($"Screenshots saved to {output}");
        return 0;
    }

    static void CaptureDashboard(string output, string fileName, string theme)
    {
        var fixture = CreateWorkspace();
        var window = CreateWindow(fixture, theme);
        Show(window);
        Save(window, Path.Combine(output, fileName));
        Close(window);
        Console.WriteLine(fileName);
    }

    static void CaptureTabsOverflow(string output)
    {
        var fixture = CreateWorkspace();
        for (var i = 0; i < 7; i++) fixture.Workspace.Add();
        var window = CreateWindow(fixture, "Dark");
        Show(window);
        fixture.Workspace.Select(fixture.Workspace.Tabs[3]);
        Pump();
        Save(window, Path.Combine(output, "tabs-overflow-dark.png"));
        Close(window);
        Console.WriteLine("tabs-overflow-dark.png");
    }

    static void CaptureTabHover(string output)
    {
        var fixture = CreateWorkspace();
        fixture.Workspace.Add();
        var window = CreateWindow(fixture, "Dark");
        Show(window);
        var caption = window.GetVisualDescendants().OfType<Button>().First(b => b.Name == "TabCaption");
        var point = caption.TranslatePoint(new Point(caption.Bounds.Width / 2, caption.Bounds.Height / 2), window)!.Value;
        window.MouseMove(point);
        Pump();
        Save(window, Path.Combine(output, "tabs-hover-dark.png"));
        Close(window);
        Console.WriteLine("tabs-hover-dark.png");
    }

    static void CaptureHosts(string output)
    {
        var fixture = CreateWorkspace();
        var window = CreateWindow(fixture, "Dark");
        Show(window);
        fixture.Workspace.Navigate("Hosts");
        Pump();
        Save(window, Path.Combine(output, "hosts-dark.png"));
        Close(window);
        Console.WriteLine("hosts-dark.png");
    }

    static void CaptureForm(string output)
    {
        var fixture = CreateWorkspace();
        var window = CreateWindow(fixture, "Dark");
        window.Height = 1000;
        Show(window);
        fixture.Workspace.Navigate("Form");
        Pump();
        FillForm(window);
        Save(window, Path.Combine(output, "connection-form-dark.png"));
        Close(window);
        Console.WriteLine("connection-form-dark.png");
    }

    static void CaptureSettings(string output)
    {
        var fixture = CreateWorkspace();
        var window = CreateWindow(fixture, "Dark");
        window.Height = 1480;
        Show(window);
        fixture.Workspace.Navigate("Settings");
        Pump();
        Save(window, Path.Combine(output, "settings-dark.png"));
        Close(window);
        Console.WriteLine("settings-dark.png");
    }

    static void CaptureTerminal(string output, string fileName, string theme)
    {
        var fixture = CreateWorkspace(terminalHost: true);
        var window = new MainWindow(
            fixture.Workspace,
            new MemoryPreferences(new Preferences(theme, "pl", "DejaVu Sans Mono", 14, "#9970FF")),
            new PreviewConnector(),
            fixture.Vault);
        Show(window);

        var connect = window.GetVisualDescendants().OfType<Button>().FirstOrDefault(b => Equals(b.Content, "Połącz"))
            ?? throw new InvalidOperationException("Connect button not found.");
        connect.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        WaitUntil(() => window.GetVisualDescendants().OfType<TerminalPane>().Any(p => p.State == ConnectionState.Connected));
        WaitUntil(() => window.GetVisualDescendants().OfType<TerminalPane>()
            .Any(p => string.Join("\n", p.Terminal.Emulator.GetVisibleLines()).Contains("deploy@web-01")));
        Pump(10);

        Save(window, Path.Combine(output, fileName));
        Close(window);
        Console.WriteLine(fileName);
    }

    static MainWindow CreateWindow(Fixture fixture, string theme) =>
        new(fixture.Workspace, new MemoryPreferences(new Preferences(theme, "pl", "DejaVu Sans Mono", 14, "#9970FF")), knownHosts: new EmptyKnownHosts());

    sealed class EmptyKnownHosts : IKnownHostStore
    {
        public Task<IReadOnlyList<KnownHostEntry>> ListAsync(CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<KnownHostEntry>>([]);
        public Task RemoveAsync(string address, int port, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task ClearAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    static Fixture CreateWorkspace(bool terminalHost = false)
    {
        var vault = new MemoryVault("preview-only");
        var workspace = new Workspace(null, vault);
        var hosts = terminalHost
            ? new[] { new Host("Web production", "web-01.example.com", "deploy", Favorite: true) }
            : new[]
            {
                new Host("Home Lab", "192.168.1.10", "bartosz", Favorite: true) { LastConnectedAt = new DateTimeOffset(2026, 11, 24, 9, 12, 0, TimeSpan.FromHours(1)) },
                new Host("Prod Server", "prod.example.com", "root", Favorite: true) { LastConnectedAt = new DateTimeOffset(2026, 11, 23, 18, 40, 0, TimeSpan.FromHours(1)) },
                new Host("NAS", "192.168.1.20", "admin", Favorite: true),
                new Host("Dev Server", "dev.example.com", "bartosz") { LastConnectedAt = new DateTimeOffset(2026, 11, 22, 16, 5, 0, TimeSpan.FromHours(1)) },
                new Host("Staging", "staging.example.com", "deploy"),
                new Host("Debian", "192.168.1.50", "bartosz"),
            };
        foreach (var host in hosts)
            workspace.SaveHostAsync(host, terminalHost, terminalHost ? "preview-only" : null).GetAwaiter().GetResult();
        return new Fixture(workspace, vault);
    }

    static void FillForm(Window window)
    {
        foreach (var box in window.GetVisualDescendants().OfType<TextBox>())
        {
            switch (box.Watermark?.ToString())
            {
                case "Nazwa": box.Text = "Web production"; break;
                case "Host / adres IP": box.Text = "web-01.example.com"; break;
                case "Użytkownik": box.Text = "deploy"; break;
            }
        }
        var favorite = window.GetVisualDescendants().OfType<CheckBox>()
            .FirstOrDefault(c => Equals(c.Content, "Dodaj do ulubionych"));
        if (favorite is not null) favorite.IsChecked = true;
    }

    static void Show(Window window)
    {
        window.Show();
        Pump();
        Dispatcher.UIThread.RunJobs();
    }

    static void Pump(int rounds = 12)
    {
        for (var i = 0; i < rounds; i++)
        {
            Dispatcher.UIThread.RunJobs();
            Thread.Sleep(10);
        }
    }

    static void WaitUntil(Func<bool> condition)
    {
        for (var i = 0; i < 300 && !condition(); i++)
        {
            Dispatcher.UIThread.RunJobs();
            Thread.Sleep(10);
        }
        if (!condition()) throw new TimeoutException("Preview UI did not reach the expected state.");
    }

    static void Save(Window window, string path)
    {
        Pump(4);
        var frame = window.CaptureRenderedFrame() ?? throw new InvalidOperationException($"No frame captured for {path}.");
        frame.Save(path);
    }

    static void Close(Window window)
    {
        window.Close();
        for (var i = 0; i < 100 && window.IsVisible; i++)
        {
            Dispatcher.UIThread.RunJobs();
            Thread.Sleep(10);
        }
    }

    sealed record Fixture(Workspace Workspace, MemoryVault Vault);

    sealed class MemoryPreferences(Preferences value) : IPreferencesStore
    {
        public Preferences Load() => value;
        public void Save(Preferences preferences) { }
    }

    sealed class MemoryVault(string secret) : ISecretStore
    {
        public Task StoreAsync(Guid id, string value, CancellationToken ct = default) => Task.CompletedTask;
        public Task<string?> ReadAsync(Guid id, CancellationToken ct = default) => Task.FromResult<string?>(secret);
        public Task DeleteAsync(Guid id, CancellationToken ct = default) => Task.CompletedTask;
    }

    sealed class PreviewConnector : ISshConnector
    {
        public Task<ISshSession> ConnectAsync(Host host, string? secret, TerminalSize size,
            Func<HostKeyChallenge, CancellationToken, Task<bool>> approveUnknown, TimeSpan timeout,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<ISshSession>(new PreviewSession());
    }

    sealed class PreviewSession : ISshSession
    {
        readonly CancellationTokenSource closed = new();
        public bool IsConnected => !closed.IsCancellationRequested;

        public async IAsyncEnumerable<ReadOnlyMemory<byte>> ReadAllAsync(
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            yield return Encoding.UTF8.GetBytes(TerminalScript);
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, closed.Token);
            await Task.Delay(Timeout.Infinite, linked.Token);
        }

        public Task WriteAsync(ReadOnlyMemory<byte> bytes, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task ResizeAsync(TerminalSize size, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public ValueTask DisposeAsync() { closed.Cancel(); return ValueTask.CompletedTask; }
    }
}
