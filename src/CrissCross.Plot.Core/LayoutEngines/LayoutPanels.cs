// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.LayoutEngines;

/// <summary>Measures and stacks the panels around a data area, for any <see cref="ILayoutEngine"/>.</summary>
public static class LayoutPanels
{
    /// <summary>The most panels whose sizes are held on the stack while they are arranged.</summary>
    private const int MaximumStackPanels = 32;

    /// <summary>Measures every panel, keeping each size within the panel's limits.</summary>
    /// <param name="panels">The panels to measure.</param>
    /// <param name="paint">The paint used to measure text.</param>
    /// <returns>The size of each panel.</returns>
    public static Dictionary<IPanel, float> Measure(IEnumerable<IPanel> panels, Paint paint)
    {
        ArgumentExceptionHelper.ThrowIfNull(panels);

        Dictionary<IPanel, float> measuredPanels = [with(capacity: panels is IReadOnlyCollection<IPanel> known ? known.Count : 0)];
        foreach (var panel in panels)
        {
            measuredPanels[panel] = MeasureOne(panel, paint);
        }

        return measuredPanels;
    }

    /// <summary>Gets the rectangle of a panel beside the data area.</summary>
    /// <param name="edge">The edge of the data area the panel sits on.</param>
    /// <param name="dataRect">The data area.</param>
    /// <param name="size">The thickness of the panel.</param>
    /// <param name="offset">The distance from the data area to the panel.</param>
    /// <returns>The rectangle of the panel.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The edge is none of the four.</exception>
    public static PixelRect GetRect(Edge edge, PixelRect dataRect, float size, float offset) => edge switch
    {
        Edge.Left => new(
            left: dataRect.Left - size - offset,
            right: dataRect.Left - offset,
            bottom: dataRect.Bottom,
            top: dataRect.Top),
        Edge.Right => new(
            left: dataRect.Right + offset,
            right: dataRect.Right + size + offset,
            bottom: dataRect.Bottom,
            top: dataRect.Top),
        Edge.Bottom => new(
            left: dataRect.Left,
            right: dataRect.Right,
            bottom: dataRect.Bottom + size + offset,
            top: dataRect.Bottom + offset),
        Edge.Top => new(
            left: dataRect.Left,
            right: dataRect.Right,
            bottom: dataRect.Top - offset,
            top: dataRect.Top - size - offset),
        _ => throw new ArgumentOutOfRangeException(nameof(edge), edge, "Unknown plot edge."),
    };

    /// <summary>Gets how far each panel sits from the data area, stacking the panels of each edge in order.</summary>
    /// <param name="panels">The panels to stack.</param>
    /// <param name="panelSizes">The size of each panel.</param>
    /// <returns>The offset of each panel.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A panel has an edge that is none of the four.</exception>
    public static Dictionary<IPanel, float> GetOffsets(IEnumerable<IPanel> panels, Dictionary<IPanel, float> panelSizes)
    {
        ArgumentExceptionHelper.ThrowIfNull(panels);
        ArgumentExceptionHelper.ThrowIfNull(panelSizes);

        PixelPadding used = new(0);
        Dictionary<IPanel, float> panelOffsets = [with(capacity: panelSizes.Count)];
        foreach (var panel in panels)
        {
            panelOffsets[panel] = Stack(ref used, panel.Edge, panelSizes[panel]);
        }

        return panelOffsets;
    }

    /// <summary>Measures and stacks the panels of a plot. Sizes and offsets equal to those of the last drawing are the same dictionaries.</summary>
    /// <param name="panels">The panels, from the data area outward.</param>
    /// <param name="paint">The paint used to measure text.</param>
    /// <param name="last">The layout of the last drawing, or an empty one.</param>
    /// <returns>The arranged panels.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A panel has an edge that is none of the four.</exception>
    internal static PanelArrangement Arrange(IPanel[] panels, Paint paint, in Layout last)
    {
        Span<float> sizes = panels.Length <= MaximumStackPanels ? stackalloc float[MaximumStackPanels] : new float[panels.Length];
        for (var index = 0; index < panels.Length; index++)
        {
            sizes[index] = MeasureOne(panels[index], paint);
        }

        var keptSizes = Keep(panels, sizes, last.PanelSizes);
        PixelPadding used = new(0);
        for (var index = 0; index < panels.Length; index++)
        {
            // The sizes are only needed until here, so the offsets take their places.
            sizes[index] = Stack(ref used, panels[index].Edge, sizes[index]);
        }

        return new(keptSizes, Keep(panels, sizes, last.PanelOffsets), used);
    }

    /// <summary>Gets a value for each panel, as the held dictionary when it has the same ones.</summary>
    /// <param name="panels">The panels.</param>
    /// <param name="values">A value for each panel, and maybe unused ones after them.</param>
    /// <param name="held">The dictionary to keep, or <see langword="null"/>.</param>
    /// <returns>The held dictionary, or a new one.</returns>
    internal static Dictionary<IPanel, float> Keep(IPanel[] panels, ReadOnlySpan<float> values, Dictionary<IPanel, float>? held)
    {
        if (held is not null && Holds(held, panels, values))
        {
            return held;
        }

        Dictionary<IPanel, float> changed = [with(capacity: panels.Length)];
        for (var index = 0; index < panels.Length; index++)
        {
            changed[panels[index]] = values[index];
        }

        return changed;
    }

    /// <summary>Checks whether a dictionary has exactly these panels and values.</summary>
    /// <param name="held">The dictionary.</param>
    /// <param name="panels">The panels.</param>
    /// <param name="values">A value for each panel.</param>
    /// <returns><see langword="true"/> if nothing differs.</returns>
    private static bool Holds(Dictionary<IPanel, float> held, IPanel[] panels, ReadOnlySpan<float> values)
    {
        if (held.Count != panels.Length)
        {
            return false;
        }

        for (var index = 0; index < panels.Length; index++)
        {
            if (!held.TryGetValue(panels[index], out var value) || !ExactComparison.AreSameValue(value, values[index]))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Measures a panel, keeping its size within its limits. One with equal limits has a fixed size, so it is not asked to measure itself.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="paint">The paint used to measure text.</param>
    /// <returns>The size.</returns>
    private static float MeasureOne(IPanel panel, Paint paint) =>
        ExactComparison.AreSameValue(panel.MinimumSize, panel.MaximumSize)
            ? panel.MinimumSize
            : NumericConversion.Clamp(panel.Measure(paint), panel.MinimumSize, panel.MaximumSize);

    /// <summary>Puts a panel outside the panels that are already on its edge.</summary>
    /// <param name="used">The space the panels take on each edge, which grows by this one.</param>
    /// <param name="edge">The edge of the panel.</param>
    /// <param name="size">The size of the panel.</param>
    /// <returns>The offset of the panel from the data area.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The edge is none of the four.</exception>
    private static float Stack(ref PixelPadding used, Edge edge, float size)
    {
        var before = used;
        switch (edge)
        {
            case Edge.Left:
            {
                used = new(before.Left + size, before.Right, before.Bottom, before.Top);
                return before.Left;
            }

            case Edge.Right:
            {
                used = new(before.Left, before.Right + size, before.Bottom, before.Top);
                return before.Right;
            }

            case Edge.Bottom:
            {
                used = new(before.Left, before.Right, before.Bottom + size, before.Top);
                return before.Bottom;
            }

            case Edge.Top:
            {
                used = new(before.Left, before.Right, before.Bottom, before.Top + size);
                return before.Top;
            }

            default:
            {
                throw new ArgumentOutOfRangeException(nameof(edge), edge, "Unsupported panel edge.");
            }
        }
    }
}
