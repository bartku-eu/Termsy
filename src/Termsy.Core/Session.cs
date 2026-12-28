namespace Termsy.Core;

public sealed record SessionTab(string View, Guid? HostId);
public sealed record SessionState(int Schema, IReadOnlyList<SessionTab> Tabs, int ActiveIndex);
public interface ISessionStore
{
    SessionState? Load();
    void Save(SessionState state);
}
