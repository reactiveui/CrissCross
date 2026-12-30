// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
#if REACTIVE_SHIM
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>Defines bindable live chart configuration and source properties.</summary>
public partial class LiveChart
{
    /// <summary>Identifies the UseFixedNumberOfPoints styled property.</summary>
    public static readonly StyledProperty<bool> UseFixedNumberOfPointsProperty =
        AvaloniaProperty.Register<LiveChart, bool>(nameof(UseFixedNumberOfPoints));

    /// <summary>Identifies the NumberPointsPlotted styled property.</summary>
    public static readonly StyledProperty<int> NumberPointsPlottedProperty =
        AvaloniaProperty.Register<LiveChart, int>(nameof(NumberPointsPlotted), DefaultPointsPlotted);

    /// <summary>Identifies the TitleContent styled property.</summary>
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<LiveChart, string>(nameof(TitleContent), " ");

    /// <summary>Identifies the LegendPosition styled property.</summary>
    public static readonly StyledProperty<LegendPosition> LegendPositionProperty =
        AvaloniaProperty.Register<LiveChart, LegendPosition>(nameof(LegendPosition), LegendPosition.Top);

    /// <summary>Identifies the RightWidth styled property.</summary>
    public static readonly StyledProperty<GridLength> RightWidthProperty =
        AvaloniaProperty.Register<LiveChart, GridLength>(nameof(RightWidth), new(0));

    /// <summary>Identifies the LegendWidth styled property.</summary>
    public static readonly StyledProperty<double> LegendWidthProperty =
        AvaloniaProperty.Register<LiveChart, double>(nameof(LegendWidth), double.NaN);

    /// <summary>Identifies the NSamples styled property.</summary>
    public static readonly StyledProperty<int> NSamplesProperty =
        AvaloniaProperty.Register<LiveChart, int>(nameof(NSamples), 2024);

    /// <summary>Identifies the Frequency styled property.</summary>
    public static readonly StyledProperty<int> FrequencyProperty =
        AvaloniaProperty.Register<LiveChart, int>(nameof(Frequency), 32_000);

    /// <summary>Identifies the Observables styled property.</summary>
    public static readonly StyledProperty<IEnumerable<IObservable<PlotNamedValue>>?> ObservablesProperty =
        AvaloniaProperty.Register<LiveChart, IEnumerable<IObservable<PlotNamedValue>>?>(nameof(Observables));

    /// <summary>Identifies the ReactivePlotSources styled property.</summary>
    public static readonly StyledProperty<IEnumerable<IReactivePlotSource>?> ReactivePlotSourcesProperty =
        AvaloniaProperty.Register<LiveChart, IEnumerable<IReactivePlotSource>?>(nameof(ReactivePlotSources));

    /// <summary>Identifies the SignalObservablesWithTimeStamp styled property.</summary>
    public static readonly StyledProperty<IEnumerable<IObservable<PlotSeriesPoints>>?> SignalObservablesWithTimeStampProperty =
        AvaloniaProperty.Register<LiveChart, IEnumerable<IObservable<PlotSeriesPoints>>?>(nameof(SignalObservablesWithTimeStamp));

    /// <summary>Identifies the DataLoggerObservablesWithPoints styled property.</summary>
    public static readonly StyledProperty<IEnumerable<IObservable<CappedSeriesValues>>?> DataLoggerObservablesWithPointsProperty =
        AvaloniaProperty.Register<LiveChart, IEnumerable<IObservable<CappedSeriesValues>>?>(nameof(DataLoggerObservablesWithPoints));

    /// <summary>Identifies the DataWithTimeStamp styled property.</summary>
    public static readonly StyledProperty<PlotSeriesPoints> DataWithTimeStampProperty =
        AvaloniaProperty.Register<LiveChart, PlotSeriesPoints>(nameof(DataWithTimeStamp));

    /// <summary>Identifies the SignalWithPoints styled property.</summary>
    public static readonly StyledProperty<PlotSeriesPoints> SignalWithPointsProperty =
        AvaloniaProperty.Register<LiveChart, PlotSeriesPoints>(nameof(SignalWithPoints));

    /// <summary>Identifies the SignalsWithPoints styled property.</summary>
    public static readonly StyledProperty<IEnumerable<PlotSeriesPoints>?> SignalsWithPointsProperty =
        AvaloniaProperty.Register<LiveChart, IEnumerable<PlotSeriesPoints>?>(nameof(SignalsWithPoints));

    /// <summary>Identifies the SignalObservablesWithPoints styled property.</summary>
    public static readonly StyledProperty<IEnumerable<IObservable<PlotSeriesPoints>>?> SignalObservablesWithPointsProperty =
        AvaloniaProperty.Register<LiveChart, IEnumerable<IObservable<PlotSeriesPoints>>?>(nameof(SignalObservablesWithPoints));

    /// <summary>Identifies the ScatterObservablesWithTimeStamp styled property.</summary>
    public static readonly StyledProperty<IEnumerable<IObservable<PlotSeriesPoints>>?> ScatterObservablesWithTimeStampProperty =
        AvaloniaProperty.Register<LiveChart, IEnumerable<IObservable<PlotSeriesPoints>>?>(nameof(ScatterObservablesWithTimeStamp));

    /// <summary>Identifies the ScatterWithPoints styled property.</summary>
    public static readonly StyledProperty<PlotSeriesPoints> ScatterWithPointsProperty =
        AvaloniaProperty.Register<LiveChart, PlotSeriesPoints>(nameof(ScatterWithPoints));

    /// <summary>Identifies the YAxisName styled property.</summary>
    public static readonly StyledProperty<YAxisLabels> YAxisNameProperty =
        AvaloniaProperty.Register<LiveChart, YAxisLabels>(nameof(YAxisName));

    /// <summary>Identifies the ControlMenu styled property.</summary>
    public static readonly StyledProperty<ReactiveList<ChartObjects>> ControlMenuProperty =
        AvaloniaProperty.Register<LiveChart, ReactiveList<ChartObjects>>(nameof(ControlMenu));

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (ViewModel is null)
        {
            return;
        }

        UpdateChartConfiguration(change.Property);
        UpdateChartSources(change.Property);
        UpdateAxisConfiguration(change.Property);
    }

    /// <summary>Applies presentation and display-window property changes.</summary>
    /// <param name="property">The changed styled property.</param>
    private void UpdateChartConfiguration(AvaloniaProperty property)
    {
        if (property == UseFixedNumberOfPointsProperty)
        {
            ViewModel!.UseFixedNumberOfPoints = UseFixedNumberOfPoints;
        }

        if (property == NumberPointsPlottedProperty)
        {
            ViewModel!.NumberPointsPlotted = NumberPointsPlotted;
        }

        if (property == TitleProperty)
        {
            ViewModel!.Title = TitleContent;
        }

        if (property == LegendPositionProperty)
        {
            ViewModel!.LegendPosition = LegendPosition;
        }

        if (property != LegendWidthProperty)
        {
            return;
        }

        RightLegend.Width = LegendWidth;
    }

    /// <summary>Reconnects the affected reactive or legacy data source.</summary>
    /// <param name="property">The changed styled property.</param>
    private void UpdateChartSources(AvaloniaProperty property)
    {
        if (property == ReactivePlotSourcesProperty)
        {
            ChangeReactivePlotSources(ReactivePlotSources);
        }

        if (property == SignalObservablesWithTimeStampProperty)
        {
            ChangeSignalObserver();
        }

        if (property == DataLoggerObservablesWithPointsProperty)
        {
            ChangeDataLoggerObserver();
        }

        if (property == DataWithTimeStampProperty)
        {
            ChangeSignalData();
        }

        if (property == SignalWithPointsProperty)
        {
            ChangeSignalDataWithPoints();
        }

        if (property == SignalsWithPointsProperty)
        {
            ChangeSignalsDataWithPoints();
        }

        if (property == SignalObservablesWithPointsProperty)
        {
            ChangeSignalDataObserverWithPoints();
        }

        if (property == ScatterObservablesWithTimeStampProperty)
        {
            ChangeScatterObserver();
        }

        if (property != ScatterWithPointsProperty)
        {
            return;
        }

        ChangeScatterDataWithPoints();
    }

    /// <summary>Applies changed axis metadata and reconnects current sources.</summary>
    /// <param name="property">The changed styled property.</param>
    private void UpdateAxisConfiguration(AvaloniaProperty property)
    {
        if (property != YAxisNameProperty)
        {
            return;
        }

        YAxisSetup();
        RefreshReactivePlotSources();
    }

    /// <summary>Reconnects sources after axis metadata changes.</summary>
    private void RefreshReactivePlotSources()
    {
        if (ReactivePlotSources is null)
        {
            return;
        }

        ChangeReactivePlotSources(ReactivePlotSources);
    }
}
