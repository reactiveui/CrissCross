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

/// <summary>The names and label colors of the Y axes of a chart.</summary>
/// <param name="YNames">The axis names.</param>
/// <param name="HexColors">The label colors as hexadecimal color codes.</param>
[System.Diagnostics.DebuggerDisplay("YAxisLabels: {ToString(),nq}")]
public readonly record struct YAxisLabels(IList<string> YNames, IList<string> HexColors)
{
    /// <summary>Gets a value indicating whether there is at least one axis name and one color.</summary>
    public bool IsComplete => YNames is { Count: > 0 } && HexColors is { Count: > 0 };
}
