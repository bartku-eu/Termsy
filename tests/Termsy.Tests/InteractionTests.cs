using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Termsy.Core;
using Termsy.Desktop;
using Xunit;
namespace Termsy.Tests;
public class InteractionTests
{
    class Store : IPreferencesStore { public Preferences Load()=>new(); public void Save(Preferences value){} }
    [AvaloniaFact] public void TitlebarIconsHighlightOnHoverAndResetOnLeave()
    {
        var w=new MainWindow(TestWorkspace.Create(),new Store());w.Show();
        try {
            foreach(var name in new[]{"NewTab","SettingsButton","WindowClose","WindowMinimize","WindowMaximize","TabClose"})
            {
                var button=w.GetVisualDescendants().OfType<Button>().Single(b=>b.Name==name);
                var highlight=button.GetVisualDescendants().OfType<Border>().Single(b=>b.Name=="IconHighlight");
                var point=button.TranslatePoint(new Point(button.Bounds.Width/2,button.Bounds.Height/2),w)!.Value;
                w.MouseMove(point);Dispatcher.UIThread.RunJobs();
                Assert.True(button.IsPointerOver);
                Assert.True(((Avalonia.Media.ISolidColorBrush)highlight.Background!).Color.A>0);
                w.MouseMove(new Point(600,200));Dispatcher.UIThread.RunJobs();
                Assert.Equal(0,((Avalonia.Media.ISolidColorBrush)highlight.Background!).Color.A);
            }
        } finally {w.Close();}
    }
    [AvaloniaFact] public void TabHoverUsesSurfaceWithoutCaptionButtonChrome()
    {
        var vm=TestWorkspace.Create();vm.Add();
        var w=new MainWindow(vm,new Store());w.Show();
        try {
            Dispatcher.UIThread.RunJobs();
            var caption=w.GetVisualDescendants().OfType<Button>().First(b=>b.Name=="TabCaption");
            var surface=caption.GetVisualAncestors().OfType<TabSurface>().First();
            var presenter=caption.GetVisualDescendants().OfType<Avalonia.Controls.Presenters.ContentPresenter>().Single(p=>p.Name=="TabCaptionPresenter");
            var point=caption.TranslatePoint(new Point(caption.Bounds.Width/2,caption.Bounds.Height/2),w)!.Value;
            w.MouseMove(point);Dispatcher.UIThread.RunJobs();
            Assert.True(surface.IsPointerOver);
            var background=Assert.IsAssignableFrom<Avalonia.Media.ISolidColorBrush>(presenter.Background);
            Assert.Equal(0,background.Color.A);
            w.MouseMove(new Point(600,300));Dispatcher.UIThread.RunJobs();
            Assert.False(surface.IsPointerOver);
        } finally {w.Close();}
    }
    [AvaloniaFact] public void DraggingCaptionReordersTabsAndClickSelects()
    {
        var vm=TestWorkspace.Create();var first=vm.Active;vm.Add();var second=vm.Active;
        var w=new MainWindow(vm,new Store());w.Show();
        try {
            var captions=w.GetVisualDescendants().OfType<Button>().Where(b=>b.Name=="TabCaption").ToArray();
            var from=captions[0].TranslatePoint(new Point(30,20),w)!.Value;
            var to=captions[1].TranslatePoint(new Point(60,20),w)!.Value;
            w.MouseDown(from,MouseButton.Left);w.MouseMove(to,RawInputModifiers.LeftMouseButton);w.MouseUp(to,MouseButton.Left);Dispatcher.UIThread.RunJobs();
            Assert.Same(second,vm.Tabs[0]);Assert.Same(first,vm.Tabs[1]);Assert.Same(second,vm.Active);
            captions=w.GetVisualDescendants().OfType<Button>().Where(b=>b.Name=="TabCaption").ToArray();
            var point=captions[1].TranslatePoint(new Point(25,20),w)!.Value;
            w.MouseDown(point,MouseButton.Left);w.MouseUp(point,MouseButton.Left);Dispatcher.UIThread.RunJobs();Assert.Same(first,vm.Active);
        } finally {w.Close();}
    }
    [AvaloniaFact] public void EmptyTabAreaSelectsReordersAndCloseOnlyClosesItsTab()
    {
        var vm=TestWorkspace.Create();var first=vm.Active;vm.Add();var second=vm.Active;
        var w=new MainWindow(vm,new Store());w.Show();
        try {
            Point EmptyPoint(int index,double y) {
                var surface=w.GetVisualDescendants().OfType<TabSurface>().ElementAt(index);
                return surface.TranslatePoint(new Point(surface.Bounds.Width-45,y),w)!.Value;
            }
            // Blank space beyond the title and the top/bottom edges are all part of the tab.
            foreach(var y in new[]{1d,18d,35d}) {
                vm.Select(second);Dispatcher.UIThread.RunJobs();
                var point=EmptyPoint(0,y);
                w.MouseDown(point,MouseButton.Left);w.MouseUp(point,MouseButton.Left);Dispatcher.UIThread.RunJobs();
                Assert.Same(first,vm.Active);
            }
            var from=EmptyPoint(0,18);var to=EmptyPoint(1,18);
            w.MouseDown(from,MouseButton.Left);w.MouseMove(to,RawInputModifiers.LeftMouseButton);w.MouseUp(to,MouseButton.Left);Dispatcher.UIThread.RunJobs();
            Assert.Same(second,vm.Tabs[0]);Assert.Same(first,vm.Tabs[1]);Assert.Same(first,vm.Active);
            var close=w.GetVisualDescendants().OfType<Button>().First(b=>b.Name=="TabClose");
            var pointClose=close.TranslatePoint(new Point(close.Bounds.Width/2,close.Bounds.Height/2),w)!.Value;
            w.MouseDown(pointClose,MouseButton.Left);w.MouseUp(pointClose,MouseButton.Left);Dispatcher.UIThread.RunJobs();
            Assert.Single(vm.Tabs);Assert.Same(first,vm.Active);
        } finally {w.Close();}
    }
    [AvaloniaTheory][InlineData("middle")][InlineData("close")][InlineData("shortcut")]
    public void ClosingLastTabClosesWindow(string method)
    {
        var vm=TestWorkspace.Create();vm.Add();var active=vm.Active;var w=new MainWindow(vm,new Store());w.Show();
        try {
            var first=w.GetVisualDescendants().OfType<TabSurface>().First();
            var point=first.TranslatePoint(new Point(first.Bounds.Width-45,18),w)!.Value;
            w.MouseDown(point,MouseButton.Middle);w.MouseUp(point,MouseButton.Middle);Dispatcher.UIThread.RunJobs();
            Assert.Single(vm.Tabs);Assert.Same(active,vm.Active);Assert.True(w.IsVisible);
            if(method=="shortcut")w.KeyPressQwerty(PhysicalKey.W,RawInputModifiers.Control);
            else {
                Control target=method=="middle"?w.GetVisualDescendants().OfType<TabSurface>().Single():w.GetVisualDescendants().OfType<Button>().Single(b=>b.Name=="TabClose");
                point=target.TranslatePoint(new Point(target.Bounds.Width/2,target.Bounds.Height/2),w)!.Value;
                var button=method=="middle"?MouseButton.Middle:MouseButton.Left;
                w.MouseDown(point,button);w.MouseUp(point,button);
            }
            Dispatcher.UIThread.RunJobs();Assert.False(w.IsVisible);
        }finally{w.Close();}
    }
    [AvaloniaFact] public void ClosingOnlyNonStartTabLeavesStartAndClosingOnlyStartClosesWindow()
    {
        var vm=TestWorkspace.Create();vm.Navigate("Settings");
        var w=new MainWindow(vm,new Store());w.Show();
        try {
            Dispatcher.UIThread.RunJobs();
            var close=w.GetVisualDescendants().OfType<Button>().Single(b=>b.Name=="TabClose");
            var point=close.TranslatePoint(new Point(close.Bounds.Width/2,close.Bounds.Height/2),w)!.Value;
            w.MouseDown(point,MouseButton.Left);w.MouseUp(point,MouseButton.Left);Dispatcher.UIThread.RunJobs();
            Assert.True(w.IsVisible);Assert.Single(vm.Tabs);Assert.Equal("Home",vm.Active.View);
            w.KeyPressQwerty(PhysicalKey.W,RawInputModifiers.Control);Dispatcher.UIThread.RunJobs();
            Assert.False(w.IsVisible);
        } finally { if(w.IsVisible)w.Close(); }
    }
    [AvaloniaFact] public void WheelMovesPageInBothDirectionsAndShowsScrollbar()
    {
        var vm=TestWorkspace.Create();var w=new MainWindow(vm,new Store()) {Width=760,Height=560};w.Show();vm.Navigate("Hosts");Dispatcher.UIThread.RunJobs();
        try {
            var scroll=w.GetVisualDescendants().OfType<TransientScrollViewer>().Single();
            Assert.True(scroll.Extent.Height>scroll.Viewport.Height);
            var bar=scroll.GetVisualDescendants().OfType<ScrollBar>().Single(b=>b.Orientation==Avalonia.Layout.Orientation.Vertical && b.GetVisualAncestors().OfType<ScrollViewer>().First()==scroll);
            Assert.Equal(0,bar.Opacity);
            w.MouseWheel(new Point(450,420),new Vector(0,-3));Dispatcher.UIThread.RunJobs();
            Assert.True(scroll.Offset.Y>0);Assert.Equal(1,bar.Opacity);
            var offset=scroll.Offset.Y;
            w.MouseWheel(new Point(450,420),new Vector(0,3));Dispatcher.UIThread.RunJobs();Assert.True(scroll.Offset.Y<offset);
        } finally {w.Close();}
    }
    [AvaloniaFact] public void SingleTabHidesScrollArrows()
    {
        var w=new MainWindow(TestWorkspace.Create(),new Store());w.Show();
        try {
            Dispatcher.UIThread.RunJobs();
            var arrows=w.GetVisualDescendants().OfType<StackPanel>().Single(s=>s.Name=="TabScrollButtons");
            Assert.Equal(0,arrows.Opacity);
            Assert.False(arrows.IsHitTestVisible);
            var left=w.GetVisualDescendants().OfType<Button>().Single(b=>b.Name=="TabScrollLeft");
            var right=w.GetVisualDescendants().OfType<Button>().Single(b=>b.Name=="TabScrollRight");
            Assert.False(left.IsEnabled);Assert.False(right.IsEnabled);
        } finally {w.Close();}
    }
    [AvaloniaFact] public void OverflowingTabsShowArrowsAndScrollBothWays()
    {
        var vm=TestWorkspace.Create();for(var i=0;i<7;i++)vm.Add();
        var w=new MainWindow(vm,new Store());w.Show();
        try {
            Dispatcher.UIThread.RunJobs();
            var scroll=w.GetVisualDescendants().OfType<ScrollViewer>().Single(s=>s.Name=="TabScroll");
            var arrows=w.GetVisualDescendants().OfType<StackPanel>().Single(s=>s.Name=="TabScrollButtons");
            var left=w.GetVisualDescendants().OfType<Button>().Single(b=>b.Name=="TabScrollLeft");
            var right=w.GetVisualDescendants().OfType<Button>().Single(b=>b.Name=="TabScrollRight");
            Assert.True(scroll.Extent.Width>scroll.Viewport.Width);
            Assert.Equal(1,arrows.Opacity);Assert.True(arrows.IsHitTestVisible);
            // The newly added active tab is automatically scrolled into view at the right edge.
            var end=scroll.Offset.X;Assert.True(end>0);
            Assert.False(right.IsEnabled);Assert.True(left.IsEnabled);
            left.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));Dispatcher.UIThread.RunJobs();
            Assert.True(scroll.Offset.X<end);Assert.True(right.IsEnabled);
            var leftOffset=scroll.Offset.X;
            right.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));Dispatcher.UIThread.RunJobs();
            Assert.True(scroll.Offset.X>leftOffset);Assert.False(right.IsEnabled);
            w.MouseWheel(new Point(300,18),new Vector(0,3));Dispatcher.UIThread.RunJobs();
            Assert.True(scroll.Offset.X<end);
            w.MouseWheel(new Point(300,18),new Vector(0,-3));Dispatcher.UIThread.RunJobs();
            Assert.True(scroll.Offset.X>leftOffset);
            w.Width=2000;Dispatcher.UIThread.RunJobs();
            Assert.Equal(0,arrows.Opacity);Assert.False(arrows.IsHitTestVisible);
        } finally {w.Close();}
    }
    [Fact] public void ReorderKeepsTabIdentityAndActiveSession()
    {
        var vm=TestWorkspace.Create();var first=vm.Active;vm.Connect(vm.Hosts[0]);vm.Add();var active=vm.Active;vm.MoveTab(first,1);
        Assert.Same(first,vm.Tabs[1]);Assert.Same(active,vm.Active);Assert.Equal("Terminal",first.View);
        vm.MoveTab(first,-1);Assert.Same(first,vm.Tabs[1]);
    }
}
