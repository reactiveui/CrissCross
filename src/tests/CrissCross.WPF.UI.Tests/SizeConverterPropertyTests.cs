// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using CsCheck;
using Size = System.Windows.Size;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Gauges.Converters;
using SizeConverter = CrissCross.Reactive.WPF.UI.Controls.Gauges.Converters.SizeConverter;
#else
using CrissCross.WPF.UI.Controls.Gauges.Converters;
using SizeConverter = CrissCross.WPF.UI.Controls.Gauges.Converters.SizeConverter;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks one side of a size is picked.</summary>
public sealed class SizeConverterPropertyTests
{
    /// <summary>Verifies the named side is returned and other names give zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_PicksTheNamedSide()
    {
        Gen.Select(Gen.Double[0, 1e4], Gen.Double[0, 1e4], Drawn.Of).Sample(static (width, height) =>
        {
            var converter = new SizeConverter();
            var size = new Size(width, height);
            return DoubleComparison.AreClose((double)converter.Convert(size, typeof(double), "Width", CultureInfo.InvariantCulture), width)
                && DoubleComparison.AreClose((double)converter.Convert(size, typeof(double), "Height", CultureInfo.InvariantCulture), height)
                && converter.Convert(size, typeof(double), null!, CultureInfo.InvariantCulture) is 0
                && converter.ConvertBack(size, typeof(Size), null!, CultureInfo.InvariantCulture) is Size;
        });

        await Task.CompletedTask;
    }
}
