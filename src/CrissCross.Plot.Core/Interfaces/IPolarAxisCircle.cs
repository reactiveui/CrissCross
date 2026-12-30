// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>A circle or arc of a polar axis, with a label.</summary>
public interface IPolarAxisCircle : IHasLine
{
    /// <summary>Gets or sets the radius.</summary>
    double Radius { get; set; }

    /// <summary>Gets or sets the center.</summary>
    Coordinates Origin { get; set; }

    /// <summary>Gets or sets the angle the arc starts at.</summary>
    Angle StartAngle { get; set; }

    /// <summary>Gets or sets the angle the arc covers.</summary>
    Angle SweepAngle { get; set; }

    /// <summary>Gets or sets the style of the label.</summary>
    LabelStyle LabelStyle { get; set; }

    /// <summary>Gets or sets the label text.</summary>
    string LabelText { get; set; }

    /// <summary>Gets or sets the angle the label sits at.</summary>
    Angle LabelAngle { get; set; }
}
