// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.AxisRules;

/// <summary>Constrains axes to at least the specified boundary limits.</summary>
/// <param name="horizontalAxis">The horizontal axis to constrain.</param>
/// <param name="verticalAxis">The vertical axis to constrain.</param>
/// <param name="limits">The minimum axis limits.</param>
[System.Diagnostics.DebuggerDisplay("MinimumBoundary: {Limits}")]
public class MinimumBoundary(IXAxis horizontalAxis, IYAxis verticalAxis, AxisLimits limits) : IAxisRule
{
    /// <summary>The horizontal axis constrained by this rule.</summary>
    private readonly IXAxis _horizontalAxis = horizontalAxis;

    /// <summary>The vertical axis constrained by this rule.</summary>
    private readonly IYAxis _verticalAxis = verticalAxis;

    /// <summary>Gets or sets the minimum limits for the axes.</summary>
    public AxisLimits Limits { get; set; } = limits;

    /// <summary>Applies the minimum boundary to both configured axes.</summary>
    /// <param name="rp">The render pack containing the plot state.</param>
    /// <param name="beforeLayout">Whether the rule runs before layout.</param>
    public void Apply(RenderPack rp, bool beforeLayout)
    {
        var horizontalLimits = Limits.XRange;
        var verticalLimits = Limits.YRange;
        AxisBoundary.Adjust(_horizontalAxis, in horizontalLimits, false);
        AxisBoundary.Adjust(_verticalAxis, in verticalLimits, false);
    }
}
