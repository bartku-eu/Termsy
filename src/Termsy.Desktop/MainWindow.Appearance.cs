using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
namespace Termsy.Desktop;
public partial class MainWindow
{
    void UpdateTabWidths()
    {
        foreach(var tab in tabs.Children.OfType<TabSurface>()) tab.Width=UiTokens.TabWidth;
    }
    void UpdateTabScrollState()
    {
        if (tabScrollViewer is null || tabScrollButtons is null || tabScrollLeftButton is null || tabScrollRightButton is null) return;
        if (tabScrollViewer.Viewport.Width <= 0) return;
        var overflow = tabScrollViewer.Extent.Width > tabScrollViewer.Viewport.Width + 0.5;
        var max = Math.Max(0, tabScrollViewer.Extent.Width - tabScrollViewer.Viewport.Width);
        if (tabScrollViewer.Offset.X > max + 0.5) tabScrollViewer.Offset = new Vector(max, 0);
        var offset = Math.Clamp(tabScrollViewer.Offset.X, 0, max);
        tabScrollButtons.Opacity = overflow ? 1 : 0;
        tabScrollButtons.IsHitTestVisible = overflow;
        tabScrollLeftButton.IsEnabled = overflow && offset > 0.5;
        tabScrollRightButton.IsEnabled = overflow && offset < max - 0.5;
        tabScrollLeftButton.Opacity = tabScrollLeftButton.IsEnabled ? 1 : 0.35;
        tabScrollRightButton.Opacity = tabScrollRightButton.IsEnabled ? 1 : 0.35;
    }
    void ScrollTabsBy(double delta)
    {
        if (tabScrollViewer is null) return;
        var max = Math.Max(0, tabScrollViewer.Extent.Width - tabScrollViewer.Viewport.Width);
        tabScrollViewer.Offset = new Vector(Math.Clamp(tabScrollViewer.Offset.X + delta, 0, max), 0);
        UpdateTabScrollState();
    }
    void EnsureActiveTabVisible()
    {
        if (tabScrollViewer is null || tabScrollViewer.Viewport.Width <= 0) return;
        var surfaces = tabs.Children.OfType<TabSurface>().ToArray();
        var active = surfaces.FirstOrDefault(t => t.IsActive);
        if (active is null) return;
        var left = active.Bounds.X;
        var right = left + active.Bounds.Width;
        var offset = tabScrollViewer.Offset.X;
        var max = Math.Max(0, tabScrollViewer.Extent.Width - tabScrollViewer.Viewport.Width);
        double target = offset;
        if (active == surfaces[^1]) target = max;
        else if (left < offset) target = left;
        else if (right > offset + tabScrollViewer.Viewport.Width) target = right - tabScrollViewer.Viewport.Width;
        target = Math.Clamp(target, 0, max);
        if (Math.Abs(target - offset) > 0.5) tabScrollViewer.Offset = new Vector(target, 0);
    }
    void ApplyInputStyles(Window window)
    {
        window.Styles.Clear();
        var text=new Style(s=>s.OfType<TextBox>());
        text.Setters.Add(new Setter(TextBox.CornerRadiusProperty,new CornerRadius(UiTokens.ControlRadius)));
        text.Setters.Add(new Setter(TextBox.MinHeightProperty,40d));
        text.Setters.Add(new Setter(TextBox.VerticalContentAlignmentProperty,VerticalAlignment.Center));
        text.Setters.Add(new Setter(TextBox.PaddingProperty,new Thickness(12,8)));
        text.Setters.Add(new Setter(TextBox.BackgroundProperty,Brush(Palette.Field)));
        text.Setters.Add(new Setter(TextBox.ForegroundProperty,Brush(Palette.Text)));
        text.Setters.Add(new Setter(TextBox.BorderBrushProperty,Brush(Palette.Border)));window.Styles.Add(text);
        var combo=new Style(s=>s.OfType<ComboBox>());
        combo.Setters.Add(new Setter(ComboBox.CornerRadiusProperty,new CornerRadius(UiTokens.ControlRadius)));
        combo.Setters.Add(new Setter(ComboBox.MinHeightProperty,40d));
        combo.Setters.Add(new Setter(ComboBox.VerticalContentAlignmentProperty,VerticalAlignment.Center));
        combo.Setters.Add(new Setter(ComboBox.PaddingProperty,new Thickness(12,8)));
        combo.Setters.Add(new Setter(ComboBox.BackgroundProperty,Brush(Palette.Field)));
        combo.Setters.Add(new Setter(ComboBox.ForegroundProperty,Brush(Palette.Text)));
        combo.Setters.Add(new Setter(ComboBox.BorderBrushProperty,Brush(Palette.Border)));window.Styles.Add(combo);
        var focus=new Style(s=>s.OfType<TextBox>().Class(":focus"));focus.Setters.Add(new Setter(TextBox.BorderBrushProperty,Brush(Palette.Accent)));window.Styles.Add(focus);
    }
    void DecorateDialog(Window dialog)
    {
        dialog.RequestedThemeVariant=RequestedThemeVariant;dialog.Background=Surface;dialog.Foreground=Foreground;ApplyInputStyles(dialog);
    }
}
