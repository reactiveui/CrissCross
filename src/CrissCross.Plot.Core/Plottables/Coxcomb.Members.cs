// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Plottables;

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class Coxcomb
{
    /// <summary>Gets or sets whether this plot is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the rotation applied to the slices.</summary>
    public Angle Rotation { get; set; } = Angle.FromDegrees(PieRules.DefaultRotationDegrees);

    /// <summary>Gets the legend items for the slices.</summary>
    public IEnumerable<LegendItem> LegendItems => PieRules.GetLegendItems(Slices);

    /// <summary>Gets or sets the line color.</summary>
    public Color LineColor { get => LineStyle.Color; set => LineStyle.Color = value; }

    /// <summary>Gets or sets the line pattern.</summary>
    public LinePattern LinePattern { get => LineStyle.Pattern; set => LineStyle.Pattern = value; }

    /// <summary>Gets or sets the line style.</summary>
    public LineStyle LineStyle { get; set; } = new() { Width = 1 };

    /// <summary>Gets or sets the line width.</summary>
    public float LineWidth { get => LineStyle.Width; set => LineStyle.Width = value; }

    /// <summary>Gets or sets the padding around the plot.</summary>
    public double Padding { get; set; } = 0.2;

    /// <summary>Gets or sets the distance of slice labels from the center.</summary>
    public double SliceLabelDistance { get; set; } = 1.2;

    /// <summary>Gets or sets the slices displayed by this plot.</summary>
    public IList<PieSlice> Slices { get; } = slices;

    /// <summary>Gets or sets whether axis limits are adjusted to keep circles round.</summary>
    public bool ManageAxisLimits { get; set; } = true;

    /// <summary>Adds a square-axis rule to the plot when one is not already configured.</summary>
    /// <param name="plot">The plot whose axis rules are updated.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public virtual void UpdateAxisLimits(Plot plot) => SquareAxisRules.Add(plot, Axes);
}
