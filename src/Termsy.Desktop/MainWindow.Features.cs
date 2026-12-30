using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using System.IO;
using System.Text;
using Termsy.Core;

namespace Termsy.Desktop;

public partial class MainWindow
{
    void RestoreSession()
    {
        if (sessionStore is null || sessionReady) return;
        sessionReady = true;
        if (!prefs.KeepTabs) return;
        SessionState? state = null;
        try { state = sessionStore.Load(); } catch (InvalidDataException) { }
        if (state is null) return;
        var mapped = new List<(Tab Tab, int Index)>();
        for (var i = 0; i < state.Tabs.Count; i++)
        {
            var saved = state.Tabs[i];
            if (saved.View == "Terminal")
            {
                var host = saved.HostId is { } id ? vm.Hosts.FirstOrDefault(h => h.Id == id) : null;
                if (host is null) continue;
                mapped.Add((new Tab { View = "Terminal", Host = host }, i));
            }
            else mapped.Add((new Tab { View = saved.View }, i));
        }
        if (mapped.Count == 0) return;
        var active = mapped.FirstOrDefault(x => x.Index == state.ActiveIndex).Tab ?? mapped[0].Tab;
        vm.Restore(mapped.Select(x => x.Tab).ToList(), active);
    }

    void ScheduleSessionSave()
    {
        if (sessionStore is null || !sessionReady || !prefs.KeepTabs) return;
        sessionSaveTimer.Stop();
        sessionSaveTimer.Start();
    }

    void SaveSessionNow()
    {
        if (sessionStore is null || !sessionReady) return;
        try
        {
            if (!prefs.KeepTabs)
            {
                sessionStore.Save(new SessionState(1, new[] { new SessionTab("Home", null) }, 0));
                return;
            }
            var tabs = vm.Tabs.Select(t => t.View == "Terminal" && t.Host is { } host
                ? new SessionTab("Terminal", host.Id)
                : new SessionTab(t.View is "Home" or "Hosts" or "Settings" ? t.View : "Home", null)).ToArray();
            if (tabs.Length == 0) return;
            var active = Math.Clamp(vm.Tabs.IndexOf(vm.Active), 0, tabs.Length - 1);
            sessionStore.Save(new SessionState(1, tabs, active));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException) { }
    }

    Control DisconnectedTerminal(Tab tab)
    {
        var host = tab.Host;
        if (host is null) return Text(L("Disconnected"));
        return Page(Stack(
            Text(host.Name, 24),
            Text($"{host.User}@{host.Address}:{host.Port}", 14, Muted),
            Text(L("SessionRestored"), 14, Muted),
            Button(L("Connect"), () => RequestConnect(host), true)));
    }

    Control HostTransferButtons()
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        panel.Children.Add(Button(L("ImportHosts"), () => _ = ImportHostsAsync()));
        panel.Children.Add(Button(L("ExportHosts"), () => _ = ExportHostsAsync()));
        return panel;
    }

    async Task ExportHostsAsync()
    {
        try
        {
            if (vm.Hosts.Count == 0) { await NoticeTextAsync(L("NoHostsToExport")); return; }
            var provider = StorageProvider;
            if (provider is null) { await NoticeTextAsync(L("SaveError")); return; }
            var file = await provider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = L("ExportHosts"),
                SuggestedFileName = "termsy-hosts.json",
                FileTypeChoices = new[] { new FilePickerFileType("JSON") { Patterns = new[] { "*.json" } } }
            });
            if (file is null) return;
            await using var stream = await file.OpenWriteAsync();
            var bytes = Encoding.UTF8.GetBytes(HostTransfer.Serialize(vm.Hosts));
            await stream.WriteAsync(bytes);
            await stream.FlushAsync();
            await NoticeTextAsync(L("HostsExported"));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException or NotSupportedException) { await NoticeTextAsync(L("SaveError")); }
        catch (InvalidDataException) { await NoticeTextAsync(L("InvalidHostsFile")); }
    }

    async Task ImportHostsAsync()
    {
        try
        {
            var provider = StorageProvider;
            if (provider is null) { await NoticeTextAsync(L("SaveError")); return; }
            var files = await provider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = L("ImportHosts"),
                AllowMultiple = false,
                FileTypeFilter = new[] { new FilePickerFileType("JSON") { Patterns = new[] { "*.json" } } }
            });
            if (files.Count == 0) return;
            await using var stream = await files[0].OpenReadAsync();
            using var reader = new StreamReader(stream, Encoding.UTF8);
            var parsed = HostTransfer.Parse(await reader.ReadToEndAsync());
            var added = await vm.ImportHostsAsync(parsed);
            await NoticeTextAsync(string.Format(L("HostsImported"), added, parsed.Count - added));
        }
        catch (InvalidDataException) { await NoticeTextAsync(L("InvalidHostsFile")); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException or NotSupportedException) { await NoticeTextAsync(L("SaveError")); }
    }

    async Task NoticeTextAsync(string message)
    {
        var dialog = new Window { RequestedThemeVariant = RequestedThemeVariant, Title = L("Notice"), Width = 460, SizeToContent = SizeToContent.Height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner };
        var text = Text(message); text.TextWrapping = TextWrapping.Wrap;
        dialog.Content = new Border { Padding = new Thickness(22), Child = Stack(text, Button(L("Close"), dialog.Close)) };
        DecorateDialog(dialog);
        await dialog.ShowDialog(this);
    }

    async Task OpenLinkAsync(string url)
    {
        var launcher = TopLevel.GetTopLevel(this)?.Launcher;
        if (launcher is null) { await NoticeTextAsync(L("LinkError")); return; }
        try { if (!await launcher.LaunchUriAsync(new Uri(url))) await NoticeTextAsync(L("LinkError")); }
        catch (Exception e) when (e is InvalidOperationException or NotSupportedException or ArgumentException) { await NoticeTextAsync(L("LinkError")); }
    }

    Control KnownHostsCard()
    {
        var list = new StackPanel { Spacing = 8 };
        _ = RefreshKnownHostsAsync(list);
        return Card(Stack(Text(L("TrustedHosts"), 18), Text(L("TrustedHostsHelp"), 12, Muted), list));
    }

    async Task RefreshKnownHostsAsync(StackPanel list)
    {
        list.Children.Clear();
        if (knownHosts is null) { list.Children.Add(Text(L("KnownHostsUnavailable"), 13, Muted)); return; }
        try
        {
            var entries = await knownHosts.ListAsync();
            if (entries.Count == 0) { list.Children.Add(Text(L("NoTrustedHosts"), 13, Muted)); return; }
            foreach (var entry in entries)
            {
                var row = new DockPanel { LastChildFill = true };
                var remove = Button(L("Remove"), () => _ = RemoveKnownHostEntryAsync(entry, list));
                DockPanel.SetDock(remove, Dock.Right);
                row.Children.Add(remove);
                var info = new TextBlock { Text = $"{entry.Address}:{entry.Port}  ·  {entry.Algorithm}\n{entry.Fingerprint}", FontFamily = new FontFamily("Cascadia Code, DejaVu Sans Mono"), FontSize = 12, Foreground = Foreground, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
                row.Children.Add(info);
                list.Children.Add(row);
            }
        }
        catch (InvalidDataException) { list.Children.Add(Text(L("KnownHostsInvalid"), 13, Muted)); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { list.Children.Add(Text(L("KnownHostsInvalid"), 13, Muted)); }
    }

    async Task RemoveKnownHostEntryAsync(KnownHostEntry entry, StackPanel list)
    {
        if (knownHosts is null) return;
        var dialog = new Window { RequestedThemeVariant = RequestedThemeVariant, Title = L("ForgetHostKey"), Width = 420, SizeToContent = SizeToContent.Height, WindowStartupLocation = WindowStartupLocation.CenterOwner, CanResize = false };
        var message = Text($"{entry.Address}:{entry.Port}\n{entry.Fingerprint}"); message.TextWrapping = TextWrapping.Wrap;
        var yes = Button(L("Forget"), () => dialog.Close(true), true);
        var no = Button(L("Cancel"), () => dialog.Close(false));
        dialog.Content = new Border { Padding = new Thickness(22), Child = Stack(message, yes, no) };
        DecorateDialog(dialog);
        if (!await dialog.ShowDialog<bool>(this)) return;
        try { await knownHosts.RemoveAsync(entry.Address, entry.Port); await RefreshKnownHostsAsync(list); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException) { await NoticeTextAsync(L("SaveError")); }
    }
}
