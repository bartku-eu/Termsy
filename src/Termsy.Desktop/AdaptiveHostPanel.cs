using Avalonia;
using Avalonia.Controls;
namespace Termsy.Desktop;

/// <summary>Equal-width cards with a real gutter, wrapping as the viewport narrows.</summary>
public sealed class AdaptiveHostPanel : Panel
{
    public const double Gap = 14;
    public const double MinimumCardWidth = 240;
    int Columns(double width) => double.IsFinite(width) ? Math.Max(1, Math.Min(Children.Count, (int)((width + Gap) / (MinimumCardWidth + Gap)))) : Math.Max(1, Children.Count);
    protected override Size MeasureOverride(Size availableSize)
    {
        var columns = Columns(availableSize.Width);
        var width = double.IsFinite(availableSize.Width) ? Math.Max(0, (availableSize.Width - (columns - 1) * Gap) / columns) : MinimumCardWidth;
        foreach (var child in Children) child.Measure(new Size(width, double.PositiveInfinity));
        var height = Children.Count == 0 ? 0 : Children.Max(c => c.DesiredSize.Height);
        var rows = (int)Math.Ceiling((double)Children.Count / columns);
        return new Size(double.IsFinite(availableSize.Width) ? availableSize.Width : columns * (width + Gap) - Gap, rows == 0 ? 0 : rows * height + (rows - 1) * Gap);
    }
    protected override Size ArrangeOverride(Size finalSize)
    {
        var columns = Columns(finalSize.Width);
        var width = Math.Max(0, (finalSize.Width - (columns - 1) * Gap) / columns);
        var height = Children.Count == 0 ? 0 : Children.Max(c => c.DesiredSize.Height);
        for (var i = 0; i < Children.Count; i++) Children[i].Arrange(new Rect((i % columns) * (width + Gap), (i / columns) * (height + Gap), width, height));
        return finalSize;
    }
}
