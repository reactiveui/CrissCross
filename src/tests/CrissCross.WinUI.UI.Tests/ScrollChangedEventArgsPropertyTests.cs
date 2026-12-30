// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <c>ScrollChangedEventArgs</c> reports about a change.</summary>
public sealed class ScrollChangedEventArgsPropertyTests
{
    /// <summary>The number of values that describe a view.</summary>
    private const int Values = 6;

    /// <summary>The largest value tried.</summary>
    private const int Largest = 1_000_000;

    /// <summary>Verifies each value is the current one, and each change is the current value less the previous one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Members_ReportTheCurrentViewAndItsChange()
    {
        var view = Gen.Int[-Largest, Largest].Select(static value => (double)value).Array[Values];
        await Assert.That(() => Gen.Select(view, view, Drawn.Of).Sample(static (before, after) =>
        {
            var args = new ScrollChangedEventArgs(
                new(before[0], before[1], before[2], before[3], before[4], before[5]),
                new(after[0], after[1], after[2], after[3], after[4], after[5]));
            double[] values =
            [
                args.HorizontalOffset, args.VerticalOffset, args.ViewportWidth, args.ViewportHeight, args.ExtentWidth, args.ExtentHeight,
            ];
            double[] changes =
            [
                args.HorizontalChange, args.VerticalChange, args.ViewportWidthChange, args.ViewportHeightChange,
                args.ExtentWidthChange, args.ExtentHeightChange,
            ];
            var expected = new double[Values];
            for (var i = 0; i < Values; i++)
            {
                expected[i] = after[i] - before[i];
            }

            return values.AsSpan().SequenceEqual(after) && changes.AsSpan().SequenceEqual(expected);
        })).ThrowsNothing();
    }
}
