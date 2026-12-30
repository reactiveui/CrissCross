// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Appearance;
#else
namespace CrissCross.WPF.UI.Appearance;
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
    /// <summary>The cached system accent brush.</summary>
    private static SolidColorBrush? _systemAccentBrush;

    /// <summary>The cached primary accent brush.</summary>
    private static SolidColorBrush? _primaryAccentBrush;

    /// <summary>The cached secondary accent brush.</summary>
    private static SolidColorBrush? _secondaryAccentBrush;

    /// <summary>The cached tertiary accent brush.</summary>
    private static SolidColorBrush? _tertiaryAccentBrush;

    /// <summary>Gets the app's base accent color, or transparent if the resource is not a color.</summary>
    public static Color SystemAccent
    {
        get
        {
            var resource = UiApplication.Current.Resources["SystemAccentColor"];

            return ColorOrTransparent(resource);
        }
    }

    /// <summary>Gets a brush for the app's base accent color.</summary>
    /// <remarks>The frozen brush is shared until its color changes. Clone it before modifying it.</remarks>
    public static Brush SystemAccentBrush => GetAccentBrush(SystemAccent, ref _systemAccentBrush);

    /// <summary>Gets the primary accent color, or transparent if the resource is not a color.</summary>
    public static Color PrimaryAccent
    {
        get
        {
            var resource = UiApplication.Current.Resources["SystemAccentColorPrimary"];

            return ColorOrTransparent(resource);
        }
    }

    /// <summary>Gets a brush for the primary accent color.</summary>
    /// <remarks>The frozen brush is shared until its color changes. Clone it before modifying it.</remarks>
    public static Brush PrimaryAccentBrush => GetAccentBrush(PrimaryAccent, ref _primaryAccentBrush);

    /// <summary>Gets the secondary accent color, or transparent if the resource is not a color.</summary>
    public static Color SecondaryAccent
    {
        get
        {
            var resource = UiApplication.Current.Resources["SystemAccentColorSecondary"];

            return ColorOrTransparent(resource);
        }
    }

    /// <summary>Gets a brush for the secondary accent color.</summary>
    /// <remarks>The frozen brush is shared until its color changes. Clone it before modifying it.</remarks>
    public static Brush SecondaryAccentBrush => GetAccentBrush(SecondaryAccent, ref _secondaryAccentBrush);

    /// <summary>Gets the tertiary accent color, or transparent if the resource is not a color.</summary>
    public static Color TertiaryAccent
    {
        get
        {
            var resource = UiApplication.Current.Resources["SystemAccentColorTertiary"];

            return ColorOrTransparent(resource);
        }
    }

    /// <summary>Gets a brush for the tertiary accent color.</summary>
    /// <remarks>The frozen brush is shared until its color changes. Clone it before modifying it.</remarks>
    public static Brush TertiaryAccentBrush => GetAccentBrush(TertiaryAccent, ref _tertiaryAccentBrush);

    /// <summary>Reads the active color used by the Windows Desktop Window Manager.</summary>
    /// <returns>The Windows colorization color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Color GetColorizationColor() => UnsafeNativeMethods.GetDwmColor();

    /// <summary>Reads an accent color resource.</summary>
    /// <param name="resource">The resource, or null when it is not defined.</param>
    /// <returns>The color, or transparent when the resource is not a color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Color ColorOrTransparent(object? resource) => resource is Color color ? color : Colors.Transparent;

    /// <summary>Reuses a frozen brush while its accent color remains unchanged.</summary>
    /// <param name="color">The accent color to capture.</param>
    /// <param name="cachedBrush">The most recent snapshot for this accent.</param>
    /// <returns>A frozen snapshot that can safely be shared across callers and threads.</returns>
    private static SolidColorBrush GetAccentBrush(Color color, ref SolidColorBrush? cachedBrush)
    {
        var snapshot = Volatile.Read(ref cachedBrush);
        if (snapshot is not null && snapshot.Color == color)
        {
            return snapshot;
        }

        var brush = new SolidColorBrush(color);
        brush.Freeze();
        _ = Interlocked.Exchange(ref cachedBrush, brush);
        return brush;
    }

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
#if DEBUG
        System.Diagnostics.Debug.WriteLine($"INFO | SystemAccentColor: {systemAccent}", AccentDebugCategory);
        System.Diagnostics.Debug.WriteLine(
            $"INFO | SystemAccentColorPrimary: {primaryAccent}",
            AccentDebugCategory);
        System.Diagnostics.Debug.WriteLine(
            $"INFO | SystemAccentColorSecondary: {secondaryAccent}",
            AccentDebugCategory);
        System.Diagnostics.Debug.WriteLine(
            $"INFO | SystemAccentColorTertiary: {tertiaryAccent}",
            AccentDebugCategory);
#endif

#if DEBUG
        System.Diagnostics.Debug.WriteLine(
            $"INFO | Text on accent is {(secondaryAccent.GetBrightness() > BackgroundBrightnessThresholdValue ? "DARK" : "LIGHT")}",
            AccentDebugCategory);
#endif
        WriteAccentResources(systemAccent, primaryAccent, secondaryAccent, tertiaryAccent);
    }
}
