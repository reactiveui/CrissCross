// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.AxisRules;

/// <summary>Locks the minimum and maximum coordinates of a horizontal axis.</summary>
/// <param name="horizontalAxis">The horizontal axis to constrain.</param>
/// <param name="minimumX">The fixed minimum coordinate.</param>
/// <param name="maximumX">The fixed maximum coordinate.</param>
[System.Diagnostics.DebuggerDisplay("LockedHorizontal: {XAxis}")]
public class LockedHorizontal(IXAxis horizontalAxis, double minimumX, double maximumX) : IAxisRule
{
    /// <summary>Gets the horizontal axis constrained by this rule.</summary>
    public IXAxis XAxis { get; } = horizontalAxis;

    /// <summary>Gets or sets the fixed minimum coordinate.</summary>
    public double XMin { get; set; } = minimumX;

    /// <summary>Gets or sets the fixed maximum coordinate.</summary>
    public double XMax { get; set; } = maximumX;

    /// <summary>Applies this rule by setting the horizontal axis range.</summary>
    /// <param name="rp">The render pack containing the plot state.</param>
    /// <param name="beforeLayout">Whether the rule runs before layout.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Apply(RenderPack rp, bool beforeLayout) => XAxis.Range = new(XMin, XMax);
}
