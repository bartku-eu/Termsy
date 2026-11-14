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
        var width=Math.Clamp((ClientSize.Width-350)/Math.Max(1,vm.Tabs.Count),84,224);
        foreach(var tab in tabs.Children.OfType<TabSurface>()){
            tab.Width=width;
            if(tab.Child is DockPanel row&&row.Children.OfType<Button>().FirstOrDefault(b=>b.Name=="TabCaption")?.Content is TextBlock text)text.MaxWidth=Math.Max(30,width-48);
        }
    }
    void ApplyInputStyles(Window window)
    {
        window.Styles.Clear();
        var text=new Style(s=>s.OfType<TextBox>());
        text.Setters.Add(new Setter(TextBox.CornerRadiusProperty,new CornerRadius(12)));
        text.Setters.Add(new Setter(TextBox.MinHeightProperty,42d));
        text.Setters.Add(new Setter(TextBox.VerticalContentAlignmentProperty,VerticalAlignment.Center));
        text.Setters.Add(new Setter(TextBox.PaddingProperty,new Thickness(12,8)));
        text.Setters.Add(new Setter(TextBox.BackgroundProperty,Brush(Palette.Field)));
        text.Setters.Add(new Setter(TextBox.ForegroundProperty,Brush(Palette.Text)));
        text.Setters.Add(new Setter(TextBox.BorderBrushProperty,Brush(Palette.Border)));window.Styles.Add(text);
        var combo=new Style(s=>s.OfType<ComboBox>());
        combo.Setters.Add(new Setter(ComboBox.CornerRadiusProperty,new CornerRadius(12)));
        combo.Setters.Add(new Setter(ComboBox.MinHeightProperty,42d));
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
