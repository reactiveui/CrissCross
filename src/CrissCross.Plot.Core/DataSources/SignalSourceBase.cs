// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.DataSources;

/// <summary>A base for a signal source of your own: supply the length and the range of a run of samples.</summary>
[System.Diagnostics.DebuggerDisplay("SignalSourceBase: {Period}")]
public abstract class SignalSourceBase : ISampleRangeSource
{
    /// <inheritdoc/>
    public double Period { get; set; }

    /// <summary>Gets the number of samples.</summary>
    public abstract int Length { get; }

    /// <summary>Gets or sets the first sample that is shown.</summary>
    public int MinimumIndex { get; set; }

    /// <summary>Gets or sets the last sample that is shown.</summary>
    public int MaximumIndex { get; set; } = int.MaxValue;

    /// <inheritdoc/>
    public int MinRenderIndex => Math.Max(0, MinimumIndex);

    /// <inheritdoc/>
    public int MaxRenderIndex => Math.Min(Length - 1, MaximumIndex);

    /// <summary>Gets a value indicating whether neighbouring pixel columns overlap.</summary>
    public bool UsePixelOverlap { get; }

    /// <inheritdoc/>
    public double XOffset { get; set; }

    /// <inheritdoc/>
    public double YOffset { get; set; }

    /// <inheritdoc/>
    public double YScale { get; set; } = 1;

    /// <summary>Gets the index of the sample at or before a position.</summary>
    /// <param name="x">The horizontal position.</param>
    /// <param name="visibleDataOnly">Whether to keep the index inside the shown samples.</param>
    /// <returns>The index.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetIndex(double x, bool visibleDataOnly) => SignalSources.GetIndex(this, x, visibleDataOnly);

    /// <summary>Checks whether any shown sample lies within a horizontal range.</summary>
    /// <param name="minimum">The low end of the range.</param>
    /// <param name="maximum">The high end of the range.</param>
    /// <returns>Whether one does.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool RangeContainsSignal(double minimum, double maximum) => SignalSources.RangeContains(this, minimum, maximum);

    /// <summary>Gets the position of a sample, with offset.</summary>
    /// <param name="index">The sample.</param>
    /// <returns>The position.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetX(int index) => (index * Period) + XOffset;

    /// <summary>Gets the horizontal limits.</summary>
    /// <returns>The limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetLimitsX() => GetLimits().Rect.XRange;

    /// <summary>Gets the vertical limits.</summary>
    /// <returns>The limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetLimitsY() => GetLimits().Rect.YRange;

    /// <inheritdoc/>
    public abstract SignalRangeY GetLimitsY(int firstIndex, int lastIndex);

    /// <summary>Gets the limits of the shown samples.</summary>
    /// <returns>The limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetLimits() => SignalSources.GetLimits(this);
}
