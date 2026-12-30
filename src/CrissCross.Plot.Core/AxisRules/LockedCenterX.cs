// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.AxisRules;

/// <summary>Locks the center coordinate of a horizontal axis.</summary>
/// <param name="horizontalAxis">The horizontal axis to constrain.</param>
/// <param name="centerX">The fixed center coordinate.</param>
[System.Diagnostics.DebuggerDisplay("LockedCenterX: {XAxis}")]
public class LockedCenterX(IXAxis horizontalAxis, double centerX) : IAxisRule
{
    /// <summary>The fixed center coordinate.</summary>
    private readonly double _centerCoordinate = centerX;

    /// <summary>Gets the horizontal axis constrained by this rule.</summary>
    public IXAxis XAxis { get; } = horizontalAxis;

    /// <summary>Applies this rule by panning the horizontal axis to the configured center.</summary>
    /// <param name="rp">The render pack containing the plot state.</param>
    /// <param name="beforeLayout">Whether the rule runs before layout.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Apply(RenderPack rp, bool beforeLayout) => XAxis.Range = XAxis.Range.Panned(_centerCoordinate - XAxis.Range.Center);
}
