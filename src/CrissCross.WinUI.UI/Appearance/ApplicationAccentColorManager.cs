// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Windows.UI.ViewManagement;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Extensions;
#else
using CrissCross.WinUI.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Appearance;
#else
namespace CrissCross.WinUI.UI.Appearance;
#endif

/// <summary>Changes the app's accent colors by updating the dynamic resources that controls use.</summary>
/// <example>
/// <code lang="csharp">
/// ApplicationAccentColorManager.Apply(
///     Color.FromArgb(0xFF, 0xEE, 0x00, 0xBB),
///     ApplicationTheme.Dark,
///     false
/// );
/// </code>
/// <code lang="csharp">
/// ApplicationAccentColorManager.Apply(
///     ApplicationAccentColorManager.GetColorizationColor(),
///     ApplicationTheme.Dark,
///     false
/// );
/// </code>
/// </example>
public static partial class ApplicationAccentColorManager
{
    /// <summary>The values that change.</summary>
    private static ApplicationAccentColorManagerState _state;

    /// <summary>Gets the app's base accent color, or transparent if the resource is not a color.</summary>
    public static Color SystemAccent
    {
        get
        {
            var resource = UiApplication.Current.Resources["SystemAccentColor"];

            return resource is Color color ? color : Colors.Transparent;
        }
    }

    /// <summary>Gets a brush for the system accent color.</summary>
    /// <remarks>The brush is shared until its color changes. Do not modify it.</remarks>
    public static Brush SystemAccentBrush
    {
        get
        {
            var brush = GetAccentBrush(SystemAccent, _state.SystemAccentBrush);
            _state = _state with { SystemAccentBrush = brush };
            return brush;
        }
    }

    /// <summary>Gets the primary accent color, or transparent if the resource is not a color.</summary>
    public static Color PrimaryAccent
    {
        get
        {
            var resource = UiApplication.Current.Resources["SystemAccentColorPrimary"];

            return resource is Color color ? color : Colors.Transparent;
        }
    }

    /// <summary>Gets a brush for the primary accent color.</summary>
    /// <remarks>The brush is shared until its color changes. Do not modify it.</remarks>
    public static Brush PrimaryAccentBrush
    {
        get
        {
            var brush = GetAccentBrush(PrimaryAccent, _state.PrimaryAccentBrush);
            _state = _state with { PrimaryAccentBrush = brush };
            return brush;
        }
    }

    /// <summary>Gets the secondary accent color, or transparent if the resource is not a color.</summary>
    public static Color SecondaryAccent
    {
        get
        {
            var resource = UiApplication.Current.Resources["SystemAccentColorSecondary"];

            return resource is Color color ? color : Colors.Transparent;
        }
    }

    /// <summary>Gets a brush for the secondary accent color.</summary>
    /// <remarks>The brush is shared until its color changes. Do not modify it.</remarks>
    public static Brush SecondaryAccentBrush
    {
        get
        {
            var brush = GetAccentBrush(SecondaryAccent, _state.SecondaryAccentBrush);
            _state = _state with { SecondaryAccentBrush = brush };
            return brush;
        }
    }

    /// <summary>Gets the tertiary accent color, or transparent if the resource is not a color.</summary>
    public static Color TertiaryAccent
    {
        get
        {
            var resource = UiApplication.Current.Resources["SystemAccentColorTertiary"];

            return resource is Color color ? color : Colors.Transparent;
        }
    }

    /// <summary>Gets a brush for the tertiary accent color.</summary>
    /// <remarks>The brush is shared until its color changes. Do not modify it.</remarks>
    public static Brush TertiaryAccentBrush
    {
        get
        {
            var brush = GetAccentBrush(TertiaryAccent, _state.TertiaryAccentBrush);
            _state = _state with { TertiaryAccentBrush = brush };
            return brush;
        }
    }

    /// <summary>Reads the Windows accent color.</summary>
    /// <returns>The accent color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Color GetColorizationColor() => new UISettings().GetColorValue(UIColorType.Accent);

    /// <summary>Reuses a brush while its color stays the same.</summary>
    /// <param name="color">The color the brush must have.</param>
    /// <param name="cachedBrush">The brush made last time, if any.</param>
    /// <returns>The cached brush, or a new one.</returns>
    private static SolidColorBrush GetAccentBrush(Color color, SolidColorBrush? cachedBrush) =>
        cachedBrush?.Color == color ? cachedBrush : new(color);

    /// <summary>Writes the accent resources and chooses light or dark text for accent backgrounds.</summary>
    /// <param name="systemAccent">The base shade, also used behind selected text.</param>
    /// <param name="primaryAccent">The color stored as the first accent shade.</param>
    /// <param name="secondaryAccent">The fill shade whose brightness determines the text colors.</param>
    /// <param name="tertiaryAccent">The shade used for accent text brushes.</param>
    private static void UpdateColorResources(
        Color systemAccent,
        Color primaryAccent,
        Color secondaryAccent,
        Color tertiaryAccent)
    {
        WriteAccentResources(systemAccent, primaryAccent, secondaryAccent, tertiaryAccent);

        AccentThemeWriter.Write(UiApplication.Current.Resources);
        ApplicationThemeManager.RefreshWindows();
    }
}
