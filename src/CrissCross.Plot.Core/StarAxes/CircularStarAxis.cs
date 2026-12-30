// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.StarAxes;

/// <summary>A star axis with circular rings.</summary>
[System.Diagnostics.DebuggerDisplay("CircularStarAxis: {LineStyle}")]
public partial class CircularStarAxis : ISpokedStarAxis
{
    /// <summary>The radius of each ring as a share of the outer ring.</summary>
    private static readonly float[] RingShares = [0.25F, 0.5F, 1];
}
