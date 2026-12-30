// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>CircularGauge</c>.</summary>
public sealed partial class CircularGaugePropertyTests
{
    /// <summary>A transparent range stays clear and a colored one is shaded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeGradient_IsClearOnlyForTheTransparentBrush()
    {
        var clear = (LinearGradientBrush)CircularGauge.GetRangeIndicatorGradEffect(Brushes.Transparent);
        var shaded = (LinearGradientBrush)CircularGauge.GetRangeIndicatorGradEffect(Brushes.Red);
        await Assert.That(clear.GradientStops[0].Color == Colors.Transparent && shaded.GradientStops[0].Color == Colors.LightGray).IsTrue();
    }
}
