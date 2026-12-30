// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.AxisPanels;

/// <summary>A vertical axis that always shows the range of another.</summary>
[System.Diagnostics.DebuggerDisplay("MirroredYAxis: {Edge}")]
public sealed partial class MirroredYAxis : IYAxis, IStandardAxis
{
    /// <summary>The edge the axis is on.</summary>
    private readonly Edge _edge;

    /// <summary>The axis whose range is shown.</summary>
    private readonly IYAxis _axis;

    /// <summary>Initializes a new instance of the <see cref="MirroredYAxis"/> class.</summary>
    /// <param name="axis">The axis whose range is shown.</param>
    /// <param name="edge">The edge to draw on, or null for the edge of that axis.</param>
    public MirroredYAxis(IYAxis axis, Edge? edge)
    {
        ArgumentExceptionHelper.ThrowIfNull(axis);
        _axis = axis;
        _edge = edge ?? axis.Edge;
        TickGenerator = axis.TickGenerator;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Render(RenderPack rp, float size, float offset) => StandardAxisRules.RenderVertical(this, rp, size, offset);
}
