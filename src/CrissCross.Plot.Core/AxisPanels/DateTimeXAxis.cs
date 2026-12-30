// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.TickGenerators;

namespace CrissCross.Plot.AxisPanels;

/// <summary>A horizontal axis below the data whose positions are dates.</summary>
[System.Diagnostics.DebuggerDisplay("DateTimeXAxis: {Edge}")]
public partial class DateTimeXAxis : IXAxis, IStandardAxis
{
    /// <summary>Converts dates to positions on the axis.</summary>
    /// <param name="dates">The dates.</param>
    /// <returns>The positions.</returns>
    /// <exception cref="InvalidOperationException">The tick generator is not one for dates.</exception>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
    public IEnumerable<double> ConvertToCoordinateSpace(IEnumerable<DateTimeOffset> dates) =>
        TickGenerator is IDateTimeTickGenerator dateTickGenerator
            ? dateTickGenerator.ConvertToCoordinateSpace(dates)
            : throw new InvalidOperationException("Date axis configured with non-date tick generator");

#if NET
    /// <summary>Converts days to positions on the axis. Each day is placed at its start.</summary>
    /// <param name="dates">The days.</param>
    /// <returns>The positions.</returns>
    /// <exception cref="InvalidOperationException">The tick generator is not one for dates.</exception>
    public IEnumerable<double> ConvertToCoordinateSpace(IEnumerable<DateOnly> dates) =>
        TickGenerator is IDateTimeTickGenerator dateTickGenerator
            ? dateTickGenerator.ConvertToCoordinateSpace(dates)
            : throw new InvalidOperationException("Date axis configured with non-date tick generator");
#endif

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float GetPixel(double position, PixelRect dataArea) => StandardAxisRules.GetHorizontalPixel(position, Min, Width, dataArea);
}
