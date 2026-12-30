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

/// <summary>Checks a size is divided by the parameter.</summary>
public sealed class DividedSizeConverterPropertyTests
{
    /// <summary>Verifies the result is the size divided by the parameter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_DividesBySizeParameter()
    {
        Gen.Select(Gen.Double[-1e6, 1e6], Gen.Double[0.001, 1e3], Drawn.Of).Sample(static (size, divisor) =>
        {
            var converter = new DividedSizeConverter();
            return DoubleComparison.AreClose((double)converter.Convert(size, typeof(double), divisor, CultureInfo.InvariantCulture), size / divisor)
                && converter.ConvertBack(size, typeof(double), divisor, CultureInfo.InvariantCulture) == Binding.DoNothing;
        });

        await Task.CompletedTask;
    }
}
