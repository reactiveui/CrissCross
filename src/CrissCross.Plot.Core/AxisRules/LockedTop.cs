// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.AxisRules;

/// <summary>Locks the maximum coordinate of a vertical axis.</summary>
/// <param name="verticalAxis">The vertical axis to constrain.</param>
/// <param name="maximumY">The fixed maximum coordinate.</param>
[System.Diagnostics.DebuggerDisplay("LockedTop: {YAxis}")]
public class LockedTop(IYAxis verticalAxis, double maximumY) : IAxisRule
{
    /// <summary>The fixed maximum coordinate.</summary>
    private readonly double _maximumCoordinate = maximumY;

    /// <summary>Gets the vertical axis constrained by this rule.</summary>
    public IYAxis YAxis { get; } = verticalAxis;

    /// <summary>Applies this rule by setting the vertical axis maximum.</summary>
    /// <param name="rp">The render pack containing the plot state.</param>
    /// <param name="beforeLayout">Whether the rule runs before layout.</param>
    public void Apply(RenderPack rp, bool beforeLayout) => YAxis.Max = _maximumCoordinate;
}
