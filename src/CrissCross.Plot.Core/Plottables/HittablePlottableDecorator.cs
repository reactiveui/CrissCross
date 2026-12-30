// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Plottables;

/// <summary>Wraps a plot item so that a pixel can be tested against what it draws.</summary>
/// <param name="plottable">The plot item to wrap.</param>
[System.Diagnostics.DebuggerDisplay("HittablePlottableDecorator: {Source}")]
public class HittablePlottableDecorator(IPlottable plottable) : IHittablePlottable
{
    /// <summary>The last render and whether the decorator was disposed.</summary>
    private HittableState _state;

    /// <inheritdoc/>
    public IPlottable Source { get; } = plottable;

    /// <inheritdoc/>
    public bool IsVisible { get => Source.IsVisible; set => Source.IsVisible = value; }

    /// <inheritdoc/>
    public IAxes Axes { get => Source.Axes; set => Source.Axes = value; }

    /// <inheritdoc/>
    public IEnumerable<LegendItem> LegendItems => Source.LegendItems;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetAxisLimits() => Source.GetAxisLimits();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsHit(Pixel pixel, float radius) => PlottableHitTesting.IsHit(Source, _state.LastRender, pixel, radius);

    /// <inheritdoc/>
    public virtual void Render(RenderPack rp)
    {
        Source.Render(rp);
        _state = _state with { LastRender = _state.IsDisposed ? null : rp };
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Forgets the last render.</summary>
    /// <param name="disposing">Whether the call comes from <see cref="Dispose()"/>.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected virtual void Dispose(bool disposing) => _state = new(null, true);
}
