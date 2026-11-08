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
    [InlineData(510,2)] [InlineData(780,3)] [InlineData(300,1)] [InlineData(1100,4)]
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
            Assert.IsType<Avalonia.Controls.Shapes.Path>(close.Content);Assert.True(Assert.IsType<TabSurface>(row.Parent).IsActive);
            Assert.Equal(Avalonia.Layout.HorizontalAlignment.Left,caption.HorizontalContentAlignment);
            var scale=Assert.IsType<Avalonia.Media.ScaleTransform>(((Avalonia.Controls.Shapes.Path)close.Content!).RenderTransform);
            Assert.Equal(.5,scale.ScaleX);Assert.Equal(.5,scale.ScaleY);
            var search=w.GetVisualDescendants().OfType<TextBox>().First();
            Assert.Equal(Avalonia.Layout.VerticalAlignment.Center,search.VerticalContentAlignment);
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
