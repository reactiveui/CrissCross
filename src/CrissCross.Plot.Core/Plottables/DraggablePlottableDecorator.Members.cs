// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Plottables;

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class DraggablePlottableDecorator
{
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
}
