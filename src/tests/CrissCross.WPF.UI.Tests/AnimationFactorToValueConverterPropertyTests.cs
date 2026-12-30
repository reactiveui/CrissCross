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

/// <summary>Checks the animation value is the size times the factor.</summary>
public sealed class AnimationFactorToValueConverterPropertyTests
{
    /// <summary>Verifies the factor scales the size and "negative" flips the sign.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_ScalesTheSizeByTheFactor()
    {
        Gen.Select(Gen.Double[-1e6, 1e6], Gen.Double[-1e6, 1e6], Gen.Bool, Drawn.Of).Sample(static (size, factor, negative) =>
        {
            var result = new AnimationFactorToValueConverter().Convert([size, factor], typeof(double), negative ? "negative" : null!, CultureInfo.InvariantCulture);
            return DoubleComparison.AreClose((double)result, (negative ? -factor : factor) * size);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies anything that is not two numbers gives zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_WithAValueThatIsNotANumber_GivesZero()
    {
        Gen.Select(Gen.Double[-1e6, 1e6], Gen.String, Gen.Bool, Drawn.Of).Sample(static (number, text, first) =>
        {
            object[] values = first ? [text, number] : [number, text];
            var converter = new AnimationFactorToValueConverter();
            return (double)converter.Convert(values, typeof(double), null!, CultureInfo.InvariantCulture) == 0D
                && converter.ConvertBack(number, [], null!, CultureInfo.InvariantCulture)[0] == Binding.DoNothing;
        });

        await Task.CompletedTask;
    }
}
