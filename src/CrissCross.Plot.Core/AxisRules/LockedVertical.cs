// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.AxisRules;

/// <summary>Locks the minimum and maximum coordinates of a vertical axis.</summary>
/// <param name="verticalAxis">The vertical axis to constrain.</param>
/// <param name="minimumY">The fixed minimum coordinate.</param>
/// <param name="maximumY">The fixed maximum coordinate.</param>
[System.Diagnostics.DebuggerDisplay("LockedVertical: {YAxis}")]
public class LockedVertical(IYAxis verticalAxis, double minimumY, double maximumY) : IAxisRule
{
    /// <summary>Gets the vertical axis constrained by this rule.</summary>
    public IYAxis YAxis { get; } = verticalAxis;

    /// <summary>Gets or sets the fixed minimum coordinate.</summary>
    public double YMin { get; set; } = minimumY;

    /// <summary>Gets or sets the fixed maximum coordinate.</summary>
    public double Max { get; set; } = maximumY;

    /// <summary>Applies this rule by setting the vertical axis range.</summary>
    /// <param name="rp">The render pack containing the plot state.</param>
    /// <param name="beforeLayout">Whether the rule runs before layout.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Apply(RenderPack rp, bool beforeLayout) => YAxis.Range = new(YMin, Max);
}
