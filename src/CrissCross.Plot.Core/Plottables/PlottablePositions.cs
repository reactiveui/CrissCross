// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables;

/// <summary>Reads and moves the position of the plot items that can be dragged.</summary>
internal static class PlottablePositions
{
    /// <summary>Gets the position accessors of a plot item.</summary>
    /// <param name="plottable">The plot item.</param>
    /// <returns>The accessors, or null when the item cannot be dragged.</returns>
    internal static PositionAccessors? Find(IPlottable plottable) => FindData(plottable) ?? FindShape(plottable);

    /// <summary>Gets the accessors of an item that is placed by the offsets of its data.</summary>
    /// <param name="plottable">The plot item.</param>
    /// <returns>The accessors, or null for another kind of item.</returns>
    private static PositionAccessors? FindData(IPlottable plottable) => plottable switch
    {
        Signal signal => new(
            () => new(signal.Data.XOffset, signal.Data.YOffset),
            to =>
            {
                signal.Data.XOffset = to.X;
                signal.Data.YOffset = to.Y;
            }),
        SignalXY signal => new(
            () => new(signal.Data.XOffset, signal.Data.YOffset),
            to =>
            {
                signal.Data.XOffset = to.X;
                signal.Data.YOffset = to.Y;
            }),
        DataLogger logger => new(
            () => new(logger.Data.XOffset, logger.Data.YOffset),
            to =>
            {
                logger.Data.XOffset = to.X;
                logger.Data.YOffset = to.Y;
            }),
        DataStreamer streamer => new(
            () => new(streamer.Data.OffsetX, streamer.Data.OffsetY),
            to =>
            {
                streamer.Data.OffsetX = to.X;
                streamer.Data.OffsetY = to.Y;
            }),
        Scatter scatter => new(
            () => new(scatter.OffsetX, scatter.OffsetY),
            to =>
            {
                scatter.OffsetX = to.X;
                scatter.OffsetY = to.Y;
            }),
        _ => null,
    };

    /// <summary>Gets the accessors of a shape that is placed by its own coordinates.</summary>
    /// <param name="plottable">The plot item.</param>
    /// <returns>The accessors, or null for another kind of item.</returns>
    private static PositionAccessors? FindShape(IPlottable plottable) => plottable switch
    {
        Arrow arrow => new(
            () => arrow.Base,
            to =>
            {
                var tip = to.WithDelta(arrow.Tip.X - arrow.Base.X, arrow.Tip.Y - arrow.Base.Y);
                arrow.Base = to;
                arrow.Tip = tip;
            }),
        Ellipse ellipse => new(() => ellipse.Center, to => ellipse.Center = to),
        ImageMarker marker => new(() => marker.Location, to => marker.Location = to),
        Marker marker => new(
            () => new(marker.X, marker.Y),
            to =>
            {
                marker.X = to.X;
                marker.Y = to.Y;
            }),
        Text text => new(() => text.Location, to => text.Location = to),
        _ => null,
    };
}
