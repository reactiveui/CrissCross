// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#elif PLOT_WINUI
namespace CrissCross.WinUI.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Holds the chart object settings of the plot lines and manages their lifetime.</summary>
/// <remarks>Access the collections on the UI thread, as thread safety is not guaranteed.</remarks>
public partial class LiveChartViewModel
{
    /// <summary>
    /// Gets the collection of chart objects representing line settings.
    /// This collection is automatically populated when plot lines are created.
    /// </summary>
    /// <remarks>
    /// <para><b>IMPORTANT NOTES:</b></para>
    /// <list type="bullet">
    /// <item><description>Items are LIVE references - changes immediately affect the chart</description></item>
    /// <item><description>Collection is CLEARED and REPOPULATED on reinitialization</description></item>
    /// <item><description>Do not hold long-term references to items - they may be disposed</description></item>
    /// <item><description>ItemName may initially be "---" until first observable emission</description></item>
    /// <item><description>Access must occur on the UI thread (not thread-safe)</description></item>
    /// <item><description>Cleared items remain owned by PlotLinesCollectionUI.</description></item>
    /// </list>
    /// <para><b>Lifecycle:</b></para>
    /// <list type="bullet">
    /// <item><description>Updated after generic plot lines are initialized.</description></item>
    /// <item><description>Items disposed only when ClearContent() is called on parent ViewModel</description></item>
    /// <item><description>Collection cleared but items remain alive during reinitialization</description></item>
    /// </list>
    /// <para><b>Usage Pattern:</b></para>
    /// <code>
    /// // Save settings before reinit
    /// var saved = Chart1.ViewModel.ChartObjectsCollection.Items
    ///     .Select(x => new { x.ItemName, x.LineWidth, x.Color }).ToList();
    ///
    /// // Reinitialize
    /// Chart1.SignalObservablesWithPoints = newData;
    ///
    /// // Restore settings
    /// foreach (var obj in Chart1.ViewModel.ChartObjectsCollection.Items)
    /// {
    ///     var s = saved.FirstOrDefault(x => x.ItemName == obj.ItemName);
    ///     if (s != null) {
    ///         obj.LineWidth = s.LineWidth;
    ///         obj.Color = s.Color;
    ///     }
    /// }
    /// </code>
    /// </remarks>
    /// <example>
    /// <code>
    /// // Access settings
    /// foreach (var obj in Chart1.ViewModel.ChartObjectsCollection.Items)
    /// {
    ///     Console.WriteLine($"{obj.ItemName}: {obj.Color}");
    ///     obj.LineWidth = 5.0; // Modify settings
    /// }
    /// </code>
    /// </example>
    public ReactiveList<ChartObjects> ChartObjectsCollection { get; private set; } = [];

    /// <summary>Gets what makes the changes to the lists that controls bind to, on the thread that made this view model.</summary>
    internal ChartListChanges ListChanges { get; } = new();

    /// <summary>Updates ChartObjectsCollection from the current plot lines.</summary>
    /// <remarks>
    /// Uses a snapshot of PlotLinesCollectionUI to avoid concurrent modification exceptions.
    /// Items are not disposed when cleared as they remain owned by PlotLinesCollectionUI.
    /// </remarks>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void UpdateChartObjectsCollection() => ListChanges.Run(ReplaceChartObjects);

    /// <summary>Puts the settings of the plot lines, in their order, in <see cref="ChartObjectsCollection"/>.</summary>
    private void ReplaceChartObjects()
    {
        List<ChartObjects> chartSettings = [];
        foreach (var plotLine in PlotLinesCollectionUI)
        {
            chartSettings.Add(plotLine.ChartSettings);
        }

        // Populate from current plot lines (snapshot to avoid concurrent modification)
        ChartObjectsCollection.ReplaceAll(chartSettings);
    }

    /// <summary>Disposes the plot lines and empties their list.</summary>
    private void DisposePlotLines()
    {
        if (PlotLinesCollectionUI.Count == 0)
        {
            return;
        }

        foreach (var element in PlotLinesCollectionUI)
        {
            element.Dispose();
        }

        PlotLinesCollectionUI.Clear();
    }

    /// <summary>Disposes the menu entries and empties the menu.</summary>
    private void DisposeControlMenu()
    {
        if (ControlMenu.Count == 0)
        {
            return;
        }

        foreach (var element in ControlMenu)
        {
            element.IsCheckedCmd?.Dispose();
            element.Dispose();
        }

        ControlMenu.Clear();
    }

    /// <summary>Disposes the menu entries that are not kept and puts the new ones in <see cref="ControlMenu"/>.</summary>
    /// <param name="next">The new entries, in order.</param>
    private void ReplaceControlMenu(ChartObjects[] next)
    {
        foreach (var item in SeriesSamples.Removed(ControlMenu, next))
        {
            item.Dispose();
        }

        ControlMenu.ReplaceAll(next);
    }
}
