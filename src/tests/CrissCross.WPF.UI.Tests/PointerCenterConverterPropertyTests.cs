// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Media;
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

/// <summary>Checks the gauge part is moved into place.</summary>
public sealed class PointerCenterConverterPropertyTests
{
    /// <summary>Halving the value centers the pointer.</summary>
    private const double CenterDivisor = 2D;

    /// <summary>Verifies the transform rotates and then moves by the value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_RotatesThenMoves()
    {
        Gen.Double[-1e6, 1e6].Sample(static value =>
        {
            var converter = new PointerCenterConverter();
            var group = (TransformGroup)converter.Convert(value, typeof(Transform), null!, CultureInfo.InvariantCulture);
            return group.Children.Count == 2
                && group.Children[0] is RotateTransform
                && DoubleComparison.AreClose(((TranslateTransform)group.Children[1]).X, value / CenterDivisor)
                && DoubleComparison.AreClose((double)converter.ConvertBack(value, typeof(double), null!, CultureInfo.InvariantCulture), value);
        });

        await Task.CompletedTask;
    }
}
