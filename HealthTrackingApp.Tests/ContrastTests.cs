using System.Globalization;
using System.Xml.Linq;

namespace HealthTrackingApp.Tests;

/// <summary>
/// Reads Colors.xaml and checks that the text can be read on its background.
/// WCAG 2 level AA asks for a ratio of at least 4.5:1 for normal text.
/// </summary>
public class ContrastTests
{
    private const double MinimumRatio = 4.5;

    private static readonly Dictionary<string, string> Palette = LoadPalette();

    [Theory]
    [InlineData("TextPrimary", "PageBackground")]
    [InlineData("TextPrimary", "Surface")]
    [InlineData("TextPrimary", "PrimaryContainer")]
    [InlineData("TextPrimary", "WaterContainer")]
    [InlineData("TextPrimary", "SleepContainer")]
    [InlineData("TextPrimary", "HeartContainer")]
    [InlineData("TextSecondary", "PageBackground")]
    [InlineData("TextSecondary", "Surface")]
    [InlineData("TextSecondary", "PrimaryContainer")]
    [InlineData("TextSecondary", "WaterContainer")]
    [InlineData("TextSecondary", "SleepContainer")]
    [InlineData("TextSecondary", "HeartContainer")]
    [InlineData("OnPrimary", "Primary")]
    [InlineData("Primary", "Surface")]
    [InlineData("Primary", "PrimaryContainer")]
    [InlineData("Water", "WaterContainer")]
    [InlineData("Sleep", "SleepContainer")]
    [InlineData("Heart", "HeartContainer")]
    [InlineData("Error", "PageBackground")]
    [InlineData("Error", "Surface")]
    public void Text_IsReadable_InLightAndDarkMode(string text, string background)
    {
        double light = ContrastRatio(Palette[text], Palette[background]);
        double dark = ContrastRatio(Palette[$"{text}Dark"], Palette[$"{background}Dark"]);

        Assert.True(light >= MinimumRatio, $"{text} on {background} is {light:0.00}:1 in light mode.");
        Assert.True(dark >= MinimumRatio, $"{text} on {background} is {dark:0.00}:1 in dark mode.");
    }

    private static Dictionary<string, string> LoadPalette()
    {
        XNamespace x = "http://schemas.microsoft.com/winfx/2009/xaml";
        string path = Path.Combine(AppContext.BaseDirectory, "Colors.xaml");

        return XDocument.Load(path)
            .Descendants()
            .Where(element => element.Name.LocalName == "Color")
            .ToDictionary(element => element.Attribute(x + "Key")!.Value, element => element.Value);
    }

    private static double ContrastRatio(string first, string second)
    {
        double firstLuminance = Luminance(first);
        double secondLuminance = Luminance(second);
        double lighter = Math.Max(firstLuminance, secondLuminance);
        double darker = Math.Min(firstLuminance, secondLuminance);

        return (lighter + 0.05) / (darker + 0.05);
    }

    private static double Luminance(string hexColour) =>
        (0.2126 * Channel(hexColour, 1)) + (0.7152 * Channel(hexColour, 3)) + (0.0722 * Channel(hexColour, 5));

    private static double Channel(string hexColour, int start)
    {
        double value = int.Parse(
            hexColour.AsSpan(start, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;

        return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
    }
}