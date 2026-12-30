// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.AxisRules;

/// <summary>Locks the maximum coordinate of a horizontal axis.</summary>
/// <param name="horizontalAxis">The horizontal axis to constrain.</param>
/// <param name="maximumX">The fixed maximum coordinate.</param>
[System.Diagnostics.DebuggerDisplay("LockedRight: {XAxis}")]
public class LockedRight(IXAxis horizontalAxis, double maximumX) : IAxisRule
{
    /// <summary>The fixed maximum coordinate.</summary>
    private readonly double _maximumCoordinate = maximumX;

    /// <summary>Gets the horizontal axis constrained by this rule.</summary>
    public IXAxis XAxis { get; } = horizontalAxis;

    /// <summary>Applies this rule by setting the horizontal axis maximum.</summary>
    /// <param name="rp">The render pack containing the plot state.</param>
    /// <param name="beforeLayout">Whether the rule runs before layout.</param>
    public void Apply(RenderPack rp, bool beforeLayout) => XAxis.Max = _maximumCoordinate;
}
