// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the options of bars, crosshairs, shapes and interactive items.</summary>
internal static class PlottableOptionCases
{
    /// <summary>The largest number tried.</summary>
    internal const int Maximum = 10;

    /// <summary>The width and height of each drawing.</summary>
    internal const int Size = 300;

    /// <summary>Draws one bar.</summary>
    /// <param name="value">Its height.</param>
    /// <param name="across">Whether it runs across.</param>
    /// <param name="change">Changes the bar.</param>
    /// <returns>The drawing.</returns>
    internal static byte[] DrawBar(int value, bool across, Action<Bar> change)
    {
        using var plot = new Plot();
        var bar = new Bar { Position = 0, Value = value, Orientation = across ? Orientation.Horizontal : Orientation.Vertical };
        change(bar);
        Bar[] bars = [bar];
        _ = plot.Add.Bars(bars);
        plot.Axes.SetLimits(-Maximum - Maximum, Maximum + Maximum, -Maximum - Maximum, Maximum + Maximum);
        return plot.GetImage(Size, Size).GetImageBytes();
    }
}
