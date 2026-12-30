// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Media;
using CsCheck;
using Color = System.Windows.Media.Color;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Gauges.Converters;
#else
using CrissCross.WPF.UI.Controls.Gauges.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks a color gives a brush.</summary>
public sealed class ColorToSolidColorBrushConverterPropertyTests
{
    /// <summary>Generates any color.</summary>
    private static readonly Gen<Color> AnyColor = Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Byte, Color.FromArgb);

    /// <summary>Verifies the brush has the color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_GivesABrushOfTheColor()
    {
        AnyColor.Sample(static color =>
        {
            var converter = new ColorToSolidColorBrushConverter();
            var brush = (SolidColorBrush)converter.Convert(color, typeof(Brush), null!, CultureInfo.InvariantCulture);
            return brush.Color == color && ReferenceEquals(converter.ConvertBack(brush, typeof(Color), null!, CultureInfo.InvariantCulture), brush);
        });

        await Task.CompletedTask;
    }
}
