// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>NumberPad</c>.</summary>
public sealed partial class NumberPadPropertyTests
{
    /// <summary>The lowest value allowed.</summary>
    private const double RangeMinimum = 10D;

    /// <summary>The highest value allowed.</summary>
    private const double RangeMaximum = 20D;

    /// <summary>The limits timer stops only for a value within the limits.</summary>
    /// <param name="value">The value.</param>
    /// <param name="stopped">Whether the timer stops.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, false)]
    [Arguments(9D, false)]
    [Arguments(21D, false)]
    [Arguments(15D, true)]
    public async Task StopOnceWithinLimits_WaitsForAValueInRange(double? value, bool stopped)
    {
        var timer = new DispatcherTimer { Interval = TimeSpan.FromHours(1) };
        timer.Start();
        NumberPad.StopOnceWithinLimits(timer, value, RangeMinimum, RangeMaximum);
        var seen = !timer.IsEnabled;
        timer.Stop();
        await Assert.That(seen == stopped).IsTrue();
    }
}
