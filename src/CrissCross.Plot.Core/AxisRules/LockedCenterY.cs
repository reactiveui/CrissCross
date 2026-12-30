// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.AxisRules;

/// <summary>Locks the center coordinate of a vertical axis.</summary>
/// <param name="verticalAxis">The vertical axis to constrain.</param>
/// <param name="centerY">The fixed center coordinate.</param>
[System.Diagnostics.DebuggerDisplay("LockedCenterY: {YAxis}")]
public class LockedCenterY(IYAxis verticalAxis, double centerY) : IAxisRule
{
    /// <summary>The fixed center coordinate.</summary>
    private readonly double _centerCoordinate = centerY;

    /// <summary>Gets the vertical axis constrained by this rule.</summary>
    public IYAxis YAxis { get; } = verticalAxis;

    /// <summary>Applies this rule by panning the vertical axis to the configured center.</summary>
    /// <param name="rp">The render pack containing the plot state.</param>
    /// <param name="beforeLayout">Whether the rule runs before layout.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Apply(RenderPack rp, bool beforeLayout) => YAxis.Range = YAxis.Range.Panned(_centerCoordinate - YAxis.Range.Center);
}
