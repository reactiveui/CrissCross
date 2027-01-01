// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.DataSources;

/// <summary>Provides a signal from two arrays of numbers. The X values must be in ascending order.</summary>
/// <typeparam name="TX">The type of the X values.</typeparam>
/// <typeparam name="TY">The type of the Y values.</typeparam>
[System.Diagnostics.DebuggerDisplay("SignalXYSourceGenericArray: {Xs}")]
public partial class SignalXYSourceGenericArray<TX, TY> : ISignalXYSource, IDataSource, IGetNearest, IRentsPixels
{
    /// <summary>The values that change while the object is in use.</summary>
    private SignalXYSourceGenericArrayState _state = new() { View = SignalXYView.Unchanged };

    /// <summary>Initializes a new instance of the <see cref="SignalXYSourceGenericArray{TX, TY}"/> class.</summary>
    /// <param name="xs">The X values, in ascending order.</param>
    /// <param name="ys">The Y values.</param>
    /// <exception cref="ArgumentException">The arrays have different lengths.</exception>
    public SignalXYSourceGenericArray(TX[] xs, TY[] ys)
    {
        SignalXYQueries.ThrowIfUnpaired(xs.Length, ys.Length);
        _state = _state with { Xs = xs, Ys = ys };
    }

    /// <summary>Gets the X values. Change the whole set with <see cref="SetData"/>.</summary>
    public IReadOnlyList<TX> Xs => _state.Xs;

    /// <summary>Gets the Y values. Change the whole set with <see cref="SetData"/>.</summary>
    public IReadOnlyList<TY> Ys => _state.Ys;

    /// <summary>Gets the number of points.</summary>
    public int Count => _state.Xs.Length;

    /// <summary>Gets the area the shown points cover.</summary>
    /// <returns>The limits, or <see cref="AxisLimits.NoLimits"/> when there are no points.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetAxisLimits() => SignalXYQueries.GetAxisLimits(Points, _state.View);

    /// <summary>Plots other arrays. The arrays are used as they are, so later changes to their values show too.</summary>
    /// <param name="xs">The X values, in ascending order.</param>
    /// <param name="ys">The Y values, one for each X value.</param>
    /// <exception cref="ArgumentException">The arrays differ in length.</exception>
    public void SetData(TX[] xs, TY[] ys)
    {
        ArgumentExceptionHelper.ThrowIfNull(xs);
        ArgumentExceptionHelper.ThrowIfNull(ys);
        SignalXYQueries.ThrowIfUnpaired(xs.Length, ys.Length);
        _state = _state with { Xs = xs, Ys = ys };
    }

    /// <summary>Gets the pixels that draw the signal the way it is turned.</summary>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="connectStyle">How the points are joined.</param>
    /// <returns>The pixels.</returns>
    /// <exception cref="InvalidDataException">The visible X values are not in ascending order.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IReadOnlyList<Pixel> GetPixelsToDraw(RenderPack rp, IAxes axes, ConnectStyle connectStyle) =>
        SignalXYQueries.Signal(Points, _state.View).GetPixels(rp.DataRect, axes, connectStyle, Rotated);

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct SignalXYSourceGenericArrayState
    {
        /// <summary>Gets how the values are read.</summary>
        public SignalXYView View { get; init; }

        /// <summary>Gets the X values, in ascending order.</summary>
        public TX[] Xs { get; init; }

        /// <summary>Gets the Y values, one for each X value.</summary>
        public TY[] Ys { get; init; }
    }
}
