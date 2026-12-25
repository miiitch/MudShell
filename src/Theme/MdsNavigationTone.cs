namespace MudShell.Theme;

/// <summary>Colour tone of the navigation rail.</summary>
public enum MdsNavigationTone
{
    /// <summary>The rail follows the theme palette in both modes.</summary>
    Theme,

    /// <summary>
    /// The rail is dark in light mode too (palette background only). Dark mode is unchanged. The colours can be
    /// overridden with the <c>--mbx-rail-*</c> CSS custom properties.
    /// </summary>
    Dark,
}
