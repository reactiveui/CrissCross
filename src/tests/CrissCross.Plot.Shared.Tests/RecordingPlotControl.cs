// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using SkiaSharp;
using PlotCursor = CrissCross.Plot.Cursor;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>A plot control with no user interface, holding its plot as a control does.</summary>
internal sealed class RecordingPlotControl : IPlotControl, IDisposable
{
    /// <summary>Initializes a new instance of the <see cref="RecordingPlotControl"/> class.</summary>
    public RecordingPlotControl() => Multiplot = new Multiplot(Plot);

    /// <inheritdoc/>
    public PlotModel Plot { get; internal set; } = new();

    /// <inheritdoc/>
    public IMultiplot Multiplot { get; set; }

    /// <inheritdoc/>
    public CrissCross.Plot.Interactivity.UserInputProcessor UserInputProcessor => throw new NotSupportedException();

    /// <inheritdoc/>
    public IPlotMenu? Menu { get; set; }

    /// <inheritdoc/>
    public GRContext? GRContext => null;

    /// <inheritdoc/>
    public float DisplayScale { get; set; } = 1;

    /// <inheritdoc/>
    public void Refresh()
    {
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ShowContextMenu(Pixel position) => Menu?.ShowContextMenu(position);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float DetectDisplayScale() => 1;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reset() => Reset(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reset(PlotModel plot) => PlotControlOperations.ReplacePlot(this, Multiplot, Plot, plot, static (control, next) => control.Plot = next);

    /// <inheritdoc/>
    public void SetCursor(PlotCursor cursor)
    {
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => Plot.Dispose();
}
