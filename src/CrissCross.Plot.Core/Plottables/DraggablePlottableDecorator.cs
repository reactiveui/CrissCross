// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Plottables;

/// <summary>Wraps a plot item so that it can be hit and dragged.</summary>
[System.Diagnostics.DebuggerDisplay("DraggablePlottableDecorator: {_drag.DragFrom}")]
public partial class DraggablePlottableDecorator : IHittablePlottable
{
    /// <summary>Reads the position of the wrapped item.</summary>
    private readonly Func<Coordinates> _getPosition;

    /// <summary>Moves the wrapped item.</summary>
    private readonly Action<Coordinates> _setPosition;

    /// <summary>The last render and whether the decorator was disposed.</summary>
    private HittableState _state;

    /// <summary>Where the current drag started.</summary>
    private DragState _drag;

    /// <summary>Initializes a new instance of the <see cref="DraggablePlottableDecorator"/> class.</summary>
    /// <param name="plottable">The plot item to wrap.</param>
    /// <exception cref="ArgumentOutOfRangeException">The item cannot be dragged.</exception>
    public DraggablePlottableDecorator(IPlottable plottable)
    {
        var accessors = PlottablePositions.Find(plottable)
            ?? throw new ArgumentOutOfRangeException(nameof(plottable), plottable, $"Unsupported plottable to drag: {plottable}");
        Source = plottable;
        _getPosition = accessors.Get;
        _setPosition = accessors.Set;
    }

    /// <inheritdoc/>
    public IPlottable Source { get; }

    /// <inheritdoc/>
    public bool IsVisible { get => Source.IsVisible; set => Source.IsVisible = value; }

    /// <summary>Remembers where a drag starts.</summary>
    /// <param name="start">The pointer position.</param>
    public void StartDrag(Coordinates start)
    {
        var position = _getPosition();
        _drag = new(start, position);
    }

    /// <summary>Moves the plot item by the distance the pointer moved since the drag started.</summary>
    /// <param name="to">The pointer position.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void DragTo(Coordinates to) => _setPosition(_drag.BeforeDrag.WithDelta(to.X - _drag.DragFrom.X, to.Y - _drag.DragFrom.Y));

    /// <summary>Forgets the last render.</summary>
    /// <param name="disposing">Whether the call comes from <see cref="Dispose()"/>.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected virtual void Dispose(bool disposing) => _state = new(null, true);
}
