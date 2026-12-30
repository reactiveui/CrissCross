// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>A WPF control that shows a live chart with its title, legends and settings panels.</summary>
[System.Diagnostics.DebuggerDisplay("LiveChart: {First}")]
[SupportedOSPlatform("windows")]
public partial class LiveChart : ReactiveUserControl<LiveChartViewModel>
{
    /// <summary>The duration used for the plot coordinate hover tooltip.</summary>
    private const int HoverTooltipDurationMilliseconds = 60_000;

    /// <summary>Initializes a new instance of the <see cref="LiveChart"/> class.</summary>
    public LiveChart()
    {
        InitializeComponent();
        LiveChartViewModel viewModel = new(MainChartGrid);
        ToolTipService.SetInitialShowDelay(viewModel.WpfPlot1vm!, 0);
        ToolTipService.SetShowDuration(viewModel.WpfPlot1vm!, HoverTooltipDurationMilliseconds);
        AttachViewModel(viewModel);
    }

    /// <summary>Gets the right properties panel.</summary>
    public RightPropertiesView RightPropertiesPanel => RightProperties;

    /// <summary>Gets the chart title text block.</summary>
    public TextBlock ChartTitleTextBlock => Title;

    /// <summary>Gets the right legend scroll viewer.</summary>
    public ScrollViewer RightLegendViewer => RightLegend;

    /// <summary>Gets the top legend scroll viewer.</summary>
    public ScrollViewer TopLegendViewer => TopLegend;

    /// <summary>Toggles the plot settings popup.</summary>
    /// <param name="sender">The settings button.</param>
    /// <param name="e">The click event.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void PlotSettings_Click(object sender, RoutedEventArgs e) => OpenPlotSettings();

    /// <summary>Opens the editor of the series whose legend entry was clicked, or closes it on a second click.</summary>
    /// <param name="sender">The legend entry.</param>
    /// <param name="e">The mouse button event.</param>
    private void IndexText_MouseUp(object sender, MouseButtonEventArgs e)
    {
        if (sender is not TextBlock { DataContext: IPlottableUI item })
        {
            return;
        }

        ToggleSelectedSetting(item.ChartSettings);
    }

    /// <summary>Copies the point limit of the view model to the properties of the chart, without replacing a binding on them.</summary>
    /// <param name="viewModel">The view model of the chart.</param>
    private void TakePointLimit(LiveChartViewModel viewModel)
    {
        SetCurrentValue(UseFixedNumberOfPointsProperty, viewModel.UseFixedNumberOfPoints);
        SetCurrentValue(NumberPointsPlottedProperty, viewModel.NumberPointsPlotted);
    }
}
