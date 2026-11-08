using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;
using Avalonia.VisualTree;
namespace Termsy.Desktop;

public sealed class TransientScrollViewer : ScrollViewer
{
    readonly DispatcherTimer idle = new() { Interval = TimeSpan.FromMilliseconds(750) };
    public TransientScrollViewer()
    {
        AllowAutoHide = true;
        idle.Tick += (_, _) => { idle.Stop(); SetBars(false); };
        ScrollChanged += (_, e) => { if (e.OffsetDelta.X == 0 && e.OffsetDelta.Y == 0) return; SetBars(true); idle.Stop(); idle.Start(); };
        DetachedFromVisualTree += (_, _) => idle.Stop();
    }
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e) { base.OnApplyTemplate(e); SetBars(false); }
    void SetBars(bool visible) { foreach (var bar in this.GetVisualDescendants().OfType<ScrollBar>()) { bar.Opacity = visible ? 1 : 0; bar.IsHitTestVisible = visible; } }
}
