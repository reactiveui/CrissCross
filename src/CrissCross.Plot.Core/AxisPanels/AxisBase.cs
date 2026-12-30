// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.TickGenerators;

namespace CrissCross.Plot.AxisPanels;

/// <summary>A base for an axis of your own: supply the direction.</summary>
[System.Diagnostics.DebuggerDisplay("AxisBase: {Edge}")]
public abstract partial class AxisBase : IHasLabel
{
    /// <summary>Sets the color of the title, ticks and frame line.</summary>
    /// <param name="color">The color.</param>
    public void Color(Color color)
    {
        LabelStyle.ForeColor = color;
        TickLabelStyle.ForeColor = color;
        MajorTickStyle.Color = color;
        MinorTickStyle.Color = color;
        FrameLineStyle.Color = color;
    }

    /// <summary>Shows ticks at the given positions with the given labels.</summary>
    /// <param name="xs">The positions.</param>
    /// <param name="labels">The labels.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetTicks(double[] xs, string[] labels) => TickGenerator = new NumericManual(StandardAxisRules.CreateTicks(xs, labels));
}
