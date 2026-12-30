// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Converters;
using CsCheck;
using Color = System.Windows.Media.Color;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Converters;
using CsCheck;
using Color = System.Windows.Media.Color;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks colors and hexadecimal text convert both ways.</summary>
public sealed class ColorToHexConverterPropertyTests
{
    /// <summary>The length of <c>#RRGGBB</c>.</summary>
    private const int OpaqueTextLength = 7;

    /// <summary>Generates any color.</summary>
    private static readonly Gen<Color> AnyColor = Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Byte, Color.FromArgb);

    /// <summary>Verifies with alpha, a color survives a round trip.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertBack_WithAlpha_ReversesConvert()
    {
        AnyColor.Sample(static color =>
        {
            var converter = new ColorToHexConverter();
            var text = converter.Convert(color, typeof(string), null!, CultureInfo.InvariantCulture);
            return (Color)converter.ConvertBack(text, typeof(Color), null!, CultureInfo.InvariantCulture) == color;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies without alpha, the color comes back opaque.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertBack_WithoutAlpha_ReversesConvertAsAnOpaqueColor()
    {
        AnyColor.Sample(static color =>
        {
            var converter = new ColorToHexConverter { ShowAlpha = false };
            var text = (string)converter.Convert(color, typeof(string), null!, CultureInfo.InvariantCulture);
            var back = (Color)converter.ConvertBack(text, typeof(Color), null!, CultureInfo.InvariantCulture);
            return text.Length == OpaqueTextLength && back == Color.FromRgb(color.R, color.G, color.B);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies typed text of any length never throws.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertBack_WithAnyText_GivesAColorOrNothing()
    {
        Gen.Select(Gen.String, Gen.Bool, Drawn.Of).Sample(static (text, showAlpha) =>
        {
            var converter = new ColorToHexConverter { ShowAlpha = showAlpha };
            var result = converter.ConvertBack(text, typeof(Color), null!, CultureInfo.InvariantCulture);
            return result is Color || result == DependencyProperty.UnsetValue;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a missing value gives nothing, and each change of the alpha setting is reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAlpha_ReportsEveryChange()
    {
        Gen.Bool.Array[0, 10].Sample(static settings =>
        {
            var converter = new ColorToHexConverter();
            var changes = 0;
            converter.OnShowAlphaChange += (_, _) => changes++;
            var expected = 0;
            var current = true;
            foreach (var setting in settings)
            {
                expected += setting == current ? 0 : 1;
                current = setting;
                converter.ShowAlpha = setting;
            }

            return changes == expected
                && converter.Convert(null!, typeof(string), null!, CultureInfo.InvariantCulture) == DependencyProperty.UnsetValue
                && converter.ConvertBack(null!, typeof(Color), null!, CultureInfo.InvariantCulture) == DependencyProperty.UnsetValue;
        });

        await Task.CompletedTask;
    }
}
