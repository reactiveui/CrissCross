// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables;

/// <summary>Displays one or more boxes with shared styling.</summary>
[System.Diagnostics.DebuggerDisplay("BoxPlot: {IsVisible}")]
public class BoxPlot : IPlottable, IHasLegendText
{
    /// <summary>The boxes, in the order they were added.</summary>
    private readonly List<Box> _boxes = [];

    /// <summary>Gets the mutable collection of boxes in this plot.</summary>
    public IReadOnlyList<Box> Boxes => _boxes;

    /// <summary>Gets or sets whether this plot is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the axes used to render and measure this plot.</summary>
    public IAxes Axes { get; set; } = new Axes();

    /// <summary>Gets or sets the text shown for this plot in the legend.</summary>
    public string LegendText { get; set; } = string.Empty;

    /// <summary>Gets the legend items for this plot.</summary>
    public IEnumerable<LegendItem> LegendItems => LegendItem.Single(this, LegendText, Boxes[0].FillStyle);

    /// <summary>Gets or sets the fill color for all boxes.</summary>
    public Color FillColor
    {
        get => Boxes.Count > 0 ? Boxes[0].FillColor : default;
        set
        {
            for (var index = 0; index < Boxes.Count; index++)
            {
                var box = Boxes[index];
                box.FillColor = value;
            }
        }
    }

    /// <summary>Gets or sets the line color for all boxes.</summary>
    public Color LineColor
    {
        get => Boxes.Count > 0 ? Boxes[0].LineColor : default;
        set
        {
            for (var index = 0; index < Boxes.Count; index++)
            {
                var box = Boxes[index];
                box.LineColor = value;
            }
        }
    }

    /// <summary>Gets or sets the line width for all boxes.</summary>
    public float LineWidth
    {
        get => Boxes.Count > 0 ? Boxes[0].LineWidth : default;
        set
        {
            for (var index = 0; index < Boxes.Count; index++)
            {
                var box = Boxes[index];
                box.LineWidth = value;
            }
        }
    }

    /// <summary>Adds a box.</summary>
    /// <param name="box">The box.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void AddBox(Box box) => _boxes.Add(box);

    /// <summary>Adds several boxes.</summary>
    /// <param name="boxes">The boxes.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void AddBoxes(IEnumerable<Box> boxes) => _boxes.AddRange(boxes);

    /// <summary>Removes every box.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ClearBoxes() => _boxes.Clear();

    /// <summary>Gets the axis limits occupied by the boxes.</summary>
    /// <returns>The combined axis limits of the boxes.</returns>
    public AxisLimits GetAxisLimits()
    {
        ExpandingAxisLimits limits = new();

        for (var index = 0; index < Boxes.Count; index++)
        {
            var box = Boxes[index];
            limits = limits.Including(box.GetAxisLimits());
        }

        return limits.AxisLimits;
    }

    /// <summary>Renders all boxes in this plot.</summary>
    /// <param name="rp">The render context.</param>
    public virtual void Render(RenderPack rp)
    {
        for (var index = 0; index < Boxes.Count; index++)
        {
            var box = Boxes[index];
            box.Render(rp, Axes);
        }
    }
}
