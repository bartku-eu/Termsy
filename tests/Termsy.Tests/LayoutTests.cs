using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using Termsy.Core;
using Termsy.Desktop;
using Xunit;
namespace Termsy.Tests;
public class LayoutTests
{
    [AvaloniaTheory]
    [InlineData(510,1)] [InlineData(780,2)] [InlineData(300,1)] [InlineData(1100,3)]
    public void FavoriteCardsHaveEqualWidthsAndGutters(double width,int columns)
    {
        var panel=new AdaptiveHostPanel();
        for(var i=0;i<7;i++) panel.Children.Add(new Border { Height=130 });
        panel.Measure(new Size(width,double.PositiveInfinity)); panel.Arrange(new Rect(0,0,width,panel.DesiredSize.Height));
        var first=panel.Children[0].Bounds;
        // Avalonia rounds arranged edges to device pixels.
        Assert.InRange(Math.Abs((width-(columns-1)*AdaptiveHostPanel.Gap)/columns-first.Width),0,1);
        if(columns>1) Assert.InRange(panel.Children[1].Bounds.X-first.Right,AdaptiveHostPanel.Gap-1,AdaptiveHostPanel.Gap+1);
        Assert.InRange(Math.Abs(first.Width-panel.Children[columns].Bounds.Width),0,1);
        Assert.InRange(Math.Abs(first.Bottom+AdaptiveHostPanel.Gap-panel.Children[columns].Bounds.Y),0,1);
    }
    class Store : IPreferencesStore { public Preferences Load()=>new(); public void Save(Preferences value){} }
    [AvaloniaFact] public void CloseButtonBelongsToTheSameTabSurfaceAsCaption()
    {
        var w=new MainWindow(TestWorkspace.Create(),new Store());w.Show();
        try {
            var caption=w.GetVisualDescendants().OfType<Button>().Single(b=>b.Name=="TabCaption");
            var row=Assert.IsType<DockPanel>(caption.Parent);
            var close=Assert.IsType<Button>(row.Children[0]);
            Assert.IsType<Avalonia.Controls.Viewbox>(close.Content);var surface=Assert.IsType<TabSurface>(row.Parent);Assert.True(surface.IsActive);
            Assert.Equal(180,surface.Width);Assert.Equal(36,surface.Height);
            Assert.Equal(Avalonia.Layout.HorizontalAlignment.Left,caption.HorizontalContentAlignment);
            var search=w.GetVisualDescendants().OfType<TextBox>().First();
            Assert.Equal(Avalonia.Layout.VerticalAlignment.Center,search.VerticalContentAlignment);
        } finally {w.Close();}
    }
    [AvaloniaFact] public void HomeBrandUsesCorrectProductName()
    {
        var w=new MainWindow(TestWorkspace.Create(),new Store());w.Show();
        try {
            var texts=w.GetVisualDescendants().OfType<TextBlock>().Select(t=>t.Text).ToArray();
            Assert.Contains("Termsy",texts);
            Assert.DoesNotContain("Terms y",texts);
        } finally {w.Close();}
    }
    [AvaloniaFact] public void TitlebarAndTabsUseCompactHeight()
    {
        var w=new MainWindow(TestWorkspace.Create(),new Store());w.Show();
        try {
            var bar=w.GetVisualDescendants().OfType<DockPanel>().Single(d=>d.Name=="TitleBar");
            Assert.Equal(36,bar.Height);
            Assert.All(w.GetVisualDescendants().OfType<TabSurface>(),t=>{Assert.Equal(180,t.Width);Assert.Equal(36,t.Height);});
            var newTab=w.GetVisualDescendants().OfType<Button>().Single(b=>b.Name=="NewTab");
            Assert.Equal(36,newTab.Height);
            var settings=w.GetVisualDescendants().OfType<Button>().Single(b=>b.Name=="SettingsButton");
            Assert.Equal(36,settings.Height);
        } finally {w.Close();}
    }
    [AvaloniaFact] public void TitlebarHasSubtleBottomSeparator()
    {
        var w=new MainWindow(TestWorkspace.Create(),new Store());w.Show();
        try {
            var bar=w.GetVisualDescendants().OfType<DockPanel>().Single(d=>d.Name=="TitleBar");
            var frame=Assert.IsType<Border>(bar.Parent);
            Assert.Equal(36,bar.Height);
            Assert.Equal(37,frame.Height);
            Assert.Equal(1,frame.BorderThickness.Bottom);
        } finally {w.Close();}
    }
    [AvaloniaFact] public void TitlebarButtonsShareTheSameVerticalCenter()
    {
        var w=new MainWindow(TestWorkspace.Create(),new Store());w.Show();
        try {
            var buttons=w.GetVisualDescendants().OfType<Button>().Where(b=>new[]{"NewTab","SettingsButton","WindowClose","WindowMinimize","WindowMaximize"}.Contains(b.Name)).ToArray();
            Assert.Equal(5,buttons.Length);
            var centers=buttons.Select(b=>b.TranslatePoint(new Point(b.Bounds.Width/2,b.Bounds.Height/2),w)!.Value.Y).ToArray();
            Assert.InRange(centers.Max()-centers.Min(),0,1);
        } finally {w.Close();}
    }
}
