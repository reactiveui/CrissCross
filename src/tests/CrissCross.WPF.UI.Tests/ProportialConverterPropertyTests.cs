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

/// <summary>Checks a value is scaled in proportion to the available size.</summary>
public sealed class ProportialConverterPropertyTests
{
    /// <summary>Verifies the result is the value times the size over the scale.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_ScalesInProportion()
    {
        Gen.Select(Gen.Double[-1e6, 1e6], Gen.Double[-1e6, 1e6], Gen.Double[0.001, 1e3], Drawn.Of).Sample(static (value, size, scale) =>
        {
            var converter = new ProportialConverter();
            return DoubleComparison.AreClose((double)converter.Convert([value, size, scale], typeof(double), null!, CultureInfo.InvariantCulture), value * (size / scale))
                && converter.ConvertBack(value, [], null!, CultureInfo.InvariantCulture)[0] == Binding.DoNothing;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a missing number gives zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_WithAValueThatIsNotANumber_GivesZero()
    {
        Gen.Int[0, 2].Sample(static missing =>
        {
            object[] values = [1D, 2D, 3D];
            values[missing] = "none";
            return new ProportialConverter().Convert(values, typeof(double), null!, CultureInfo.InvariantCulture) is 0D;
        });

        await Task.CompletedTask;
    }
}
