// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI && !PLOT_AVALONIA
#if PLOT_WINUI
using Microsoft.UI.Xaml;
#else
using System.Windows;
#endif

#if PLOT_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#elif PLOT_WINUI
namespace CrissCross.WinUI.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <content>How the title and the series editor of the chart are shown and hidden. WPF and WinUI share it, because
/// both hide an element by collapsing it.</content>
public partial class LiveChart
{
    /// <summary>The title that hides the title line.</summary>
    private const string HiddenTitle = " ";

    /// <summary>Shows or hides the series editor as the view model asks.</summary>
    /// <param name="viewModel">The view model of the chart.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ShowRightPropertiesPanel(LiveChartViewModel viewModel) => RightPropertiesPanel.Visibility = viewModel.RightPropertyVisibility;

    /// <summary>Shows or hides the series editor, and tells the view model.</summary>
    /// <param name="isShown">Whether the editor is shown.</param>
    private void SetRightPropertiesShown(bool isShown)
    {
        var visibility = isShown ? Visibility.Visible : Visibility.Collapsed;
        RightPropertiesPanel.Visibility = visibility;
        ViewModel!.RightPropertyVisibility = visibility;
    }

    /// <summary>Shows the title of the chart. A title of one space hides the title line.</summary>
    /// <param name="title">The title.</param>
    private void ShowTitle(string title)
    {
        ChartTitleTextBlock.Text = title;
        ChartTitleTextBlock.Visibility = title == HiddenTitle ? Visibility.Collapsed : Visibility.Visible;
    }
}
#endif
