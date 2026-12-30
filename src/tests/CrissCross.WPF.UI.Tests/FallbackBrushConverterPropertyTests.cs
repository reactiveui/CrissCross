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

/// <summary>Checks every value gives a brush.</summary>
public sealed class FallbackBrushConverterPropertyTests
{
    /// <summary>The generated kind that is neither a brush nor a color.</summary>
    private const int OtherKind = 2;

    /// <summary>Generates any color.</summary>
    private static readonly Gen<Color> AnyColor = Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Byte, Color.FromArgb);

    /// <summary>Verifies a brush is kept, a color is wrapped and anything else is red.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_AlwaysGivesABrush()
    {
        Gen.Select(AnyColor, Gen.Int[0, OtherKind], Drawn.Of).Sample(static (color, kind) =>
        {
            var converter = new FallbackBrushConverter();
            var brush = new SolidColorBrush(color);
            object value = kind switch { 0 => brush, 1 => color, _ => "other" };
            var result = (SolidColorBrush)converter.Convert(value, typeof(Brush), null!, CultureInfo.InvariantCulture);
            return (kind != 0 || ReferenceEquals(result, brush))
                && result.Color == (kind == OtherKind ? Colors.Red : color)
                && converter.ConvertBack(result, typeof(object), null, CultureInfo.InvariantCulture) == Binding.DoNothing;
        });

        await Task.CompletedTask;
    }
}
