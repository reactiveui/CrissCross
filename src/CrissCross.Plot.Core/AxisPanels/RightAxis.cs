// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.AxisPanels;

/// <summary>The vertical axis right of the data.</summary>
[System.Diagnostics.DebuggerDisplay("RightAxis: {Edge}")]
public partial class RightAxis : IYAxis, IStandardAxis
{
    /// <inheritdoc/>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets the edge the axis is on.</summary>
    public virtual Edge Edge => Edge.Right;
}
