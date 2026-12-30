// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.DataSources;

/// <summary>Decorates a scatter source with cached axis limits.</summary>
/// <param name="source">The source whose limits are cached.</param>
[System.Diagnostics.DebuggerDisplay("CacheScatterLimitsDecorator: {MinRenderIndex}")]
public class CacheScatterLimitsDecorator(IScatterSource source) : IScatterSource, IGetNearest
{
    /// <summary>The wrapped scatter source.</summary>
    private readonly IScatterSource _source = source;

    /// <summary>The limits worked out so far.</summary>
    private ScatterLimitsState _state = ScatterLimitsState.Empty;

    /// <summary>Gets or sets the first point index included in rendering.</summary>
    public int MinRenderIndex
    {
        get => _source.MinRenderIndex;
        set
        {
            _source.MinRenderIndex = value;
            ForgetLimits();
        }
    }

    /// <summary>Gets or sets the last point index included in rendering.</summary>
    public int MaxRenderIndex
    {
        get => _source.MaxRenderIndex;
        set
        {
            _source.MaxRenderIndex = value;
            ForgetLimits();
        }
    }

    /// <summary>Gets the cached axis limits.</summary>
    /// <returns>The axis limits.</returns>
    public AxisLimits GetLimits()
    {
        if (_state.Both is { } known)
        {
            return known;
        }

        var limits = _source.GetLimits();
        _state = _state with { Both = limits };
        return limits;
    }

    /// <summary>Gets the cached horizontal limits.</summary>
    /// <returns>The horizontal coordinate range.</returns>
    public CoordinateRange GetLimitsX()
    {
        var range = Known(_state.X, _source, true);
        _state = _state with { X = range };
        return range;
    }

    /// <summary>Gets the cached vertical limits.</summary>
    /// <returns>The vertical coordinate range.</returns>
    public CoordinateRange GetLimitsY()
    {
        var range = Known(_state.Y, _source, false);
        _state = _state with { Y = range };
        return range;
    }

    /// <summary>Gets the data point nearest to a location.</summary>
    /// <param name="location">The location to compare against.</param>
    /// <param name="renderInfo">The current render details.</param>
    /// <param name="maxDistance">The maximum pixel distance allowed.</param>
    /// <returns>The nearest data point.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DataPoint GetNearest(Coordinates location, RenderDetails renderInfo, float maxDistance = 15) => _source.GetNearest(location, renderInfo, maxDistance);

    /// <summary>Gets the data point with the nearest horizontal coordinate.</summary>
    /// <param name="location">The location to compare against.</param>
    /// <param name="renderInfo">The current render details.</param>
    /// <param name="maxDistance">The maximum pixel distance allowed.</param>
    /// <returns>The nearest data point by horizontal coordinate.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DataPoint GetNearestX(Coordinates location, RenderDetails renderInfo, float maxDistance = 15) => _source.GetNearestX(location, renderInfo, maxDistance);

    /// <summary>Gets the scatter points from the wrapped source.</summary>
    /// <returns>The scatter points.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IReadOnlyList<Coordinates> GetScatterPoints() => _source.GetScatterPoints();

    /// <summary>Gets the limits along one direction, asking the source only when they are not known yet.</summary>
    /// <param name="cached">The limits read before.</param>
    /// <param name="source">The source to ask.</param>
    /// <param name="isHorizontal">Whether the horizontal limits are wanted.</param>
    /// <returns>The limits.</returns>
    internal static CoordinateRange Known(in CoordinateRange cached, IScatterSource source, bool isHorizontal)
    {
        if (cached != CoordinateRange.NotSet)
        {
            return cached;
        }

        return isHorizontal ? source.GetLimitsX() : source.GetLimitsY();
    }

    /// <summary>Drops the cached limits, which cover only the points that were shown when they were read.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ForgetLimits() => _state = ScatterLimitsState.Empty;
}
