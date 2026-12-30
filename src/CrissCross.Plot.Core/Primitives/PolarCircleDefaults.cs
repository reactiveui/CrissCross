// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>The starting settings of any <see cref="IPolarAxisCircle"/>.</summary>
public static class PolarCircleDefaults
{
    /// <summary>The sweep of a whole circle, in degrees.</summary>
    private const int FullSweepDegrees = 360;

    /// <summary>The distance of the label from the circle, in pixels.</summary>
    private const float LabelOffsetX = 3;

    /// <summary>The opacity of the circle's line.</summary>
    private const float LineAlpha = 0.5F;

    /// <summary>Gets the sweep of a whole circle.</summary>
    public static Angle Sweep => Angle.FromDegrees(FullSweepDegrees);

    /// <summary>Makes the label style of a new circle.</summary>
    /// <returns>A new style.</returns>
    public static LabelStyle CreateLabelStyle() => new() { Alignment = Alignment.LowerLeft, OffsetX = LabelOffsetX, };

    /// <summary>Makes the line style of a new circle.</summary>
    /// <returns>A new style.</returns>
    public static LineStyle CreateLineStyle() => new() { Width = 1, Color = Colors.Black.WithAlpha(LineAlpha), };

    /// <summary>Draws the label of a circle of a round chart.</summary>
    /// <param name="rp">The render.</param>
    /// <param name="paint">The paint.</param>
    /// <param name="axes">The axes of the chart.</param>
    /// <param name="circle">The circle.</param>
    /// <param name="at">Where the label goes, in the coordinates of the chart.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void RenderLabel(RenderPack rp, Paint paint, IAxes axes, IPolarAxisCircle circle, Coordinates at) =>
        circle.LabelStyle.Render(rp.Canvas, axes.GetPixel(at), paint, circle.LabelText);
}
