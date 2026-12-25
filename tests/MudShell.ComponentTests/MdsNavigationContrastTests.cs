using System.Globalization;
using System.Text.RegularExpressions;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor.Services;
using MudShell.Components.AppShell;
using MudShell.Theme;
using Xunit;

namespace MudShell.ComponentTests;

/// <summary>The dark rail and the solid active entry are opt-in: the shell only carries their class when asked.</summary>
public class MdsNavigationContrastTests
{
    private static TestContext NewContext()
    {
        var context = new TestContext();
        context.Services.AddMudServices();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        return context;
    }

    private static string ShellCss()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "MudShell.slnx")))
            directory = directory.Parent;

        Assert.NotNull(directory);
        return File.ReadAllText(Path.Combine(directory.FullName, "src", "Components", "AppShell", "MdsAppShell.razor.css"));
    }

    [Fact]
    public void Shell_Should_NotCarryNavigationClasses_When_ParametersAreDefault()
    {
        using var context = NewContext();

        var classes = context.RenderComponent<MdsAppShell>().Find("[data-testid='shell-mode']").ClassList;

        Assert.DoesNotContain("mbx-nav-dark", classes);
        Assert.DoesNotContain("mbx-nav-solid", classes);
    }

    [Fact]
    public void Shell_Should_CarryDarkClass_When_NavigationToneIsDark()
    {
        using var context = NewContext();

        var rendered = context.RenderComponent<MdsAppShell>(p => p.Add(c => c.NavigationTone, MdsNavigationTone.Dark));

        var classes = rendered.Find("[data-testid='shell-mode']").ClassList;
        Assert.Contains("mbx-nav-dark", classes);
        Assert.DoesNotContain("mbx-nav-solid", classes);
    }

    [Fact]
    public void Shell_Should_CarrySolidClass_When_ActiveNavEmphasisIsSolid()
    {
        using var context = NewContext();

        var rendered = context.RenderComponent<MdsAppShell>(p => p.Add(c => c.ActiveNavEmphasis, MdsNavEmphasis.Solid));

        var classes = rendered.Find("[data-testid='shell-mode']").ClassList;
        Assert.Contains("mbx-nav-solid", classes);
        Assert.DoesNotContain("mbx-nav-dark", classes);
    }

    [Fact]
    public void ShellCss_Should_ScopeEveryNewRule_ToItsOptInClass()
    {
        var css = Regex.Replace(ShellCss(), @"/\*.*?\*/", "", RegexOptions.Singleline);

        foreach (Match rule in Regex.Matches(css, @"([^{}]+)\{([^{}]*)\}"))
        {
            var selector = rule.Groups[1].Value;
            // The mobile reset only names the rail class, never its colours.
            if (rule.Groups[2].Value.Contains("--mbx-rail-"))
                Assert.Contains(".mbx-nav-dark.mbx-light.mbx-mode-palette", selector);
            if (rule.Groups[2].Value.Contains("--mbx-nav-solid-fg"))
                Assert.Contains(".mbx-nav-solid", selector);
        }
    }

    [Theory]
    [InlineData("--mbx-rail-text", 4.5)]
    [InlineData("--mbx-rail-text-secondary", 4.5)]
    [InlineData("--mbx-rail-interactive", 4.5)]
    public void DarkRail_Should_KeepForegroundReadable(string token, double minimum)
    {
        var css = ShellCss();

        Assert.True(Contrast(Fallback(css, token), Fallback(css, "--mbx-rail-bg")) >= minimum);
    }

    [Fact]
    public void DarkRail_Should_KeepSolidTextReadable_OnItsAccent()
    {
        Assert.True(Contrast("#0B0F18", Fallback(ShellCss(), "--mbx-rail-interactive")) >= 4.5);
    }

    private static string Fallback(string css, string token)
    {
        var match = Regex.Match(css, $@"var\({Regex.Escape(token)}, (#[0-9A-Fa-f]{{6}})\)");
        Assert.True(match.Success, $"No fallback found for {token}.");
        return match.Groups[1].Value;
    }

    private static double Contrast(string first, string second)
    {
        var (a, b) = (Luminance(first), Luminance(second));
        return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);
    }

    private static double Luminance(string hex)
    {
        double Channel(int start)
        {
            var value = int.Parse(hex.AsSpan(start, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;
            return value <= 0.03928 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }

        return 0.2126 * Channel(1) + 0.7152 * Channel(3) + 0.0722 * Channel(5);
    }
}
