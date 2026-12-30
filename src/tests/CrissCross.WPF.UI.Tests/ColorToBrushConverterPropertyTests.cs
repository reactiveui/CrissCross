// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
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

/// <summary>Checks colors and brushes round trip.</summary>
public sealed class ColorToBrushConverterPropertyTests
{
    /// <summary>Generates any color.</summary>
    private static readonly Gen<Color> AnyColor = Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Byte, Color.FromArgb);

    /// <summary>Verifies converting to a brush and back gives the same color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertBack_ReversesConvert()
    {
        AnyColor.Sample(static color =>
        {
            var converter = new ColorToBrushConverter();
            var brush = converter.Convert(color, typeof(SolidColorBrush), null!, CultureInfo.InvariantCulture);
            return (Color)converter.ConvertBack(brush, typeof(Color), null!, CultureInfo.InvariantCulture) == color;
        });

        await Task.CompletedTask;
    }
}
