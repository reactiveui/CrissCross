// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataSources;

/// <summary>Provides a signal from two arrays of doubles. The X values must be in ascending order.</summary>
[System.Diagnostics.DebuggerDisplay("SignalXYSourceDoubleArray: {Count}")]
public partial class SignalXYSourceDoubleArray : ISignalXYSource, IDataSource, IGetNearest, IRentsPixels
{
    /// <summary>The X values.</summary>
    private readonly double[] _xs;

    /// <summary>The Y values.</summary>
    private readonly double[] _ys;

    /// <summary>How the values are read.</summary>
    private SignalXYView _view = SignalXYView.Unchanged;

    /// <summary>Initializes a new instance of the <see cref="SignalXYSourceDoubleArray"/> class.</summary>
    /// <param name="xs">The X values, in ascending order.</param>
    /// <param name="ys">The Y values.</param>
    /// <exception cref="ArgumentException">The arrays have different lengths.</exception>
    public SignalXYSourceDoubleArray(double[] xs, double[] ys)
    {
        SignalXYQueries.ThrowIfUnpaired(xs.Length, ys.Length);
        _xs = xs;
        _ys = ys;
    }

    /// <summary>Gets the number of points.</summary>
    public int Count => _xs.Length;
}
