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

/// <summary>Checks the dial background starts from the chosen color.</summary>
public sealed class BackgroundColorConverterPropertyTests
{
    /// <summary>Generates any color.</summary>
    private static readonly Gen<Color> AnyColor = Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Byte, Color.FromArgb);

    /// <summary>Verifies the first stop takes the brush color, or is transparent without one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_UsesTheBrushColor()
    {
        Gen.Select(AnyColor, Gen.Bool, Drawn.Of).Sample(static (color, missing) =>
        {
            var converter = new BackgroundColorConverter();
            object? value = missing ? null : new SolidColorBrush(color);
            var brush = (RadialGradientBrush)converter.Convert(value!, typeof(Brush), null!, CultureInfo.InvariantCulture);
            return brush.GradientStops.Count == 2
                && brush.GradientStops[0].Color == (missing ? Colors.Transparent : color)
                && ReferenceEquals(converter.ConvertBack(brush, typeof(object), null!, CultureInfo.InvariantCulture), brush);
        });

        await Task.CompletedTask;
    }
}
