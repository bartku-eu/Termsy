using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
namespace Termsy.Desktop;

/// <summary>Concave feet join the selected tab to the content surface.</summary>
public sealed class TabSurface : Decorator
{
    public bool IsActive { get; init; }
    public IBrush? Background { get; init; }
    public CornerRadius CornerRadius { get; init; }
    public IBrush? HoverBrush {get;init;}
    public IBrush? SeparatorBrush {get;init;}
    public TabSurface(){PointerEntered+=(_,_)=>InvalidateVisual();PointerExited+=(_,_)=>InvalidateVisual();}
    public override void Render(DrawingContext context)
    {
        context.DrawRectangle(!IsActive&&IsPointerOver?HoverBrush:Background,null,new RoundedRect(new Rect(Bounds.Size),CornerRadius));
        if(!IsActive&&SeparatorBrush is not null&&!IsPointerOver)context.DrawLine(new Pen(SeparatorBrush),new Point(Bounds.Width-.5,9),new Point(Bounds.Width-.5,Bounds.Height-9));
        if (!IsActive || Background is null || Bounds.Height < 8) return;
        var w = Bounds.Width; var h = Bounds.Height; const double radius = 8;
        var feet = new StreamGeometry();
        using (var path = feet.Open())
        {
            path.BeginFigure(new Point(-radius,h),true);
            path.ArcTo(new Point(0,h-radius),new Size(radius,radius),0,false,SweepDirection.CounterClockwise);
            path.LineTo(new Point(0,h)); path.EndFigure(true);
            path.BeginFigure(new Point(w,h-radius),true);
            path.ArcTo(new Point(w+radius,h),new Size(radius,radius),0,false,SweepDirection.CounterClockwise);
            path.LineTo(new Point(w,h)); path.EndFigure(true);
        }
        context.DrawGeometry(Background,null,feet);
    }
}
