// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;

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

/// <summary>How one series looks and whether it takes new data. Changes are announced.</summary>
public interface ISeriesAppearance : INotifyPropertyChanged
{
    /// <summary>Gets or sets the color, as a color name or a hexadecimal color code.</summary>
    string Color { get; set; }

    /// <summary>Gets or sets the width of the line.</summary>
    double LineWidth { get; set; }

    /// <summary>Gets or sets a value indicating whether the series is shown.</summary>
    bool IsVisible { get; set; }

    /// <summary>Gets or sets a value indicating whether the series ignores new data.</summary>
    bool IsPaused { get; set; }
}
