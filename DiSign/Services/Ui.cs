using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Storage;

namespace DiSign.Services;

public static class Ui
{
    public const string DarkModeKey = "disign_dark_mode";

    public static bool IsDark =>Preferences.Default.Get(DarkModeKey, false);

    public static Color Blue =>
        Color.FromArgb("#1E62D0");

    public static Color Yellow =>
        Color.FromArgb("#F5C518");

    public static Color Ink =>
        IsDark ? Color.FromArgb("#F2F5FA") : Color.FromArgb("#17233B");

    public static Color Muted =>
        IsDark ? Color.FromArgb("#B3BDCE") : Color.FromArgb("#6B7280");

    public static Color Background =>
        IsDark ? Color.FromArgb("#101827") : Color.FromArgb("#F7F9FD");

    public static Color Surface =>
        IsDark ? Color.FromArgb("#1B2638") : Colors.White;

    public static Color Line =>
        IsDark ? Color.FromArgb("#344155") : Color.FromArgb("#E3E8F0");

    public static Color PaleYellow =>
        IsDark ? Color.FromArgb("#39331F") : Color.FromArgb("#FFF7D6");

    public static Color SelectedTab =>
        IsDark ? Color.FromArgb("#243A5A") : Color.FromArgb("#EAF1FF");

    public static VerticalStackLayout PageStack(double padding = 20)
    {
        return new VerticalStackLayout
        {
            Padding = new Thickness(padding),
            Spacing = 14
        };
    }

    public static Label Heading(string text, double size = 28)
    {
        return new Label
        {
            Text = text,
            FontSize = size,
            FontAttributes = FontAttributes.Bold,
            TextColor = Ink
        };
    }

    public static Label Subheading(string text)
    {
        return new Label
        {
            Text = text,
            FontSize = 14,
            TextColor = Muted,
            LineBreakMode = LineBreakMode.WordWrap
        };
    }

    public static Label Body(string text)
    {
        return new Label
        {
            Text = text,
            FontSize = 15,
            TextColor = Ink,
            LineBreakMode = LineBreakMode.WordWrap
        };
    }

    public static Entry TextEntry(
        string placeholder,
        bool password = false)
    {
        return new Entry
        {
            Placeholder = placeholder,
            IsPassword = password,
            TextColor = Ink,
            PlaceholderColor = Muted,
            BackgroundColor = Colors.Transparent,
            HeightRequest = 50
        };
    }

    public static Border InputBorder(View view)
    {
        return new Border
        {
            Content = view,
            Stroke = Line,
            StrokeThickness = 1,
            BackgroundColor = Surface,
            Padding = new Thickness(12, 0),
            StrokeShape = new RoundRectangle
            {
                CornerRadius = 16
            }
        };
    }

    public static Border PasswordField(Entry entry)
    {
        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            }
        };

        var eyeButton = new Button
        {
            Text = "👁",
            FontSize = 20,
            WidthRequest = 48,
            HeightRequest = 48,
            BackgroundColor = Colors.Transparent,
            TextColor = Blue,
            Padding = 0
        };

        eyeButton.Clicked += (_, _) =>
        {
            entry.IsPassword = !entry.IsPassword;
        };

        grid.Add(entry, 0, 0);

        grid.Add(eyeButton, 1, 0);

        return new Border
        {
            Content = grid,
            Stroke = Line,
            StrokeThickness = 1,
            BackgroundColor = Surface,
            Padding = new Thickness(12, 0, 4, 0),
            StrokeShape = new RoundRectangle
            {
                CornerRadius = 16
            }
        };
    }

    public static Button PrimaryButton(
        string text,
        EventHandler clicked)
    {
        var button = new Button
        {
            Text = text,
            BackgroundColor = Blue,
            TextColor = Colors.White,
            FontAttributes = FontAttributes.Bold,
            FontSize = 15,
            HeightRequest = 52,
            CornerRadius = 24
        };

        button.Clicked += clicked;

        return button;
    }

    public static Button OutlineButton(
        string text,
        EventHandler clicked)
    {
        var button = new Button
        {
            Text = text,
            BackgroundColor = Surface,
            TextColor = Blue,
            BorderColor = Blue,
            BorderWidth = 1,
            FontAttributes = FontAttributes.Bold,
            HeightRequest = 50,
            CornerRadius = 24
        };

        button.Clicked += clicked;

        return button;
    }

    public static Border Card(
        View content,
        double padding = 16)
    {
        return new Border
        {
            Content = content,
            Padding = padding,
            BackgroundColor = Surface,
            Stroke = Line,
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle
            {
                CornerRadius = 18
            }
        };
    }
}