using System.Security.Cryptography;
using System.Text;
using Avalonia.Headless.XUnit;
using Termsy.Core;
using Termsy.Desktop;
using Termsy.Infrastructure;
using Xunit;
namespace Termsy.Tests;
public class FeatureTests : IDisposable
{
    readonly string dir = Path.Combine(Path.GetTempPath(), "TermsyFeatureTests", Guid.NewGuid().ToString("N"));
    public void Dispose() { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    static Task<bool> Yes(HostKeyChallenge _, CancellationToken __) => Task.FromResult(true);
    sealed class Vault : ISecretStore
    {
        public Task StoreAsync(Guid id, string secret, CancellationToken ct = default) => Task.CompletedTask;
        public Task<string?> ReadAsync(Guid id, CancellationToken ct = default) => Task.FromResult<string?>(null);
        public Task DeleteAsync(Guid id, CancellationToken ct = default) => Task.CompletedTask;
    }
    [Fact] public async Task KnownHostsCanBeListedRemovedAndCleared()
    {
        var store = new KnownHostStore(dir); var key = RandomNumberGenerator.GetBytes(32);
        await store.VerifyAsync("example.com", 22, "ssh-ed25519", key, Yes);
        var listed = await store.ListAsync(); Assert.Single(listed); Assert.StartsWith("SHA256:", listed[0].Fingerprint);
        await store.RemoveAsync("example.com", 22); Assert.Empty(await store.ListAsync());
        await store.VerifyAsync("example.org", 22, "ssh-ed25519", key, Yes); await store.ClearAsync(); Assert.Empty(await store.ListAsync());
    }
    [Fact] public async Task HostTransferExcludesSecretsAndImportSkipsDuplicates()
    {
        var source = new Workspace(new JsonHostRepository(dir), new Vault()); await source.LoadAsync();
        await source.SaveHostAsync(new("Lab", "localhost", "tester"), true, "secret-value");
        var json = HostTransfer.Serialize(source.Hosts);
        Assert.DoesNotContain("secret-value", json); Assert.DoesNotContain("SecretId", json, StringComparison.OrdinalIgnoreCase);
        var imported = HostTransfer.Parse(json); Assert.Single(imported);
        var target = new Workspace(new JsonHostRepository(Path.Combine(dir, "target"))); await target.LoadAsync();
        Assert.Equal(1, await target.ImportHostsAsync(imported)); Assert.Equal(0, await target.ImportHostsAsync(imported));
        Assert.Null(target.Hosts[0].SecretId); Assert.Null(target.Hosts[0].LastConnectedAt);
    }
    [Fact] public void SessionStoreRoundTripAndCorruptFileIsPreserved()
    {
        var store = new SessionStore(dir); var host = Guid.NewGuid();
        var state = new SessionState(1, new[] { new SessionTab("Terminal", host), new SessionTab("Home", null) }, 0);
        store.Save(state); var loaded = store.Load(); Assert.NotNull(loaded); Assert.Equal(2, loaded!.Tabs.Count); Assert.Equal(host, loaded.Tabs[0].HostId);
        var path = Path.Combine(dir, "session.json"); File.WriteAllText(path, "{broken");
        Assert.Throws<InvalidDataException>(() => new SessionStore(dir).Load());
        Assert.Equal("{broken", File.ReadAllText(path));
    }
    [AvaloniaFact] public async Task RestoredTerminalTabDoesNotConnectAutomatically()
    {
        var vm = new Workspace(); await vm.SaveHostAsync(new Host("Lab", "localhost", "tester")); var host = vm.Hosts[0];
        var sessions = new MemorySession(new SessionState(1, new[] { new SessionTab("Terminal", host.Id) }, 0));
        var connector = new CountingConnector(); var w = new MainWindow(vm, new MemoryPrefs(true), connector, sessionStore: sessions);
        try { w.Show(); Avalonia.Threading.Dispatcher.UIThread.RunJobs(); Assert.Single(vm.Tabs); Assert.Equal("Terminal", vm.Tabs[0].View); Assert.Equal(host.Id, vm.Tabs[0].Host!.Id); Assert.Equal(0, connector.Calls); }
        finally { w.Close(); }
    }
    [AvaloniaFact] public async Task SessionIsIgnoredAndResetToHomeWhenKeepTabsIsOff()
    {
        var vm = new Workspace(); await vm.SaveHostAsync(new Host("Lab", "localhost", "tester")); var host = vm.Hosts[0];
        var sessions = new MemorySession(new SessionState(1, new[] { new SessionTab("Terminal", host.Id), new SessionTab("Settings", null) }, 0));
        var w = new MainWindow(vm, new MemoryPrefs(false), sessionStore: sessions);
        try
        {
            w.Show(); Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            Assert.Single(vm.Tabs); Assert.Equal("Home", vm.Tabs[0].View);
        }
        finally { w.Close(); }
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        Assert.NotNull(sessions.Saved); Assert.Single(sessions.Saved!.Tabs); Assert.Equal("Home", sessions.Saved.Tabs[0].View);
    }
    sealed class MemoryPrefs(bool keepTabs = true) : IPreferencesStore { public Preferences Load() => new(KeepTabs: keepTabs); public void Save(Preferences p) { } }
    sealed class MemorySession(SessionState state) : ISessionStore { public SessionState? Saved; public SessionState? Load() => state; public void Save(SessionState s) { Saved = s; } }
    sealed class CountingConnector : ISshConnector { public int Calls; public Task<ISshSession> ConnectAsync(Host h, string? secret, TerminalSize size, Func<HostKeyChallenge, CancellationToken, Task<bool>> approve, TimeSpan timeout, CancellationToken ct = default) { Calls++; throw new InvalidOperationException("No automatic connection."); } }
    [AvaloniaFact] public void TerminalSearchAndBufferExportUsePlainText()
    {
        using var view = new SshTerminalView(); view.Apply(new());
        view.Feed(Encoding.UTF8.GetBytes("alpha\r\nbeta alpha\r\ngamma"));
        var matches = view.FindMatches("alpha"); Assert.Equal(2, matches.Count);
        Assert.Equal("alpha\nbeta alpha\ngamma", view.GetBufferText());
    }
}
