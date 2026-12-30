// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables;

/// <summary>Provides common rendering and label behavior for axis lines.</summary>
[System.Diagnostics.DebuggerDisplay("AxisLine: {IsVisible}")]
public abstract partial class AxisLine : IAxisLine
{
    /// <summary>Gets or sets whether the axis line is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the text displayed by the line.</summary>
    public string Text { get => LabelText; set => LabelText = value; }

    /// <summary>Gets the axis limits contributed by this line.</summary>
    /// <returns>The limits for the axes.</returns>
    public abstract AxisLimits GetAxisLimits();

    /// <summary>Renders this line.</summary>
    /// <param name="rp">The render pack to draw into.</param>
    public abstract void Render(RenderPack rp);

    /// <summary>Renders this line after other plot content.</summary>
    /// <param name="rp">The render pack to draw into.</param>
    public abstract void RenderLast(RenderPack rp);
}
