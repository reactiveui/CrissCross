// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Data;
using CsCheck;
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

/// <summary>Checks the ring thickness follows the height.</summary>
public sealed class ProgressThicknessConverterPropertyTests
{
    /// <summary>The height over the ring thickness.</summary>
    private const double HeightDivisor = 8D;

    /// <summary>The thickness used without a height.</summary>
    private const double DefaultThickness = 12D;

    /// <summary>Verifies a usable height gives an eighth of itself and anything else gives the default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_GivesAnEighthOfTheHeight()
    {
        // An element with an automatic height reports NaN.
        var heights = Gen.OneOf(
            Gen.Double[-1e6, 1e6],
            Gen.Const(0D),
            Gen.Const(double.NaN),
            Gen.Const(double.PositiveInfinity),
            Gen.Const(double.NegativeInfinity),
            Gen.Const(double.MaxValue),
            Gen.Const(double.MinValue));
        Gen.Select(heights, Gen.String, Drawn.Of).Sample(static (height, text) =>
        {
            var converter = new ProgressThicknessConverter();
            var usable = height >= 0D && height <= double.MaxValue;
            var expected = usable ? height / HeightDivisor : DefaultThickness;
            var actual = (double)converter.Convert(height, typeof(double), null!, CultureInfo.InvariantCulture);
            return DoubleComparison.AreClose(actual, expected)
                && DoubleComparison.AreClose((double)converter.Convert(text, typeof(double), null!, CultureInfo.InvariantCulture), DefaultThickness)
                && converter.ConvertBack(height, typeof(double), null!, CultureInfo.InvariantCulture) == Binding.DoNothing;
        });

        await Task.CompletedTask;
    }
}
