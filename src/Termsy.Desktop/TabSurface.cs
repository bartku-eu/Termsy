using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
namespace Termsy.Desktop;

/// <summary>Flat Noteix-style tab: active underline + hairline divider, no raised feet.</summary>
public sealed class TabSurface : Decorator
{
    public bool IsActive { get; init; }
    public IBrush? Background { get; init; }
    public IBrush? HoverBrush {get;init;}
    public IBrush? SeparatorBrush {get;init;}
    public IBrush? AccentBrush {get;init;}
    public TabSurface(){PointerEntered+=(_,_)=>InvalidateVisual();PointerExited+=(_,_)=>InvalidateVisual();}
    public override void Render(DrawingContext context)
    {
        var size = new Rect(Bounds.Size);
        var fill = IsActive ? Background : IsPointerOver ? HoverBrush : Brushes.Transparent;
        if (fill is not null) context.FillRectangle(fill, size);
        if (IsActive && AccentBrush is not null) context.FillRectangle(AccentBrush, new Rect(0, Math.Max(0, size.Height - 3), size.Width, 3));
        if (SeparatorBrush is not null) context.DrawLine(new Pen(SeparatorBrush, 1), new Point(size.Width - 0.5, 0), new Point(size.Width - 0.5, size.Height));
    }
}
