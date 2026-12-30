// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.DataSources;

/// <summary>Evenly spaced samples read from a list of a numeric type.</summary>
/// <typeparam name="T">The sample type.</typeparam>
/// <param name="ys">The samples.</param>
/// <param name="period">The distance between samples.</param>
[System.Diagnostics.DebuggerDisplay("SignalSourceGenericList: {Length}")]
public partial class SignalSourceGenericList<T>(IReadOnlyList<T> ys, double period) : ISampledSignalSource
{
    /// <summary>The samples.</summary>
    private readonly IReadOnlyList<T> _ys = ys;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IReadOnlyList<double> GetYs() => NumericConversion.GenericToDoubleArray(_ys);

    /// <inheritdoc/>
    public IEnumerable<double> GetYs(int index1, int index2)
    {
        index1 = Math.Max(index1, MinRenderIndex);
        index2 = Math.Min(index2, MaxRenderIndex);
        for (var i = index1; i <= index2; i++)
        {
            yield return NumericConversion.GenericToDouble(_ys, i);
        }
    }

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
            var value = NumericConversion.GenericToDouble(_ys, i);
            min = Math.Min(min, value);
            max = Math.Max(max, value);
        }

        return new(min, max);
    }
}
