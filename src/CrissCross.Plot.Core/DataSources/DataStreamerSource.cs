// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.DataSources;

/// <summary>Stores and manages a fixed-length circular buffer of streamed values.</summary>
[System.Diagnostics.DebuggerDisplay("DataStreamerSource: {Data}")]
public class DataStreamerSource
{
    /// <summary>Where the source is in its ring and the range of what it has been given.</summary>
    private DataStreamerState _state = DataStreamerState.Empty;

    /// <summary>Initializes a new instance of the <see cref="DataStreamerSource"/> class.</summary>
    /// <param name="data">The circular buffer to manage.</param>
    public DataStreamerSource(double[] data) => Data = data;

    /// <summary>
    /// Gets the fixed-length circular buffer used to add data at the position defined by <see cref="NextIndex"/>.
    /// Values in this array should not be modified externally when <see cref="CrissCross.Plot.Plottables.DataStreamer.ManageAxisLimits"/> is enabled.
    /// </summary>
    public double[] Data { get; }

    /// <summary>Gets the index in <see cref="Data"/> where the next point will be added.</summary>
    public int NextIndex => _state.NextIndex;

    /// <summary>Gets the index in <see cref="Data"/> holding the newest data point.</summary>
    public int NewestIndex => _state.NewestIndex;

    /// <summary>Gets value of the most recently added data point.</summary>
    public double NewestPoint => Data[NewestIndex];

    /// <summary>Gets the number of visible data points to display.</summary>
    public int Length => Data.Length;

    /// <summary>Gets the total number of data points added.</summary>
    public int CountTotal => _state.CountTotal;

    /// <summary>
    /// Gets or sets total of data points added the last time this plottable was rendered.
    /// This can be compared with <see cref="CountTotal"/> to determine if a new render is required.
    /// </summary>
    public int CountTotalOnLastRender { get; set; } = -1;

    /// <summary>Gets the minimum value of all known data, not just data in view.</summary>
    public double DataMin => _state.DataMin;

    /// <summary>Gets the maximum value of all known data, not just data in view.</summary>
    public double DataMax => _state.DataMax;

    /// <summary>Gets or sets the horizontal offset of the streamed data.</summary>
    public double OffsetX { get; set; }

    /// <summary>Gets or sets the vertical offset of the streamed data.</summary>
    public double OffsetY { get; set; }

    /// <summary>Gets or sets the horizontal distance between samples.</summary>
    public double SamplePeriod { get; set; } = 1;

    /// <summary>Adds a new value to the circular buffer.</summary>
    /// <param name="value">The value to add.</param>
    public void Add(double value)
    {
        Data[_state.NextIndex] = value;
        _state = _state.Added(value, Data.Length);
    }

    /// <summary>Adds a collection of values to the circular buffer.</summary>
    /// <param name="values">The values to add.</param>
    public void AddRange(IEnumerable<double> values)
    {
        foreach (var value in values)
        {
            Add(value);
        }
    }

    /// <summary>Clears the buffer by setting all values to the specified value.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Clear() =>
        Clear(0);

    /// <summary>Clears the buffer by setting all values to the specified value.</summary>
    /// <param name="value">The value assigned to every buffer entry.</param>
    public void Clear(double value)
    {
        for (int i = 0; i < Data.Length; i++)
        {
            Data[i] = value;
        }

        _state = DataStreamerState.Cleared(value);
    }

    /// <summary>Gets axis limits for the streamed data.</summary>
    /// <returns>The horizontal and vertical axis limits.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetAxisLimits() =>
        GetAxisLimits(true);

    /// <summary>Gets axis limits for the streamed data.</summary>
    /// <param name="tight">Whether to use extrema of the current buffer.</param>
    /// <returns>The horizontal and vertical axis limits.</returns>
    public AxisLimits GetAxisLimits(bool tight)
    {
        if (double.IsInfinity(DataMin) || double.IsInfinity(DataMax))
        {
            return AxisLimits.NoLimits;
        }

        var minimumXCoordinate = OffsetX;
        var maximumXCoordinate = minimumXCoordinate + (Data.Length * SamplePeriod);
        CoordinateRange horizontalRange = new(minimumXCoordinate, maximumXCoordinate);
        var verticalRange = tight ? CoordinateRange.Extrema(Data) : new(DataMin, DataMax);

        // The values are drawn moved by the offset, so the limits move with them.
        return new(horizontalRange, new(verticalRange.Min + OffsetY, verticalRange.Max + OffsetY));
    }
}
