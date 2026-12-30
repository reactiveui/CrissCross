// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.LayoutEngines;

/// <summary>Measures and stacks the panels around a data area, for any <see cref="ILayoutEngine"/>.</summary>
public static class LayoutPanels
{
    /// <summary>Measures every panel, keeping each size within the panel's limits.</summary>
    /// <param name="panels">The panels to measure.</param>
    /// <param name="paint">The paint used to measure text.</param>
    /// <returns>The size of each panel.</returns>
    public static Dictionary<IPanel, float> Measure(IEnumerable<IPanel> panels, Paint paint)
    {
        ArgumentExceptionHelper.ThrowIfNull(panels);

        Dictionary<IPanel, float> measuredPanels = new();
        foreach (var panel in panels)
        {
            // A panel with equal limits has a fixed size, so it is not asked to measure itself.
            measuredPanels[panel] = ExactComparison.AreSameValue(panel.MinimumSize, panel.MaximumSize)
                ? panel.MinimumSize
                : NumericConversion.Clamp(panel.Measure(paint), panel.MinimumSize, panel.MaximumSize);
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

        float left = 0;
        float right = 0;
        float bottom = 0;
        float top = 0;
        Dictionary<IPanel, float> panelOffsets = new();
        foreach (var panel in panels)
        {
            var size = panelSizes[panel];
            switch (panel.Edge)
            {
                case Edge.Left:
                {
                    panelOffsets[panel] = left;
                    left += size;
                    break;
                }

                case Edge.Right:
                {
                    panelOffsets[panel] = right;
                    right += size;
                    break;
                }

                case Edge.Bottom:
                {
                    panelOffsets[panel] = bottom;
                    bottom += size;
                    break;
                }

                case Edge.Top:
                {
                    panelOffsets[panel] = top;
                    top += size;
                    break;
                }

                default:
                {
                    throw new ArgumentOutOfRangeException(nameof(panels), panel.Edge, "Unsupported panel edge.");
                }
            }
        }

        return panelOffsets;
    }
}
