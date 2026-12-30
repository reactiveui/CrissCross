// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Extensions;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Extensions;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>ApplicationAccentColorManager</c>.</summary>
public sealed class ApplicationAccentColorManagerPropertyTests
{
    /// <summary>The number of generated cases that each replace the accent resources.</summary>
    private const int Cases = 40;

    /// <summary>The brightness added to a system glass color.</summary>
    private const float GlassBoost = 6F;

    /// <summary>The brightness step between shades of a dark theme.</summary>
    private const float DarkBrightnessStep = 15F;

    /// <summary>The saturation step between shades of a dark theme.</summary>
    private const float DarkSaturationStep = -12F;

    /// <summary>The brightness step between shades of a light theme.</summary>
    private const float LightBrightnessStep = -5F;

    /// <summary>The brightness above which text on the accent is dark.</summary>
    private const double BrightAccent = 80D;

    /// <summary>Verifies the shades are derived from the accent and published with their brushes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_DerivesTheShades()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(UiValues.AnyColor, Gen.Enum<ApplicationTheme>(), Gen.Bool, Gen.Int[0, 2], Drawn.Of).Sample(
                static (color, theme, glass, overload) =>
                {
                    switch (overload)
                    {
                        case 0:
                            {
                                ApplicationAccentColorManager.Apply(color);
                                theme = ApplicationTheme.Light;
                                glass = false;
                                break;
                            }

                        case 1:
                            {
                                ApplicationAccentColorManager.Apply(color, theme);
                                glass = false;
                                break;
                            }

                        default:
                            {
                                ApplicationAccentColorManager.Apply(color, theme, glass);
                                break;
                            }
                    }

                    var accent = glass ? color.UpdateBrightness(GlassBoost) : color;
                    var dark = theme == ApplicationTheme.Dark;
                    const int Second = 2;
                    const int Third = 3;
                    return Published(accent, Shade(accent, dark, 1), Shade(accent, dark, Second), Shade(accent, dark, Third));
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies four given colors are published as they are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_WithAllShades_PublishesThem()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(UiValues.AnyColor, UiValues.AnyColor, UiValues.AnyColor, UiValues.AnyColor, Drawn.Of).Sample(
                static (accent, primary, secondary, tertiary) =>
                {
                    ApplicationAccentColorManager.Apply(accent, primary, secondary, tertiary);
                    return Published(accent, primary, secondary, tertiary);
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }

    /// <summary>Checks the published colors, brushes and text colors.</summary>
    /// <param name="accent">The expected accent.</param>
    /// <param name="primary">The expected primary shade.</param>
    /// <param name="secondary">The expected secondary shade.</param>
    /// <param name="tertiary">The expected tertiary shade.</param>
    /// <returns>True when everything matches.</returns>
    private static bool Published(Color accent, Color primary, Color secondary, Color tertiary)
    {
        var resources = UiApplication.Current.Resources;
        var darkText = secondary.GetBrightness() > BrightAccent;
        return Colors(accent, primary, secondary, tertiary)
            && Cached(static () => ApplicationAccentColorManager.SystemAccentBrush, accent)
            && Cached(static () => ApplicationAccentColorManager.PrimaryAccentBrush, primary)
            && Cached(static () => ApplicationAccentColorManager.SecondaryAccentBrush, secondary)
            && Cached(static () => ApplicationAccentColorManager.TertiaryAccentBrush, tertiary)
            && ((SolidColorBrush)resources["AccentFillColorDefaultBrush"]).Color == secondary
            && ((SolidColorBrush)resources["AccentTextFillColorPrimaryBrush"]).Color == tertiary
            && ((Color)resources["TextOnAccentFillColorPrimary"]).R == (darkText ? byte.MinValue : byte.MaxValue);
    }

    /// <summary>Gets the model of a shade.</summary>
    /// <param name="accent">The accent.</param>
    /// <param name="dark">True for a dark theme.</param>
    /// <param name="step">Which shade, from one to three.</param>
    /// <returns>The shade.</returns>
    private static Color Shade(Color accent, bool dark, int step) => dark
        ? accent.Update(DarkBrightnessStep * step, DarkSaturationStep * step)
        : accent.UpdateBrightness(LightBrightnessStep * step);

    /// <summary>Checks the published colors.</summary>
    /// <param name="accent">The expected accent.</param>
    /// <param name="primary">The expected primary shade.</param>
    /// <param name="secondary">The expected secondary shade.</param>
    /// <param name="tertiary">The expected tertiary shade.</param>
    /// <returns>True when they match.</returns>
    private static bool Colors(Color accent, Color primary, Color secondary, Color tertiary) =>
        ApplicationAccentColorManager.SystemAccent == accent
            && ApplicationAccentColorManager.PrimaryAccent == primary
            && ApplicationAccentColorManager.SecondaryAccent == secondary
            && ApplicationAccentColorManager.TertiaryAccent == tertiary;

    /// <summary>Checks a brush is frozen, of the color and reused.</summary>
    /// <param name="brush">Reads the brush.</param>
    /// <param name="color">The expected color.</param>
    /// <returns>True when it is.</returns>
    private static bool Cached(Func<Brush> brush, Color color)
    {
        var first = (SolidColorBrush)brush();
        return first.Color == color && first.IsFrozen && ReferenceEquals(first, brush());
    }
}
