using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Layout;

namespace Termsy.Desktop;

/// <summary>Shared outline iconography (24-unit grid, rounded strokes) used by the flat chrome.</summary>
public static class AppIcons
{
    public const string Settings = "M 9.5,6.0 L 10.2,3.0 L 13.8,3.0 L 14.5,6.0 L 17.1,4.4 L 19.6,6.9 L 18.0,9.5 L 21.0,10.2 L 21.0,13.8 L 18.0,14.5 L 19.6,17.1 L 17.1,19.6 L 14.5,18.0 L 13.8,21.0 L 10.2,21.0 L 9.5,18.0 L 6.9,19.6 L 4.4,17.1 L 6.0,14.5 L 3.0,13.8 L 3.0,10.2 L 6.0,9.5 L 4.4,6.9 L 6.9,4.4 Z M 12,8.9 A 3.1,3.1 0 1 1 12,15.1 A 3.1,3.1 0 1 1 12,8.9";
    public const string Minimize = "M 5,12 H 19";
    public const string Maximize = "M 5,5 H 19 V 19 H 5 Z";
    public const string Close = "M 5,5 L 19,19 M 19,5 L 5,19";
    public const string Plus = "M 12,4 V 20 M 4,12 H 20";
    public const string More = "M 5,12 H 5.01 M 12,12 H 12.01 M 19,12 H 19.01";
    public const string Home = "M 3,11 L 12,3 L 21,11 M 5,10 V 20 H 19 V 10 M 9,20 V 14 H 15 V 20";
    public const string Host = "M 5,4 H 19 V 20 H 5 Z M 9,8 H 15 M 9,12 H 15 M 9,16 H 13";
    public const string Hosts = "M 4,5 H 20 M 4,12 H 20 M 4,19 H 20 M 8,5 V 19";
    public const string Form = "M 12,5 V 19 M 5,12 H 19";
    public const string Search = "M 10,4 A 6,6 0 1 1 10,16 A 6,6 0 1 1 10,4 M 14.5,14.5 L 20,20";
    public const string Back = "M 19,12 H 5 M 11,6 L 5,12 L 11,18";
    public const string Star = "M 12,3 L 14.7,9.2 L 21.5,10 L 16.3,14.5 L 17.9,21 L 12,17.7 L 6.1,21 L 7.7,14.5 L 2.5,10 L 9.3,9.2 Z";
    public const string StarOutline = Star;
    public const string ChevronUp = "M 6,15 L 12,9 L 18,15";
    public const string ChevronDown = "M 6,9 L 12,15 L 18,9";
    public const string ChevronLeft = "M 15,6 L 9,12 L 15,18";
    public const string ChevronRight = "M 9,6 L 15,12 L 9,18";
    public const string Copy = "M 8,8 H 20 V 20 H 8 Z M 5,16 V 4 H 16";
    public const string Paste = "M 7,6 H 4 V 21 H 18 V 6 H 15 M 9,4 H 15 V 8 H 9 Z";
    public const string Export = "M 12,3 V 15 M 7,10 L 12,15 L 17,10 M 4,18 V 21 H 20 V 18";
    public const string Disconnect = "M 8,2 V 9 M 4,4 A 7,7 0 1 0 20,4";
    public const string Reconnect = "M 20,12 A 8,8 0 1 1 17.5,6 M 18,2 V 7 H 13";
    public const string Check = "M 4,12 L 9,17 L 20,6";
    public const string Alert = "M 12,3 L 22,21 H 2 Z M 12,9 V 15 M 12,18 H 12.01";

    public static Control Make(string data, double size, IBrush? stroke, double thickness = 1.6)
    {
        var icon = new Avalonia.Controls.Shapes.Path
        {
            Data = Geometry.Parse(data),
            Width = 24,
            Height = 24,
            Stroke = stroke ?? Brushes.White,
            StrokeThickness = thickness,
            StrokeLineCap = PenLineCap.Round,
            StrokeJoin = PenLineJoin.Round,
            Stretch = Stretch.None,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        return new Avalonia.Controls.Viewbox { Width = size, Height = size, Stretch = Stretch.Uniform, Child = icon, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
    }
}
