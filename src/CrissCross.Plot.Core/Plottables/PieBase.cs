// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables;

/// <summary>A base for a pie style plot of your own: supply the limits and the drawing.</summary>
[System.Diagnostics.DebuggerDisplay("PieBase: {Axes}")]
public abstract class PieBase : IPie
{
    /// <inheritdoc/>
    public IAxes Axes { get; set; } = new Axes();

    /// <inheritdoc/>
    public bool IsVisible { get; set; } = true;

    /// <inheritdoc/>
    public Angle Rotation { get; set; } = Angle.FromDegrees(PieRules.DefaultRotationDegrees);

    /// <inheritdoc/>
    public IEnumerable<LegendItem> LegendItems => PieRules.GetLegendItems(Slices);

    /// <summary>Gets or sets the line color.</summary>
    public Color LineColor { get => LineStyle.Color; set => LineStyle.Color = value; }

    /// <summary>Gets or sets the line pattern.</summary>
    public LinePattern LinePattern { get => LineStyle.Pattern; set => LineStyle.Pattern = value; }

    /// <inheritdoc/>
    public LineStyle LineStyle { get; set; } = new() { Width = 1 };

    /// <summary>Gets or sets the line width.</summary>
    public float LineWidth { get => LineStyle.Width; set => LineStyle.Width = value; }

    /// <inheritdoc/>
    public double Padding { get; set; } = 0.2;

    /// <inheritdoc/>
    public double SliceLabelDistance { get; set; } = 1.2;

    /// <inheritdoc/>
    public IList<PieSlice> Slices { get; } = [];

    /// <inheritdoc/>
    public bool ManageAxisLimits { get; set; } = true;

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public virtual void UpdateAxisLimits(Plot plot) => SquareAxisRules.Add(plot, Axes);

    /// <inheritdoc/>
    public abstract AxisLimits GetAxisLimits();

    /// <inheritdoc/>
    public abstract void Render(RenderPack rp);
}
