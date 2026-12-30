// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.DataSources;

/// <summary>Evenly spaced samples of doubles with cached block ranges.</summary>
[System.Diagnostics.DebuggerDisplay("FastSignalSourceDouble: {Length}")]
public partial class FastSignalSourceDouble : ISampledSignalSource
{
    /// <summary>How many samples one cached block holds unless a caller says otherwise.</summary>
    private const int DefaultCachePeriod = 1000;

    /// <summary>The samples.</summary>
    private readonly IReadOnlyList<double> _ys;

    /// <summary>The range of each block of samples.</summary>
    private readonly MinMaxCache _minMaxCache;

    /// <summary>Initializes a new instance of the <see cref="FastSignalSourceDouble"/> class.</summary>
    /// <param name="ys">The samples.</param>
    /// <param name="period">The distance between samples.</param>
    public FastSignalSourceDouble(IReadOnlyList<double> ys, double period)
        : this(ys, period, DefaultCachePeriod)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="FastSignalSourceDouble"/> class.</summary>
    /// <param name="ys">The samples.</param>
    /// <param name="period">The distance between samples.</param>
    /// <param name="cachePeriod">How many samples one cached block holds.</param>
    public FastSignalSourceDouble(IReadOnlyList<double> ys, double period, int cachePeriod)
    {
        _ys = ys;
        Period = period;
        _minMaxCache = new(_ys, cachePeriod);
    }

    /// <inheritdoc/>
    public double Period { get; set; }

    /// <summary>Gets the number of samples.</summary>
    public virtual int Length => _ys.Count;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetLimits() => SignalSources.GetLimits(this);
}
