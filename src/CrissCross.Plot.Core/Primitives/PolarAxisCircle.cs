// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>A polar axis tick that describes a circle centered at the origin and includes rendering styles.</summary>
/// <param name="radius">The radius of the circle.</param>
[System.Diagnostics.DebuggerDisplay("PolarAxisCircle: {Radius}")]
public class PolarAxisCircle(double radius) : IPolarAxisCircle
{
    /// <summary>Gets or sets the radius of the circle.</summary>
    public double Radius { get; set; } = radius;

    /// <summary>Gets or sets the center of the circle.</summary>
    public Coordinates Origin { get; set; }

    /// <summary>Gets or sets the starting angle of the arc.</summary>
    public Angle StartAngle { get; set; } = Angle.FromDegrees(0);

    /// <summary>Gets or sets the sweep angle of the arc.</summary>
    public Angle SweepAngle { get; set; } = PolarCircleDefaults.Sweep;

    /// <summary>Gets or sets the label style.</summary>
    public LabelStyle LabelStyle { get; set; } = PolarCircleDefaults.CreateLabelStyle();

    /// <summary>Gets or sets the label text.</summary>
    public string LabelText { get; set; } = string.Empty;

    /// <summary>Gets or sets the label angle.</summary>
    public Angle LabelAngle { get; set; } = Angle.FromDegrees(0);

    /// <summary>Gets or sets the circle line style.</summary>
    public LineStyle LineStyle { get; set; } = PolarCircleDefaults.CreateLineStyle();

    /// <summary>Gets or sets the width of the circle line.</summary>
    public float LineWidth
    {
        get => LineStyle.Width;
        set => LineStyle.Width = value;
    }

    /// <summary>Gets or sets the pattern of the circle line.</summary>
    public LinePattern LinePattern
    {
        get => LineStyle.Pattern;
        set => LineStyle.Pattern = value;
    }

    /// <summary>Gets or sets the color of the circle line.</summary>
    public Color LineColor
    {
        get => LineStyle.Color;
        set => LineStyle.Color = value;
    }
}
