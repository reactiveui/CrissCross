// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataSources;

/// <summary>Where a streaming source is in its ring of values, and the range of what it has been given.</summary>
/// <param name="DataMin">The lowest finite value given.</param>
/// <param name="DataMax">The highest finite value given.</param>
/// <param name="NextIndex">The place the next value goes.</param>
/// <param name="NewestIndex">The place of the newest value.</param>
/// <param name="CountTotal">The number of values given.</param>
internal readonly record struct DataStreamerState(double DataMin, double DataMax, int NextIndex, int NewestIndex, int CountTotal)
{
    /// <summary>Gets the state of a source that has been given nothing.</summary>
    internal static DataStreamerState Empty => new(double.PositiveInfinity, double.NegativeInfinity, 0, 0, 0);

    /// <summary>Gets the state of a source whose places all hold one value and which has been given nothing since.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The state. A value that is not finite leaves the range empty.</returns>
    internal static DataStreamerState Cleared(double value) => NumericConversion.IsReal(value)
        ? Empty with { DataMin = value, DataMax = value }
        : Empty;

    /// <summary>Gets the state after a value is given.</summary>
    /// <param name="value">The value.</param>
    /// <param name="length">The number of places in the ring.</param>
    /// <returns>The state.</returns>
    internal DataStreamerState Added(double value, int length)
    {
        var next = NextIndex + 1;
        var real = NumericConversion.IsReal(value);
        return new(
            real ? Math.Min(value, DataMin) : DataMin,
            real ? Math.Max(value, DataMax) : DataMax,
            next >= length ? 0 : next,
            NextIndex,
            CountTotal + 1);
    }
}
