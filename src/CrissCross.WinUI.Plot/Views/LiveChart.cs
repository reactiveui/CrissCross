// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
#if REACTIVE_SHIM
using ReactiveUI.Binding.Reactive.Observables;
#else
using ReactiveUI.Binding.Observables;
#endif
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
#endif
#if REACTIVELIST_REACTIVE
using AppBarButton = CrissCross.Reactive.WinUI.UI.Controls.AppBarButton;
using AppBarIcons = CrissCross.Reactive.WinUI.UI.Controls.AppBarIcons;
#else
using AppBarButton = CrissCross.WinUI.UI.Controls.AppBarButton;
using AppBarIcons = CrissCross.WinUI.UI.Controls.AppBarIcons;
#endif
using Horizontal = Microsoft.UI.Xaml.HorizontalAlignment;
using Orientation = Microsoft.UI.Xaml.Controls.Orientation;
using Vertical = Microsoft.UI.Xaml.VerticalAlignment;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <summary>
/// A live chart for WinUI: a plot with a title, a series selector, a settings button and a panel that edits one series.
/// Feed it with <see cref="ReactivePlotSources"/>.
/// </summary>
[DebuggerDisplay("LiveChart: {First}")]
public partial class LiveChart : ReactiveUserControl<LiveChartViewModel>
{
    /// <summary>The size of the title text.</summary>
    private const double TitleFontSize = 20;

    /// <summary>The space above the settings button.</summary>
    private const double SettingsButtonTop = 20;

    /// <summary>The space around a check box of the series selector.</summary>
    private const double LegendCheckBoxMargin = 5;

    /// <summary>The title above the chart.</summary>
    private readonly TextBlock _title = new()
    {
        HorizontalAlignment = Horizontal.Center,
        FontFamily = new("Arial"),
        FontSize = TitleFontSize,
        FontWeight = FontWeights.Bold,
        Foreground = Brushes.White,
        Text = "Title",
        TextWrapping = TextWrapping.Wrap,
    };

    /// <summary>The rows of the series selector above the chart.</summary>
    private readonly StackPanel _topLegendRows = new() { Orientation = Orientation.Horizontal };

    /// <summary>The rows of the series selector beside the chart.</summary>
    private readonly StackPanel _rightLegendRows = new();

    /// <summary>The series selector above the chart.</summary>
    private readonly ScrollViewer _topLegend = new() { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto };

    /// <summary>The series selector beside the chart.</summary>
    private readonly ScrollViewer _rightLegend = new() { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };

    /// <summary>The panel that edits one series.</summary>
    private readonly RightPropertiesView _rightProperties = new() { Visibility = Visibility.Collapsed };

    /// <summary>The grid that holds the plot control.</summary>
    private readonly Grid _mainChartGrid = new() { Name = "MainChartGrid" };

    /// <summary>The area that holds the plot, the settings button and, while it is open, the settings popup.</summary>
    private readonly Grid _chartArea = new();

    /// <summary>The column beside the plot, whose width is <see cref="RightWidth"/>.</summary>
    private readonly ColumnDefinition _rightColumn = new() { Width = new(0) };

    /// <summary>The button that opens the plot settings.</summary>
    private readonly AppBarButton _plotSettings = new()
    {
        Icon = AppBarIcons.Md_cog,
        HorizontalAlignment = Horizontal.Left,
        VerticalAlignment = Vertical.Top,
        Margin = new(0, SettingsButtonTop, 0, 0),
    };

    /// <summary>The subscriptions of the rows of the series selectors, replaced each time the rows are made again.</summary>
    private readonly CompositeDisposable _legendSubscriptions = [];

    /// <summary>Initializes a new instance of the <see cref="LiveChart"/> class.</summary>
    public LiveChart()
    {
        Content = BuildContent();
        LiveChartViewModel viewModel = new(_mainChartGrid);
        AttachViewModel(viewModel);
        FollowSeries(viewModel);
        _ = RegisterPropertyChangedCallback(RightWidthProperty, static (sender, _) => ((LiveChart)sender)._rightColumn.Width = ((LiveChart)sender).RightWidth);
    }

    /// <summary>Gets the panel that edits one series.</summary>
    public RightPropertiesView RightPropertiesPanel => _rightProperties;

    /// <summary>Gets the title above the chart.</summary>
    public TextBlock ChartTitleTextBlock => _title;

    /// <summary>Gets the series selector beside the chart.</summary>
    public ScrollViewer RightLegendViewer => _rightLegend;

    /// <summary>Gets the series selector above the chart.</summary>
    public ScrollViewer TopLegendViewer => _topLegend;

    /// <summary>Gets the button that opens the plot settings.</summary>
    public AppBarButton PlotSettings => _plotSettings;

    /// <summary>
    /// Makes one row of a series selector: a check box that shows and hides the series, and a button with its name
    /// that opens the panel that edits it. The name is a button so that the keyboard and a screen reader can use it.
    /// </summary>
    /// <param name="item">The series.</param>
    /// <param name="select">Opens or closes the panel that edits the series.</param>
    /// <param name="subscriptions">Takes the subscription that keeps the row up to date.</param>
    /// <returns>The row.</returns>
    internal static StackPanel CreateLegendRow(IPlottableUI item, Action<ChartObjects> select, CompositeDisposable subscriptions)
    {
        var settings = item.ChartSettings;
        CheckBox visible = new() { Margin = new(LegendCheckBoxMargin), MinWidth = 0 };
        Button name = new() { VerticalAlignment = Vertical.Center, Padding = new(0), BorderThickness = new(0), Background = Brushes.Transparent };
        void Update()
        {
            var text = settings.ItemName ?? string.Empty;
            visible.IsChecked = settings.IsChecked;
            visible.Background = Brushes.Of(settings.Color);
            name.Content = text;
            AutomationProperties.SetName(visible, text);
        }

        Update();
        RoutedEventHandler toggled = (_, _) => settings.IsChecked = visible.IsChecked == true;
        visible.Checked += toggled;
        visible.Unchecked += toggled;
        name.Click += (_, _) => select(settings);
        System.ComponentModel.PropertyChangedEventHandler changed = (_, _) => Update();
        settings.PropertyChanged += changed;
        subscriptions.Add(Disposable.Create(
            new HandlerOf<ChartObjects, System.ComponentModel.PropertyChangedEventHandler>(settings, changed),
            static added => added.Source.PropertyChanged -= added.Handler));

        StackPanel row = new() { Orientation = Orientation.Horizontal };
        row.Children.Add(visible);
        row.Children.Add(name);
        return row;
    }

    /// <summary>Makes the content of the control.</summary>
    /// <returns>The root of the content.</returns>
    private Grid BuildContent()
    {
        Grid root = new() { Name = "LayoutRoot" };
        root.RowDefinitions.Add(new() { Height = GridLength.Auto });
        root.RowDefinitions.Add(new() { Height = GridLength.Auto });
        root.RowDefinitions.Add(new());
        root.ColumnDefinitions.Add(new());
        root.ColumnDefinitions.Add(new() { Width = GridLength.Auto });
        root.ColumnDefinitions.Add(new() { Width = GridLength.Auto });

        Grid.SetColumnSpan(_title, root.ColumnDefinitions.Count);
        root.Children.Add(_title);

        _topLegend.Content = _topLegendRows;
        Grid.SetRow(_topLegend, 1);
        root.Children.Add(_topLegend);

        _rightLegend.Content = _rightLegendRows;
        Grid.SetRow(_rightLegend, root.RowDefinitions.Count - 1);
        Grid.SetColumn(_rightLegend, 1);
        root.Children.Add(_rightLegend);

        Grid.SetRow(_rightProperties, root.RowDefinitions.Count - 1);
        Grid.SetColumn(_rightProperties, root.ColumnDefinitions.Count - 1);
        root.Children.Add(_rightProperties);

        var chart = _chartArea;
        chart.ColumnDefinitions.Add(new());
        chart.ColumnDefinitions.Add(_rightColumn);
        _mainChartGrid.PointerMoved += OnChartPointerMoved;
        _mainChartGrid.PointerReleased += OnChartPointerReleased;

        // The plot control handles a press itself, so the chart asks for handled presses too.
        _mainChartGrid.AddHandler(PointerPressedEvent, new PointerEventHandler(OnChartPointerPressed), true);
        chart.Children.Add(_mainChartGrid);

        AutomationProperties.SetName(_plotSettings, "Plot settings");
        ToolTipService.SetToolTip(_plotSettings, "Configure plot appearance, axes, interaction, and each attached data series.");
        _plotSettings.Click += (_, _) => OpenPlotSettings();
        chart.Children.Add(_plotSettings);
        Grid.SetRow(chart, root.RowDefinitions.Count - 1);
        root.Children.Add(chart);
        return root;
    }

    /// <summary>Keeps the rows of the series selectors the same as the series of the chart.</summary>
    /// <param name="viewModel">The view model.</param>
    private void FollowSeries(LiveChartViewModel viewModel)
    {
        // The chart owns the view model and its list of series, so the list never outlives the handler.
        System.Collections.Specialized.INotifyCollectionChanged series = viewModel.PlotLinesCollectionUI;
        series.CollectionChanged += (_, _) => RebuildLegendRows();
        RebuildLegendRows();
    }

    /// <summary>Makes the rows of both series selectors again.</summary>
    private void RebuildLegendRows()
    {
        // The rows that are replaced stop listening to their series.
        var subscriptions = _legendSubscriptions;
        subscriptions.Clear();
        _topLegendRows.Children.Clear();
        _rightLegendRows.Children.Clear();
        foreach (var item in ViewModel!.PlotLinesCollectionUI)
        {
            _topLegendRows.Children.Add(CreateLegendRow(item, ToggleSelectedSetting, subscriptions));
            _rightLegendRows.Children.Add(CreateLegendRow(item, ToggleSelectedSetting, subscriptions));
        }
    }

    /// <summary>Copies the point limit of the view model to the properties of the chart.</summary>
    /// <param name="viewModel">The view model of the chart.</param>
    private void TakePointLimit(LiveChartViewModel viewModel)
    {
        SetValue(UseFixedNumberOfPointsProperty, viewModel.UseFixedNumberOfPoints);
        SetValue(NumberPointsPlottedProperty, viewModel.NumberPointsPlotted);
    }
}
