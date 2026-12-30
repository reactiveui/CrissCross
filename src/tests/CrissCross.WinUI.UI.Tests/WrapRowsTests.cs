// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using SpacingMode = CrissCross.Reactive.WinUI.UI.Controls.SpacingMode;
using WrapRows = CrissCross.Reactive.WinUI.UI.Controls.WrapRows;
#else
using SpacingMode = CrissCross.WinUI.UI.Controls.SpacingMode;
using WrapRows = CrissCross.WinUI.UI.Controls.WrapRows;
#endif

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>WrapRows</c>.</summary>
public sealed class WrapRowsTests
{
    /// <summary>Offsets stay between the start of the content and the last full viewport.</summary>
    /// <param name="offset">The requested offset.</param>
    /// <param name="viewport">The visible length.</param>
    /// <param name="extent">The content length.</param>
    /// <param name="expected">The offset to use.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(-5D, 100D, 500D, 0D)]
    [Arguments(200D, 100D, 500D, 200D)]
    [Arguments(450D, 100D, 500D, 400D)]
    [Arguments(50D, 500D, 100D, 0D)]
    public async Task ClampOffset_StaysInTheContent(double offset, double viewport, double extent, double expected) =>
        await Assert.That(WrapRows.ClampOffset(offset, viewport, extent)).IsEqualTo(expected);

    /// <summary>A row holds whole items, every item when it is endless, and every item when items have no length.</summary>
    /// <param name="width">The row length.</param>
    /// <param name="itemWidth">The item length.</param>
    /// <param name="count">The number of items.</param>
    /// <param name="expected">The number of items in a row.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(350D, 100D, 9, 3)]
    [Arguments(50D, 100D, 9, 1)]
    [Arguments(300D, 0D, 9, 9)]
    [Arguments(300D, 0D, 0, 1)]
    [Arguments(double.PositiveInfinity, 100D, 9, 9)]
    [Arguments(double.PositiveInfinity, 100D, 0, 0)]
    public async Task ItemsPerRow_FitsTheRow(double width, double itemWidth, int count, int expected) =>
        await Assert.That(WrapRows.ItemsPerRow(width, itemWidth, count)).IsEqualTo(expected);

    /// <summary>The unused space is shared as the mode says.</summary>
    /// <param name="mode">The mode.</param>
    /// <param name="width">The row length.</param>
    /// <param name="itemsPerRow">The number of items in a row.</param>
    /// <param name="inner">The expected gap between items.</param>
    /// <param name="outer">The expected gap at the ends.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(SpacingMode.None, 340D, 3, 0D, 0D)]
    [Arguments(SpacingMode.Uniform, 340D, 3, 10D, 10D)]
    [Arguments(SpacingMode.BetweenItemsOnly, 340D, 3, 20D, 0D)]
    [Arguments(SpacingMode.StartAndEndOnly, 340D, 3, 0D, 20D)]
    [Arguments(SpacingMode.Uniform, 80D, 1, 0D, 0D)]
    [Arguments(SpacingMode.Uniform, 340D, 0, 0D, 0D)]
    [Arguments(SpacingMode.Uniform, double.PositiveInfinity, 3, 0D, 0D)]
    public async Task Spacing_SharesTheUnusedSpace(SpacingMode mode, double width, int itemsPerRow, double inner, double outer)
    {
        const double ItemWidth = 100D;
        var spacing = WrapRows.Spacing(mode, width, ItemWidth, itemsPerRow);

        await Assert.That(spacing.Inner).IsEqualTo(inner);
        await Assert.That(spacing.Outer).IsEqualTo(outer);
    }
}
