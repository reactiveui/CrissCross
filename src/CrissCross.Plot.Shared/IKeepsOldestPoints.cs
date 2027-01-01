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

/// <summary>
/// A series adapter whose chart holds points of its own, so it must know which of them a point limit keeps. It copies the points of an
/// update before <see cref="IReactivePlotAdapter.Apply"/> returns, so the binder lends it the lists that it keeps.
/// </summary>
internal interface IKeepsOldestPoints
{
    /// <summary>Gets or sets a value indicating whether a point limit keeps the oldest points rather than the newest.</summary>
    bool KeepsOldestPoints { get; set; }
}
