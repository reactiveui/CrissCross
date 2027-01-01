// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Core.Tests;

/// <summary>A source of x and y values that answers each search with a point whose index is the length of the method's name.</summary>
internal sealed class SignalXYSourceStandIn : ISignalXYSource
{
    /// <inheritdoc/>
    public double XOffset { get; set; }

    /// <inheritdoc/>
    public double YOffset { get; set; }

    /// <inheritdoc/>
    public double YScale { get; set; }

    /// <inheritdoc/>
    public double XScale { get; set; }

    /// <inheritdoc/>
    public int MaximumIndex { get; set; }

    /// <inheritdoc/>
    public int MinimumIndex { get; set; }

    /// <inheritdoc/>
    public bool Rotated { get; set; }

    /// <inheritdoc/>
    public int Count => Pixels.Count;

    /// <summary>Gets the pixels to draw, one for each value.</summary>
    internal IReadOnlyList<Pixel> Pixels { get; init; } = [];

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DataPoint GetNearest(Coordinates location, RenderDetails renderInfo, float maxDistance = 15) => Answer(nameof(IGetNearest.GetNearest));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DataPoint GetNearestX(Coordinates location, RenderDetails renderInfo, float maxDistance = 15) => Answer(nameof(IGetNearest.GetNearestX));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetAxisLimits() => default;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IReadOnlyList<Pixel> GetPixelsToDraw(RenderPack rp, IAxes axes, ConnectStyle connectStyle) => Pixels;

    /// <summary>Makes a point that tells which search was asked for.</summary>
    /// <param name="search">The name of the search.</param>
    /// <returns>The point.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static DataPoint Answer(string search) => new(0, 0, search.Length);
}
