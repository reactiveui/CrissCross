// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.LayoutEngines;

/// <summary>Measures panels and adds the padding needed to fit them around the data area.</summary>
[System.Diagnostics.DebuggerDisplay("Automatic: {SizeForAxisPanelsWithoutData}")]
public class Automatic : ILayoutEngine
{
    /// <summary>Gets or sets the size used for axis panels when they have no data.</summary>
    public float SizeForAxisPanelsWithoutData { get; set; } = 10;

    /// <summary>Calculates a layout by measuring the plot panels.</summary>
    /// <param name="figureRect">The rectangle available for the plot.</param>
    /// <param name="plot">The plot whose panels are measured.</param>
    /// <param name="paint">The paint object used to measure panel contents.</param>
    /// <returns>The calculated layout.</returns>
    public Layout GetLayout(PixelRect figureRect, Plot plot, Paint paint)
    {
        // Regenerate ticks using the figure area to estimate the space required by axis panels.
        var panels = plot.Axes.CurrentPanels();

        foreach (var panel in panels)
        {
            if (panel is IXAxis horizontalAxis)
            {
                horizontalAxis.RegenerateTicks(figureRect.Width, paint);
            }

            if (panel is IYAxis verticalAxis)
            {
                verticalAxis.RegenerateTicks(figureRect.Height, paint);
            }
        }

        var (panelSizes, panelOffsets, paddingNeededForPanels) = LayoutPanels.Arrange(panels, paint, plot.LastRender.Layout);
        var dataRectWidth = Math.Max(0, figureRect.Width - paddingNeededForPanels.Horizontal);
        var dataRectHeight = Math.Max(0, figureRect.Height - paddingNeededForPanels.Vertical);
        PixelSize dataRectSize = new(dataRectWidth, dataRectHeight);
        Pixel dataRectLocation = new(paddingNeededForPanels.Left, paddingNeededForPanels.Top);
        var dataRect = new PixelRect(dataRectLocation, dataRectSize)
            .WithPan(figureRect.Left, figureRect.Top);

        return new(figureRect, dataRect, panelSizes, panelOffsets);
    }
}
