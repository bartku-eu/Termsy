using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Styling;
using Termsy.Core;

namespace Termsy.Desktop;

/// <summary>Two-pane About panel following Design.md §5.7, with a square Termsy card and a vertical narrow layout.</summary>
public sealed class AboutPanel : UserControl
{
    public const double StackThreshold = 560;
    public bool IsStacked { get; private set; }

    readonly Grid layout = new() { Name = "AboutPanelLayout" };
    readonly Border appPane;
    readonly Border creatorPane;
    readonly Border separator;
    readonly Image logo;

    public AboutPanel(BuildIdentity identity, ThemePalette palette, Func<string, string> localize, Action<string> openLink)
    {
        IBrush B(string color) => Brush.Parse(color);
        var panel = B(palette.Panel);
        var surface = B(palette.Surface);
        var hairline = B(palette.Hairline);
        var text = B(palette.Text);
        var muted = B(palette.Muted);
        var accent = B(palette.Accent);
        var softHover = B(palette.SoftHover);
        var iconInk = B(palette.IconInk);

        TextBlock Label(string value, double size, IBrush color, FontWeight? weight = null) => new()
        {
            Text = value, FontSize = size, Foreground = color, FontWeight = weight ?? FontWeight.Normal,
            VerticalAlignment = VerticalAlignment.Center
        };

        var header = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16 };
        logo = new Image
        {
            Source = new Bitmap(AssetLoader.Open(new Uri("avares://Termsy.Desktop/Assets/termsy.png"))),
            Width = 56, Height = 56, VerticalAlignment = VerticalAlignment.Center, Stretch = Stretch.Uniform
        };
        header.Children.Add(logo);
        var heading = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center };
        heading.Children.Add(Label("Termsy", 23, text, FontWeight.SemiBold));
        heading.Children.Add(Label(localize("AppTagline"), 12.5, muted));
        header.Children.Add(heading);

        var description = new TextBlock
        {
            Name = "AboutDescription", Text = localize("AppDescription"), FontSize = 13,
            Foreground = text, Opacity = 0.86, TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 15, 0, 0), VerticalAlignment = VerticalAlignment.Top
        };

        StackPanel MetaField(string label, string value, string name)
        {
            var field = new StackPanel { Spacing = 3 };
            field.Children.Add(Label(label, 11, muted, FontWeight.SemiBold));
            var valueBlock = Label(value, 14, text, FontWeight.SemiBold);
            valueBlock.Name = name;
            field.Children.Add(valueBlock);
            return field;
        }

        var meta = new Border
        {
            BorderBrush = hairline, BorderThickness = new Thickness(0, 1, 0, 0), Padding = new Thickness(0, 15, 0, 0),
            Child = new StackPanel
            {
                Orientation = Orientation.Horizontal, Spacing = 40,
                Children =
                {
                    MetaField(localize("AboutVersion"), identity.Version, "AboutVersionValue"),
                    MetaField(localize("AboutBuild"), identity.Build, "AboutBuildValue")
                }
            }
        };

        var appGrid = new Grid { RowDefinitions = new RowDefinitions("Auto,*,Auto") };
        appGrid.Children.Add(header);
        Grid.SetRow(description, 1); appGrid.Children.Add(description);
        Grid.SetRow(meta, 2); appGrid.Children.Add(meta);
        appPane = new Border { Name = "AboutApplicationPane", Child = appGrid };

        Button ActiveLink(string name, string labelKey, string url, string iconData, bool filled)
        {
            var label = localize(labelKey);
            var content = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), ColumnSpacing = 8 };
            var icon = filled ? AppIcons.MakeFilled(iconData, 14, accent) : AppIcons.Make(iconData, 14, accent, 1.6);
            icon.VerticalAlignment = VerticalAlignment.Center;
            content.Children.Add(icon);
            var caption = Label(label, 12.5, text);
            Grid.SetColumn(caption, 1); content.Children.Add(caption);
            var external = AppIcons.Make(AppIcons.OpenExternal, 11, muted, 1.5);
            external.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(external, 2); content.Children.Add(external);

            var button = new Button
            {
                Name = name, Content = content, Height = 34, Padding = new Thickness(10, 0),
                HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Stretch,
                Background = Brushes.Transparent, BorderThickness = new Thickness(0),
                Cursor = new Cursor(StandardCursorType.Hand), Tag = url
            };
            button.Template = new FuncControlTemplate<Button>((owner, _) =>
            {
                var root = new Border
                {
                    Name = "AboutLinkRoot", Background = surface, BorderBrush = hairline, BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(UiTokens.ControlRadius), Padding = owner.Padding,
                    Child = new ContentPresenter
                    {
                        Content = owner.Content, HorizontalContentAlignment = HorizontalAlignment.Stretch,
                        VerticalContentAlignment = VerticalAlignment.Center
                    }
                };
                owner.PointerEntered += (_, _) => root.Background = softHover;
                owner.PointerExited += (_, _) => root.Background = surface;
                owner.GotFocus += (_, _) => root.BorderBrush = accent;
                owner.LostFocus += (_, _) => root.BorderBrush = hairline;
                return root;
            });
            button.Click += (_, _) => openLink(url);
            ToolTip.SetTip(button, url);
            AutomationProperties.SetName(button, $"{label}: {url}");
            return button;
        }

        Border InactiveSlot(string name, string labelKey, string iconData, bool filled)
        {
            var label = localize(labelKey);
            var soon = localize("ComingSoon");
            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), ColumnSpacing = 8 };
            var icon = filled ? AppIcons.MakeFilled(iconData, 14, iconInk) : AppIcons.Make(iconData, 14, iconInk, 1.6);
            icon.VerticalAlignment = VerticalAlignment.Center;
            grid.Children.Add(icon);
            var caption = Label(label, 12.5, muted);
            Grid.SetColumn(caption, 1); grid.Children.Add(caption);
            var tag = Label(soon, 10, muted);
            Grid.SetColumn(tag, 2); grid.Children.Add(tag);
            var slot = new Border
            {
                Name = name, Height = 34, Padding = new Thickness(10, 0), Background = Brushes.Transparent,
                BorderBrush = hairline, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(UiTokens.ControlRadius),
                Opacity = 0.68, Child = grid
            };
            AutomationProperties.SetName(slot, $"{label} — {soon}");
            return slot;
        }

        var links = new StackPanel
        {
            Spacing = 6, Margin = new Thickness(0, 13, 0, 0),
            Children =
            {
                ActiveLink("AboutWebsiteLink", "Website", "https://bartku.eu", AppIcons.Website, false),
                ActiveLink("AboutGithubLink", "GitHub", "https://github.bartku.eu", AppIcons.GitHub, true),
                InactiveSlot("AboutFacebookSlot", "Facebook", AppIcons.Facebook, true),
                InactiveSlot("AboutXSlot", "X", AppIcons.X, true)
            }
        };

        var creatorTop = new StackPanel { Spacing = 0 };
        var creatorHeading = Label(localize("Creator").ToUpperInvariant(), 11, muted, FontWeight.SemiBold);
        creatorHeading.Name = "AboutCreatorLabel";
        creatorTop.Children.Add(creatorHeading);
        var creatorName = Label("BARTKU.EU", 19, text, FontWeight.SemiBold);
        creatorName.Margin = new Thickness(0, 5, 0, 0);
        creatorTop.Children.Add(creatorName);
        creatorTop.Children.Add(links);

        var copyright = new Border
        {
            BorderBrush = hairline, BorderThickness = new Thickness(0, 1, 0, 0), Padding = new Thickness(0, 13, 0, 0),
            Margin = new Thickness(0, 13, 0, 0),
            Child = Label($"© {DateTime.Now.Year} BARTKU.EU", 11.5, muted)
        };

        var creatorGrid = new Grid { RowDefinitions = new RowDefinitions("*,Auto") };
        creatorGrid.Children.Add(creatorTop);
        Grid.SetRow(copyright, 1); creatorGrid.Children.Add(copyright);
        creatorPane = new Border { Name = "AboutCreatorPane", Child = creatorGrid };

        separator = new Border { Name = "AboutSeparator", Background = hairline };
        layout.Children.Add(appPane);
        layout.Children.Add(separator);
        layout.Children.Add(creatorPane);
        Content = new Border
        {
            Name = "AboutPanelRoot", Background = panel, BorderBrush = hairline, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(UiTokens.PanelRadius), ClipToBounds = true, Child = layout
        };
        ApplyLayout(false);
        SizeChanged += (_, _) =>
        {
            var stacked = Bounds.Width > 0 && Bounds.Width < StackThreshold;
            if (stacked != IsStacked) ApplyLayout(stacked);
        };
    }

    void ApplyLayout(bool stacked)
    {
        IsStacked = stacked;
        layout.ColumnDefinitions = new ColumnDefinitions(stacked ? "*" : "3*,1,2*");
        layout.RowDefinitions = new RowDefinitions(stacked ? "Auto,1,Auto" : "*");
        Grid.SetColumn(appPane, 0); Grid.SetRow(appPane, 0);
        Grid.SetColumn(separator, stacked ? 0 : 1); Grid.SetRow(separator, stacked ? 1 : 0);
        Grid.SetColumn(creatorPane, stacked ? 0 : 2); Grid.SetRow(creatorPane, stacked ? 2 : 0);
        appPane.Padding = stacked ? new Thickness(16) : new Thickness(24, 20);
        creatorPane.Padding = stacked ? new Thickness(16) : new Thickness(24, 20);
        logo.Width = stacked ? 48 : 56;
        logo.Height = stacked ? 48 : 56;
    }
}
