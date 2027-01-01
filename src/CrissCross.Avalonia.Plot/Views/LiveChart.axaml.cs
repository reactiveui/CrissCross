// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
#if REACTIVE_SHIM
using ReactiveUI.Avalonia.Reactive;
#else
using ReactiveUI.Avalonia;
#endif
using CrissCross.Plot;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>Provides the interactive Avalonia live chart.</summary>
[System.Diagnostics.DebuggerDisplay("LiveChart: {First}")]
public partial class LiveChart : ReactiveUserControl<LiveChartViewModel>
{
    /// <summary>The title that hides the title line.</summary>
    private const string HiddenTitle = " ";

    /// <summary>The axis line the user is dragging, or <see langword="null"/> when no drag is active.</summary>
    private IAxisLine? _plottableBeingDragged;

    /// <summary>Initializes a new instance of the <see cref="LiveChart"/> class.</summary>
    public LiveChart()
    {
        InitializeComponent();
        PlotSettings.Click += PlotSettings_Click;
        LayoutRoot.AddHandler(PointerReleasedEvent, IndexText_MouseUp);
        MainChartGrid.AddHandler(PointerPressedEvent, MainChartGrid_MouseDown, RoutingStrategies.Tunnel);
        MainChartGrid.PointerReleased += MainChartGrid_MouseUp;
        MainChartGrid.PointerMoved += MainChartGrid_MouseMove;
        LiveChartViewModel viewModel = new(MainChartGrid);
        ToolTip.SetShowDelay(viewModel.AvaPlot1vm!, 0);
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

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (_state.ReactivePlotConnection is not null)
        {
            return;
        }

        RefreshReactivePlotSources();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        DisposeReactivePlotConnection();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>Opens or closes the plot settings.</summary>
    /// <param name="sender">The settings button.</param>
    /// <param name="e">The click event.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void PlotSettings_Click(object? sender, RoutedEventArgs e) => OpenPlotSettings();

    /// <summary>Opens the editor of the series whose legend entry was clicked, or closes it on a second click.</summary>
    /// <param name="sender">The element that raised the event.</param>
    /// <param name="e">The pointer data.</param>
    private void IndexText_MouseUp(object? sender, PointerReleasedEventArgs e)
    {
        if (e.Source is not TextBlock { DataContext: IPlottableUI item })
        {
            return;
        }

        ToggleSelectedSetting(item.ChartSettings);
    }

    /// <summary>Shows or hides the series editor as the view model asks.</summary>
    /// <param name="viewModel">The view model of the chart.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ShowRightPropertiesPanel(LiveChartViewModel viewModel) => RightPropertiesPanel.IsVisible = viewModel.RightPropertyVisibility;

    /// <summary>Shows or hides the series editor, and tells the view model.</summary>
    /// <param name="isShown">Whether the editor is shown.</param>
    private void SetRightPropertiesShown(bool isShown)
    {
        RightProperties.IsVisible = isShown;
        ViewModel!.RightPropertyVisibility = isShown;
    }

    /// <summary>Shows the title of the chart. A title of one space hides the title line.</summary>
    /// <param name="title">The title.</param>
    private void ShowTitle(string title)
    {
        ChartTitleTextBlock.Text = title;
        ChartTitleTextBlock.IsVisible = title != HiddenTitle;
    }

    /// <summary>Copies the point limit of the view model to the properties of the chart.</summary>
    /// <param name="viewModel">The view model of the chart.</param>
    private void TakePointLimit(LiveChartViewModel viewModel)
    {
        UseFixedNumberOfPoints = viewModel.UseFixedNumberOfPoints;
        NumberPointsPlotted = viewModel.NumberPointsPlotted;
    }
}
