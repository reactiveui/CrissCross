// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Rendering.RenderActions;

/// <summary>Regenerates ticks on the distinct axes used by a plot's plottables.</summary>
public class RegenerateTicks : IRenderAction
{
    /// <summary>Regenerates horizontal and vertical ticks for the plot.</summary>
    /// <param name="rp">The render pack containing the plot and its data-area dimensions.</param>
    public void Render(RenderPack rp)
    {
        IXAxis? firstXAxis = null;
        HashSet<IXAxis>? otherXAxes = null;
        foreach (var plottable in rp.Plot.PlottableList)
        {
            var horizontalAxis = plottable.Axes.XAxis;
            if (IsNew(horizontalAxis, ref firstXAxis, ref otherXAxes))
            {
                horizontalAxis.RegenerateTicks(rp.DataRect.Width, rp.Paint);
            }
        }

        IYAxis? firstYAxis = null;
        HashSet<IYAxis>? otherYAxes = null;
        foreach (var plottable in rp.Plot.PlottableList)
        {
            var verticalAxis = plottable.Axes.YAxis;
            if (IsNew(verticalAxis, ref firstYAxis, ref otherYAxes))
            {
                verticalAxis.RegenerateTicks(rp.DataRect.Height, rp.Paint);
            }
        }
    }

    /// <summary>Checks whether an axis was not seen before. Most plots use one axis each way, which needs no set.</summary>
    /// <typeparam name="T">The type of the axis.</typeparam>
    /// <param name="axis">The axis.</param>
    /// <param name="first">The first axis seen.</param>
    /// <param name="others">The other axes seen, or <see langword="null"/> while there are none.</param>
    /// <returns>Whether it is new.</returns>
    internal static bool IsNew<T>(T axis, ref T? first, ref HashSet<T>? others)
        where T : class
    {
        if (first is null)
        {
            first = axis;
            return true;
        }

        if (first.Equals(axis))
        {
            return false;
        }

        others ??= [];
        return others.Add(axis);
    }
}
