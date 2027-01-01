// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataSources;

/// <summary>Provides a signal from two lists of numbers, which may grow. The X values must be in ascending order.</summary>
/// <typeparam name="Tx">The type of the X values.</typeparam>
/// <typeparam name="Ty">The type of the Y values.</typeparam>
[System.Diagnostics.DebuggerDisplay("SignalXYSourceGenericList: {Count}")]
public partial class SignalXYSourceGenericList<Tx, Ty> : ISignalXYSource, IDataSource, IGetNearest, IRentsPixels
{
    /// <summary>The X values.</summary>
    private readonly IReadOnlyList<Tx> _xs;

    /// <summary>The Y values.</summary>
    private readonly IReadOnlyList<Ty> _ys;

    /// <summary>How the values are read.</summary>
    private SignalXYView _view = SignalXYView.Unchanged;

    /// <summary>Initializes a new instance of the <see cref="SignalXYSourceGenericList{Tx, Ty}"/> class.</summary>
    /// <param name="xs">The X values, in ascending order.</param>
    /// <param name="ys">The Y values.</param>
    /// <exception cref="ArgumentException">The lists have different lengths.</exception>
    public SignalXYSourceGenericList(IReadOnlyList<Tx> xs, IReadOnlyList<Ty> ys)
    {
        SignalXYQueries.ThrowIfUnpaired(xs.Count, ys.Count);
        _xs = xs;
        _ys = ys;
    }

    /// <summary>Gets the number of complete points. One list may be longer while points are being added.</summary>
    public int Count => Math.Min(_xs.Count, _ys.Count);
}
