// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Gives each new series of a chart the next color from a fixed list, and applies the series point limits.</summary>
#if PLOT_MAUI
internal sealed partial class MauiReactivePlotAdapterFactory
#elif PLOT_AVALONIA
internal sealed partial class AvaloniaReactivePlotAdapterFactory
#elif PLOT_WINUI
internal sealed partial class WinUiReactivePlotAdapterFactory
#else
internal sealed partial class WpfReactivePlotAdapterFactory
#endif
{
    /// <summary>The default series colors, as hexadecimal values. They repeat after the last one.</summary>
    private static readonly string[] Colors =
    [
        "#377eb8",
        "#ff7f00",
        "#4daf4a",
        "#f781bf",
        "#a65628",
        "#984ea3",
        "#999999",
        "#e41a1c",];

    /// <summary>What changes as series are created.</summary>
    private ReactivePlotAdapterFactoryState _state;

    /// <summary>Applies the point limit chosen by the user to an update before the binder drops any samples.</summary>
    /// <param name="update">The incoming source update.</param>
    /// <returns>The update with the point limit of the matching series. The update comes back unchanged when no series settings match its key.</returns>
    internal ReactivePlotUpdate ConfigureUpdate(ReactivePlotUpdate update)
    {
        foreach (var settings in chart.SeriesSettings)
        {
            if (settings.Key == update.Key)
            {
                return update with { MaxPoints = settings.MaxPoints ?? update.MaxPoints };
            }
        }

        return update;
    }

    /// <summary>Takes the next color of the list, and starts over after the last one.</summary>
    /// <returns>The color, as a hexadecimal value.</returns>
    private string TakeColor()
    {
        var index = _state.ColorIndex;
        _state = _state with { ColorIndex = (index + 1) % Colors.Length };
        return Colors[index];
    }
}
