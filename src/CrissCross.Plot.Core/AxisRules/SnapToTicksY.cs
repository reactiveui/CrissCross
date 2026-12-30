// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.AxisRules;

/// <summary>Snaps the vertical axis limits to major tick marks.</summary>
[System.Diagnostics.DebuggerDisplay("SnapToTicksY: {YAxis}")]
public class SnapToTicksY : IAxisRule
{
    /// <summary>Initializes a new instance of the <see cref="SnapToTicksY"/> class.</summary>
    /// <param name="verticalAxis">The vertical axis to constrain.</param>
    public SnapToTicksY(IYAxis verticalAxis) => YAxis = verticalAxis;

    /// <summary>Gets the vertical axis to constrain.</summary>
    public IYAxis YAxis { get; }

    /// <summary>Snaps the axis after layout when its limits have changed. An edge that another rule locks stays where it was.</summary>
    /// <param name="rp">The render pack containing the plot, axis ticks, and data rectangle.</param>
    /// <param name="beforeLayout">Whether the rule runs before layout.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Apply(RenderPack rp, bool beforeLayout) => TickSnapping.SnapAfterLayout(rp, beforeLayout, YAxis, rp.DataRect.Height);
}
