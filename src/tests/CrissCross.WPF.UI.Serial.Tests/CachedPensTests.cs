// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <see cref="CachedPens"/>.</summary>
public sealed class CachedPensTests
{
    /// <summary>The thickness of the pens.</summary>
    private const double Thickness = 2D;

    /// <summary>A pen is kept while nothing it is made from changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Reuse_KeepsAPenThatStillMatches()
    {
        var pen = CachedPens.Reuse(null, Brushes.Red, Thickness, PenLineCap.Round);
        var again = CachedPens.Reuse(pen, Brushes.Red, Thickness, PenLineCap.Round);

        await Assert.That(ReferenceEquals(pen, again) && pen.IsFrozen && pen.EndLineCap == PenLineCap.Round).IsTrue();
    }

    /// <summary>A change of brush, thickness or cap makes a new pen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Reuse_MakesANewPenForAChange()
    {
        var pen = CachedPens.Reuse(null, Brushes.Red, Thickness, PenLineCap.Flat);
        var recolored = CachedPens.Reuse(pen, Brushes.Blue, Thickness, PenLineCap.Flat);
        var thicker = CachedPens.Reuse(pen, Brushes.Red, Thickness + Thickness, PenLineCap.Flat);
        var capped = CachedPens.Reuse(pen, Brushes.Red, Thickness, PenLineCap.Square);

        await Assert.That(!ReferenceEquals(pen, recolored) && ReferenceEquals(recolored.Brush, Brushes.Blue)).IsTrue();
        await Assert.That(!ReferenceEquals(pen, thicker) && !ReferenceEquals(pen, capped)).IsTrue();
    }

    /// <summary>A pen over a brush that can still change is left unfrozen, so the change shows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Reuse_LeavesALiveBrushLive()
    {
        var brush = new SolidColorBrush(Colors.Red);
        var pen = CachedPens.Reuse(null, brush, Thickness, PenLineCap.Flat);
        brush.Color = Colors.Blue;

        await Assert.That(!pen.IsFrozen && !brush.IsFrozen && ((SolidColorBrush)pen.Brush).Color == Colors.Blue).IsTrue();
    }

    /// <summary>A missing brush gives a frozen pen that draws nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Reuse_WithoutABrush_Freezes()
    {
        var pen = CachedPens.Reuse(null, null, Thickness, PenLineCap.Flat);

        await Assert.That(pen.IsFrozen && pen.Brush is null).IsTrue();
    }
}
