// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests finding whether a pixel is on an item.</summary>
public sealed class PlottableHitTestingTests
{
    /// <summary>The size of the drawing and of the marker.</summary>
    private const int Size = 200;

    /// <summary>The diameter of the marker.</summary>
    private const int MarkerSize = 20;

    /// <summary>A distance from the marker that neither its drawing nor the search radius reaches.</summary>
    private const float Away = 50;

    /// <summary>Verifies the drawn marker is hit on it, missed away from it and missed once hidden.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsHit_FindsOnlyWhatIsDrawn()
    {
        using var plot = new Plot();
        var marker = plot.Add.Marker(0, 0);
        marker.Size = MarkerSize;
        PackRecorder recorder = new();
        _ = plot.Add.Plottable(recorder);
        plot.Axes.SetLimits(-1, 1, -1, 1);
        plot.RenderInMemory(Size, Size);
        var on = plot.GetPixel(new(0, 0));
        Pixel beside = new(on.X + Away, on.Y);

        var hitOn = PlottableHitTesting.IsHit(marker, recorder.Last, on, 1);
        var hitBeside = PlottableHitTesting.IsHit(marker, recorder.Last, beside, 1);
        var hitReaching = PlottableHitTesting.IsHit(marker, recorder.Last, beside, Away);
        marker.IsVisible = false;
        var hitHidden = PlottableHitTesting.IsHit(marker, recorder.Last, on, 1);

        using (Assert.Multiple())
        {
            await Assert.That(hitOn).IsTrue();
            await Assert.That(hitBeside).IsFalse();
            await Assert.That(hitReaching).IsTrue();
            await Assert.That(hitHidden).IsFalse();
        }
    }

    /// <summary>Verifies nothing is hit before the first render.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsHit_NothingRendered_Misses()
    {
        using var plot = new Plot();
        var marker = plot.Add.Marker(0, 0);

        await Assert.That(PlottableHitTesting.IsHit(marker, null, new(1, 1), 1)).IsFalse();
    }

    /// <summary>Verifies an absent item is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsHit_Absent_Throws() =>
        await Assert.That(static () => PlottableHitTesting.IsHit(null!, null, default, 1)).Throws<ArgumentNullException>();

    /// <summary>An item that draws nothing and keeps the render it was part of.</summary>
    private sealed class PackRecorder : IPlottable
    {
        /// <summary>Gets the last render.</summary>
        public RenderPack? Last { get; private set; }

        /// <summary>Gets or sets a value indicating whether it is drawn.</summary>
        public bool IsVisible { get; set; } = true;

        /// <summary>Gets or sets its axes.</summary>
        public IAxes Axes { get; set; } = new Axes();

        /// <summary>Gets no legend entries.</summary>
        public IEnumerable<LegendItem> LegendItems => [];

        /// <summary>Gets no limits.</summary>
        /// <returns>The limits.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public AxisLimits GetAxisLimits() => AxisLimits.NoLimits;

        /// <summary>Keeps the render.</summary>
        /// <param name="rp">The render.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Render(RenderPack rp) => Last = rp;
    }
}
