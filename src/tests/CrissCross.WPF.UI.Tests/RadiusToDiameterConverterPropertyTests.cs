// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;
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

/// <summary>Checks a radius gives its diameter.</summary>
public sealed class RadiusToDiameterConverterPropertyTests
{
    /// <summary>The diameter over the radius.</summary>
    private const double DiametersPerRadius = 2D;

    /// <summary>Verifies the diameter is twice the radius.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_DoublesTheRadius()
    {
        Gen.Double[-1e6, 1e6].Sample(static radius =>
        {
            var converter = new RadiusToDiameterConverter();
            return DoubleComparison.AreClose((double)converter.Convert(radius, typeof(double), null!, CultureInfo.InvariantCulture), radius * DiametersPerRadius)
                && DoubleComparison.AreClose((double)converter.ConvertBack(radius, typeof(double), null!, CultureInfo.InvariantCulture), radius);
        });

        await Task.CompletedTask;
    }
}
