// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;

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

/// <summary>The rules that every plot control follows.</summary>
public static class PlotControlOperations
{
    /// <summary>Gives a control another plot and releases the plot it had.</summary>
    /// <typeparam name="TControl">The type of the plot control.</typeparam>
    /// <param name="control">The plot control.</param>
    /// <param name="multiplot">The layout that draws the plot of the control.</param>
    /// <param name="current">The plot the control shows now.</param>
    /// <param name="next">The plot to show. Passing the current plot changes nothing.</param>
    /// <param name="assign">Makes the control hold a plot.</param>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static void ReplacePlot<TControl>(TControl control, IMultiplot multiplot, CrissCross.Plot.Plot current, CrissCross.Plot.Plot next, Action<TControl, CrissCross.Plot.Plot> assign)
        where TControl : class, IPlotControl
    {
        ArgumentExceptionHelper.ThrowIfNull(control);
        ArgumentExceptionHelper.ThrowIfNull(multiplot);
        ArgumentExceptionHelper.ThrowIfNull(current);
        ArgumentExceptionHelper.ThrowIfNull(next);
        ArgumentExceptionHelper.ThrowIfNull(assign);

        if (ReferenceEquals(current, next))
        {
            return;
        }

        assign(control, next);
        next.PlotControl = control;
        multiplot.Reset(next);

        // The render thread can still reach the old plot until the multiplot has let go of it.
        current.Dispose();
    }
}
