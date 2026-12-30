// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.DataSources;

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class SignalSourceGenericArray<T>
{
    /// <inheritdoc/>
    public double Period { get; set; } = period;

    /// <summary>Gets the number of samples.</summary>
    public virtual int Length => _ys.Length;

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

    /// <inheritdoc/>
    bool IDataSource.PreferCoordinates => false;

    /// <summary>Gets the samples.</summary>
    protected Span<T> Ys => _ys;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetIndex(double x, bool visibleDataOnly) => SignalSources.GetIndex(this, x, visibleDataOnly);

    /// <summary>Checks whether any shown sample lies within a horizontal range.</summary>
    /// <param name="minimum">The low end of the range.</param>
    /// <param name="maximum">The high end of the range.</param>
    /// <returns>Whether one does.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool RangeContainsSignal(double minimum, double maximum) => SignalSources.RangeContains(this, minimum, maximum);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetX(int index) => (index * Period) + XOffset;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetY(int index) => NumericConversion.GenericToDouble(ref _ys[index]);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IReadOnlyList<double> GetYs() => NumericConversion.GenericToDoubleArray(_ys);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<double> GetYs(int index1, int index2) =>
        SignalSources.ReadYs(_ys, Math.Max(index1, MinRenderIndex), Math.Min(index2, MaxRenderIndex));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetLimitsX() => GetLimits().Rect.XRange;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetLimitsY() => GetLimits().Rect.YRange;

    /// <inheritdoc/>
    public virtual SignalRangeY GetLimitsY(int firstIndex, int lastIndex)
    {
        var min = double.PositiveInfinity;
        var max = double.NegativeInfinity;

        for (var i = firstIndex; i <= lastIndex; i++)
        {
            var value = NumericConversion.GenericToDouble(ref _ys[i]);
            min = Math.Min(min, value);
            max = Math.Max(max, value);
        }

        return new(min, max);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetLimits() => SignalSources.GetLimits(this);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PixelColumn GetPixelColumn(IAxes axes, int pixelIndex) => SignalSources.CreatePixelColumn(this, axes, pixelIndex);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    int IDataSource.GetXClosestIndex(Coordinates mouseLocation) => GetIndex(mouseLocation.X, true);

    /// <inheritdoc/>
    Coordinates IDataSource.GetCoordinate(int index) => new(index * Period, NumericConversion.GenericToDouble(_ys, index));

    /// <inheritdoc/>
    Coordinates IDataSource.GetCoordinateScaled(int index) => new(GetX(index), DataSourceUtilities.ScaleXY(_ys, index, YScale, YOffset));

    /// <inheritdoc/>
    double IDataSource.GetX(int index) => index * Period;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    double IDataSource.GetXScaled(int index) => GetX(index);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    double IDataSource.GetY(int index) => GetY(index);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    double IDataSource.GetYScaled(int index) => DataSourceUtilities.ScaleXY(_ys, index, YScale, YOffset);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool IDataSource.IsSorted() => true;
}
