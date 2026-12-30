// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using Microsoft.Maui.Controls;
#if REACTIVE_SHIM
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif
/// <summary>Bindable native chart inputs.</summary>
public partial class LiveChart
{
    /// <summary>Identifies UseFixedNumberOfPoints.</summary>
    public static readonly BindableProperty UseFixedNumberOfPointsProperty =
        BindableProperty.Create(
            nameof(UseFixedNumberOfPoints),
            typeof(bool),
            typeof(LiveChart),
            default(bool),
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(UseFixedNumberOfPoints)));

    /// <summary>Identifies NumberPointsPlotted.</summary>
    public static readonly BindableProperty NumberPointsPlottedProperty =
        BindableProperty.Create(
            nameof(NumberPointsPlotted),
            typeof(int),
            typeof(LiveChart),
            DefaultPointsPlotted,
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(NumberPointsPlotted)));

    /// <summary>Identifies MaximumTypedCount.</summary>
    public static readonly BindableProperty MaximumTypedCountProperty =
        BindableProperty.Create(
            nameof(MaximumTypedCount),
            typeof(int),
            typeof(LiveChart),
            DefaultMaximumTypedCount);

    /// <summary>Identifies MaximumTypedBatchWindowMilliseconds.</summary>
    public static readonly BindableProperty MaximumTypedBatchWindowMillisecondsProperty =
        BindableProperty.Create(
            nameof(MaximumTypedBatchWindowMilliseconds),
            typeof(int),
            typeof(LiveChart),
            DefaultMaximumTypedBatchWindowMilliseconds);

    /// <summary>Identifies TitleContent.</summary>
    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(
            nameof(TitleContent),
            typeof(string),
            typeof(LiveChart),
            " ",
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(TitleContent)));

    /// <summary>Identifies LegendPosition.</summary>
    public static readonly BindableProperty LegendPositionProperty =
        BindableProperty.Create(
            nameof(LegendPosition),
            typeof(LegendPosition),
            typeof(LiveChart),
            LegendPosition.Top,
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(LegendPosition)));

    /// <summary>Identifies RightWidth.</summary>
    public static readonly BindableProperty RightWidthProperty =
        BindableProperty.Create(
            nameof(RightWidth),
            typeof(GridLength),
            typeof(LiveChart),
            new GridLength(0),
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(RightWidth)));

    /// <summary>Identifies LegendWidth.</summary>
    public static readonly BindableProperty LegendWidthProperty =
        BindableProperty.Create(
            nameof(LegendWidth),
            typeof(double),
            typeof(LiveChart),
            double.NaN,
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(LegendWidth)));

    /// <summary>Identifies NSamples.</summary>
    public static readonly BindableProperty NSamplesProperty =
        BindableProperty.Create(
            nameof(NSamples),
            typeof(int),
            typeof(LiveChart),
            2024,
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(NSamples)));

    /// <summary>Identifies Frequency.</summary>
    public static readonly BindableProperty FrequencyProperty =
        BindableProperty.Create(
            nameof(Frequency),
            typeof(int),
            typeof(LiveChart),
            32_000,
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(Frequency)));

    /// <summary>Identifies Observables.</summary>
    public static readonly BindableProperty ObservablesProperty =
        BindableProperty.Create(
            nameof(Observables),
            typeof(IEnumerable<IObservable<PlotNamedValue>>),
            typeof(LiveChart),
            default(IEnumerable<IObservable<PlotNamedValue>>),
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(Observables)));

    /// <summary>Identifies ReactivePlotSources.</summary>
    public static readonly BindableProperty ReactivePlotSourcesProperty =
        BindableProperty.Create(
            nameof(ReactivePlotSources),
            typeof(IEnumerable<IReactivePlotSource>),
            typeof(LiveChart),
            default(IEnumerable<IReactivePlotSource>),
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(ReactivePlotSources)));

    /// <summary>Identifies SignalObservablesWithTimeStamp.</summary>
    public static readonly BindableProperty SignalObservablesWithTimeStampProperty =
        BindableProperty.Create(
            nameof(SignalObservablesWithTimeStamp),
            typeof(IEnumerable<IObservable<PlotSeriesPoints>>),
            typeof(LiveChart),
            default(IEnumerable<IObservable<PlotSeriesPoints>>),
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(SignalObservablesWithTimeStamp)));

    /// <summary>Identifies DataLoggerObservablesWithPoints.</summary>
    public static readonly BindableProperty DataLoggerObservablesWithPointsProperty =
        BindableProperty.Create(
            nameof(DataLoggerObservablesWithPoints),
            typeof(IEnumerable<IObservable<CappedSeriesValues>>),
            typeof(LiveChart),
            default(IEnumerable<IObservable<CappedSeriesValues>>),
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(DataLoggerObservablesWithPoints)));

    /// <summary>Identifies DataWithTimeStamp.</summary>
    public static readonly BindableProperty DataWithTimeStampProperty =
        BindableProperty.Create(
            nameof(DataWithTimeStamp),
            typeof(PlotSeriesPoints),
            typeof(LiveChart),
            default(PlotSeriesPoints),
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(DataWithTimeStamp)));

    /// <summary>Identifies SignalWithPoints.</summary>
    public static readonly BindableProperty SignalWithPointsProperty =
        BindableProperty.Create(
            nameof(SignalWithPoints),
            typeof(PlotSeriesPoints),
            typeof(LiveChart),
            default(PlotSeriesPoints),
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(SignalWithPoints)));

    /// <summary>Identifies SignalsWithPoints.</summary>
    public static readonly BindableProperty SignalsWithPointsProperty =
        BindableProperty.Create(
            nameof(SignalsWithPoints),
            typeof(IEnumerable<PlotSeriesPoints>),
            typeof(LiveChart),
            default(IEnumerable<PlotSeriesPoints>),
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(SignalsWithPoints)));

    /// <summary>Identifies SignalObservablesWithPoints.</summary>
    public static readonly BindableProperty SignalObservablesWithPointsProperty =
        BindableProperty.Create(
            nameof(SignalObservablesWithPoints),
            typeof(IEnumerable<IObservable<PlotSeriesPoints>>),
            typeof(LiveChart),
            default(IEnumerable<IObservable<PlotSeriesPoints>>),
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(SignalObservablesWithPoints)));

    /// <summary>Identifies ScatterObservablesWithTimeStamp.</summary>
    public static readonly BindableProperty ScatterObservablesWithTimeStampProperty =
        BindableProperty.Create(
            nameof(ScatterObservablesWithTimeStamp),
            typeof(IEnumerable<IObservable<PlotSeriesPoints>>),
            typeof(LiveChart),
            default(IEnumerable<IObservable<PlotSeriesPoints>>),
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(ScatterObservablesWithTimeStamp)));

    /// <summary>Identifies ScatterWithPoints.</summary>
    public static readonly BindableProperty ScatterWithPointsProperty =
        BindableProperty.Create(
            nameof(ScatterWithPoints),
            typeof(PlotSeriesPoints),
            typeof(LiveChart),
            default(PlotSeriesPoints),
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(ScatterWithPoints)));

    /// <summary>Identifies YAxisName.</summary>
    public static readonly BindableProperty YAxisNameProperty =
        BindableProperty.Create(
            nameof(YAxisName),
            typeof(YAxisLabels),
            typeof(LiveChart),
            default(YAxisLabels),
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(YAxisName)));

    /// <summary>Identifies ControlMenu.</summary>
    public static readonly BindableProperty ControlMenuProperty =
        BindableProperty.Create(
            nameof(ControlMenu),
            typeof(ReactiveList<ChartObjects>),
            typeof(LiveChart),
            default(ReactiveList<ChartObjects>),
            propertyChanged: static (source, oldValue, newValue) => ((LiveChart)source).InputChanged(nameof(ControlMenu)));
}
