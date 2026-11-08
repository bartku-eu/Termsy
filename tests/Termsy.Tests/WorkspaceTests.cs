using Termsy.Core;
using Xunit;
namespace Termsy.Tests;
public class WorkspaceTests
{
    [Fact] public void ClosingLastTabCreatesStart() { var w=TestWorkspace.Create();w.Connect(w.Hosts[0]);w.Close(w.Active);Assert.Single(w.Tabs);Assert.Equal("Home",w.Active.View); }
    [Fact] public void SessionsReplaceOnlyCurrentTab() { var w=TestWorkspace.Create();var first=w.Active;w.Add();w.Connect(w.Hosts[0]);Assert.Equal("Home",first.View);Assert.Equal("Terminal",w.Active.View);Assert.Equal(2,w.Tabs.Count); }
    [Fact] public void ClosingBackgroundTabKeepsSelection() { var w=TestWorkspace.Create();var first=w.Active;w.Add();var active=w.Active;w.Close(first);Assert.Same(active,w.Active); }
    [Theory][InlineData("HOME LAB",1)][InlineData("192.168.1",3)][InlineData("does-not-exist",0)] public void SearchIsOfflineAndCaseInsensitive(string query,int count) => Assert.Equal(count,TestWorkspace.Create().Search(query).Count());
    [Theory][InlineData("22",true)][InlineData("65535",true)][InlineData("0",false)][InlineData("65536",false)][InlineData("abc",false)] public void PortValidation(string port,bool valid) => Assert.Equal(valid,Workspace.Valid("name","localhost","user",port));
    [Theory][InlineData("bad host")][InlineData("ssh://host")][InlineData("")] public void InvalidHostsAreRejected(string host) => Assert.False(Workspace.Valid("name",host,"user","22"));
}
