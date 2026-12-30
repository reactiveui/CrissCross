// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters;
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Gauges.Converters;
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <c>ColorToHexConverter</c> does.</summary>
public sealed partial class ColorToHexConverterPropertyTests
{
    /// <summary>A color is written as hex, with its opacity only when asked, and read back the same.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Hex_RoundTripsAColor() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ColorToHexConverter(),
            Gen.Select(UiValues.AnyColor, Gen.Bool, Drawn.Of),
            static (converter, input) =>
            {
                var (color, showAlpha) = input;
                converter.ShowAlpha = showAlpha;
                var expected = showAlpha
                    ? string.Create(CultureInfo.InvariantCulture, $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}")
                    : string.Create(CultureInfo.InvariantCulture, $"#{color.R:X2}{color.G:X2}{color.B:X2}");
                var text = converter.Convert(color, typeof(string), null!, string.Empty);
                var back = converter.ConvertBack(text, typeof(Color), null!, string.Empty);
                var opaque = Color.FromArgb(byte.MaxValue, color.R, color.G, color.B);
                return Equals(text, expected) && Equals(back, showAlpha ? color : opaque);
            })).IsTrue();

    // subject: ColorToHexConverter
    /// <summary>Text without opacity is read back as an opaque color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Hex_WithoutOpacity_IsOpaque() =>
        await Assert.That(static () => UiValues.AnyColor.Sample(
                static color =>
                {
                    var text = (string)ColorToHexConverter.ConvertNoAlpha(color);
                    return ColorToHexConverter.ConvertBackNoAlpha(text) is Color back
                        && back.A == byte.MaxValue && back.R == color.R && back.G == color.G && back.B == color.B;
                },
                iter: 25,
                threads: 1)).ThrowsNothing();
}
