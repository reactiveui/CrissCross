// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using CsCheck;
using Color = System.Windows.Media.Color;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Converters;
#else
using CrissCross.WPF.UI.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks a brush gives its color and anything else falls back to red.</summary>
public sealed class BrushToColorConverterPropertyTests
{
    /// <summary>Generates any color.</summary>
    private static readonly Gen<Color> AnyColor = Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Byte, Color.FromArgb);

    /// <summary>Verifies brushes and colors give their color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_GivesTheColorOfABrushOrColor()
    {
        Gen.Select(AnyColor, Gen.Bool, Drawn.Of).Sample(static (color, asBrush) =>
        {
            var converter = new BrushToColorConverter();
            object value = asBrush ? new SolidColorBrush(color) : color;
            return (Color)converter.Convert(value, typeof(Color), null!, CultureInfo.InvariantCulture) == color
                && converter.ConvertBack(color, typeof(object), null!, CultureInfo.InvariantCulture) == Binding.DoNothing;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies any other value gives red.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_WithAnyOtherValue_GivesRed()
    {
        Gen.String.Sample(static text =>
            (Color)new BrushToColorConverter().Convert(text, typeof(Color), null!, CultureInfo.InvariantCulture) == Colors.Red);

        await Task.CompletedTask;
    }
}
