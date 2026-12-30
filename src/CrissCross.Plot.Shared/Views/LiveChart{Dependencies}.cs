// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI && !PLOT_AVALONIA
#if PLOT_WINUI
using Microsoft.UI.Xaml;
#else
using System.Windows;
#endif
#if REACTIVE_SHIM
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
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

/// <summary>A chart control that shows live data, with settings for axes, legends and display.</summary>
/// <remarks>Use LiveChart when data changes often and must be shown as it arrives. Examples are signal monitoring, data logging and observable
/// streams. Dependency properties set the chart's appearance, data sources and behaviour. The chart supports several data series, Y-axis labels
/// and a choice of legend position. A reactive data source can update the chart while it is shown.</remarks>
public partial class LiveChart
{
    /// <summary>Identifies the <see cref="UseFixedNumberOfPoints"/> dependency property, which limits the chart to a fixed number of recent points.</summary>
    /// <remarks>Use this field with the property system, for example with SetValue or GetValue. The default value is
    /// <see langword="false"/>.</remarks>
    public static readonly DependencyProperty UseFixedNumberOfPointsProperty =
        Register(nameof(UseFixedNumberOfPoints), false, UseFixedNumberOfPointsCallback);

    /// <summary>Identifies the <see cref="NumberPointsPlotted"/> dependency property, which sets how many recent data points the chart shows.</summary>
    /// <remarks>Use this field for data binding or property metadata operations. The default value is 600. The limit applies when
    /// <see cref="UseFixedNumberOfPoints"/> is <see langword="true"/>.</remarks>
    public static readonly DependencyProperty NumberPointsPlottedProperty =
        Register(nameof(NumberPointsPlotted), DefaultPointsPlotted, NumberPointsPlottedCallback);

    /// <summary>Identifies the <see cref="TitleContent"/> dependency property, which holds the chart title.</summary>
    /// <remarks>Use this field to set the chart title in XAML, or with methods such as SetValue or GetValue. The default value is a single space
    /// character. A title of exactly one space hides the title.</remarks>
    public static readonly DependencyProperty TitleProperty = Register(nameof(TitleContent), " ", TitleCallback);

    /// <summary>Identifies the <see cref="LegendPosition"/> dependency property, which sets where the chart shows its series selector legend.</summary>
    /// <remarks>Use this field in property system operations, such as data binding or styling. The default value is LegendPosition.Top.</remarks>
    public static readonly DependencyProperty LegendPositionProperty =
        Register(nameof(LegendPosition), LegendPosition.Top, LegendPositionCallback);

    /// <summary>Identifies the <see cref="RightWidth"/> dependency property, which holds the width of the right panel.</summary>
    /// <remarks>Use this field to get or set the width of the right panel in XAML or code. A change to the value may update the control's layout.
    /// The default value is a GridLength of 0.</remarks>
    public static readonly DependencyProperty RightWidthProperty = Register(nameof(RightWidth), new GridLength(0));

    /// <summary>Identifies the <see cref="LegendWidth"/> dependency property, which sets the width of the legend on the right of the chart.</summary>
    /// <remarks>Use this field in property system operations, such as data binding or styling in XAML. Methods that need a DependencyProperty
    /// identifier take this field.</remarks>
    public static readonly DependencyProperty LegendWidthProperty = Register(nameof(LegendWidth), 0D, LegendWidthCallback);

    /// <summary>Identifies the <see cref="NSamples"/> dependency property, which sets the sample count for streaming series.</summary>
    /// <remarks>Use this field in property system operations, such as data binding or property metadata configuration. The default value is
    /// 2024.</remarks>
    public static readonly DependencyProperty NSamplesProperty = Register(nameof(NSamples), DefaultSampleCount);

    /// <summary>Identifies the <see cref="Frequency"/> dependency property, which sets the sampling frequency for streaming series.</summary>
    /// <remarks>Use this field in property system operations, such as data binding or property metadata overrides. The default value is 32,000.
    /// The chart reads the value when it creates streaming series.</remarks>
    public static readonly DependencyProperty FrequencyProperty = Register(nameof(Frequency), DefaultFrequency);

    /// <summary>Identifies the <see cref="Observables"/> dependency property, which holds a collection of observable data series.</summary>
    /// <remarks>The value is a collection of <see cref="IObservable{T}"/> streams. Each stream sends pairs of a series name and a
    /// <see cref="double"/> value. Set or bind the property in XAML or code.</remarks>
    public static readonly DependencyProperty ObservablesProperty =
        Register<IEnumerable<IObservable<PlotNamedValue>>>(nameof(Observables));

    /// <summary>Identifies the <see cref="ReactivePlotSources"/> dependency property, which holds the reactive data sources for the chart.</summary>
    /// <remarks>A new value closes the current connection and connects the new sources. A <see langword="null"/> value only closes the connection.
    /// The default value is <see langword="null"/>.</remarks>
    public static readonly DependencyProperty ReactivePlotSourcesProperty =
        Register<IEnumerable<IReactivePlotSource>>(nameof(ReactivePlotSources), null, ReactivePlotSourcesCallback);

    /// <summary>Identifies the <see cref="SignalObservablesWithTimeStamp"/> dependency property, which holds streams of time-stamped signal data.</summary>
    /// <remarks>Each stream sends an optional signal name, optional Y values, time stamps for the X axis and a Y-axis index. Use the property to
    /// show live or past signal data. The chart redraws the series when code calls the property setter. A direct SetValue call or a XAML binding
    /// stores the value without that redraw.</remarks>
    public static readonly DependencyProperty SignalObservablesWithTimeStampProperty =
        Register<IEnumerable<IObservable<PlotSeriesPoints>>>(nameof(SignalObservablesWithTimeStamp));

    /// <summary>Identifies the <see cref="DataLoggerObservablesWithPoints"/> dependency property, which holds streams of data logger points.</summary>
    /// <remarks>Each stream sends an optional series name, optional data values, a Y-axis index and the maximum number of points. A data logger is
    /// a series that adds new values to the ones it holds. The chart redraws the series when code calls the property setter. A direct SetValue call
    /// or a XAML binding stores the value without that redraw.</remarks>
    public static readonly DependencyProperty DataLoggerObservablesWithPointsProperty =
        Register<IEnumerable<IObservable<CappedSeriesValues>>>(nameof(DataLoggerObservablesWithPoints));

    /// <summary>Identifies the <see cref="DataWithTimeStamp"/> dependency property, which holds one time-stamped signal.</summary>
    /// <remarks>The value has four parts. They are an optional signal name, optional Y values, time stamps for the X axis and a Y-axis index.
    /// The field supports data binding, styling and animation. The chart redraws the signal when code calls the property setter. A direct SetValue
    /// call or a XAML binding stores the value without that redraw.</remarks>
    public static readonly DependencyProperty DataWithTimeStampProperty = Register<PlotSeriesPoints>(nameof(DataWithTimeStamp));

    /// <summary>Identifies the <see cref="SignalWithPoints"/> dependency property, which holds the name, points and Y axis of one signal.</summary>
    /// <remarks>The value has an optional signal name, an optional list of Y coordinates, a list of X coordinates and a Y-axis index. The field
    /// supports data binding and styling. The chart redraws the signal when code calls the property setter. A direct SetValue call or a XAML
    /// binding stores the value without that redraw.</remarks>
    public static readonly DependencyProperty SignalWithPointsProperty = Register<PlotSeriesPoints>(nameof(SignalWithPoints));

    /// <summary>Identifies the <see cref="SignalsWithPoints"/> dependency property, which holds the points for several signals.</summary>
    /// <remarks>Each item has an optional signal name, optional Y values, X values and a Y-axis index. The chart redraws the signals when code
    /// calls the property setter. A direct SetValue call or a XAML binding stores the value without that redraw.</remarks>
    public static readonly DependencyProperty SignalsWithPointsProperty =
        Register<IEnumerable<PlotSeriesPoints>>(nameof(SignalsWithPoints));

    /// <summary>Identifies the <see cref="SignalObservablesWithPoints"/> dependency property, which holds streams of signal points.</summary>
    /// <remarks>The value is a collection of <see cref="IObservable{T}"/> streams. Each stream sends an optional series name, optional Y values,
    /// X values and a Y-axis index. The chart shows them as streaming series when code calls the property setter. A direct SetValue call or a XAML
    /// binding stores the value without that update.</remarks>
    public static readonly DependencyProperty SignalObservablesWithPointsProperty =
        Register<IEnumerable<IObservable<PlotSeriesPoints>>>(nameof(SignalObservablesWithPoints));

    /// <summary>Identifies the <see cref="ScatterObservablesWithTimeStamp"/> dependency property, which holds streams of scatter plot points.</summary>
    /// <remarks>The value is a collection of <see cref="IObservable{T}"/> streams. Each stream sends an optional series name, optional X values,
    /// required Y values and a Y-axis index. The chart redraws the series when code calls the property setter. A direct SetValue call or a XAML
    /// binding stores the value without that redraw.</remarks>
    public static readonly DependencyProperty ScatterObservablesWithTimeStampProperty =
        Register<IEnumerable<IObservable<PlotSeriesPoints>>>(nameof(ScatterObservablesWithTimeStamp));

    /// <summary>Identifies the <see cref="ScatterWithPoints"/> dependency property, which holds the data points for one scatter plot.</summary>
    /// <remarks>The value has an optional series name, a list of X coordinates, a list of Y coordinates and a Y-axis index. The chart redraws the
    /// scatter plot when code calls the property setter. A direct SetValue call or a XAML binding stores the value without that redraw.</remarks>
    public static readonly DependencyProperty ScatterWithPointsProperty = Register<PlotSeriesPoints>(nameof(ScatterWithPoints));

    /// <summary>Identifies the <see cref="YAxisName"/> dependency property, which holds the Y-axis names and their colors.</summary>
    /// <remarks>The value is a pair of string lists: axis names and hexadecimal colors. The field supports data binding and styling in XAML. A new
    /// value rebuilds the Y axes if both lists have items. It also reconnects any reactive plot sources.</remarks>
    public static readonly DependencyProperty YAxisNameProperty =
        Register<YAxisLabels>(nameof(YAxisName), default, static (d, _) => YAxisNameCallback(d));

    /// <summary>Identifies the <see cref="ControlMenu"/> dependency property, which holds the chart objects for the control menu.</summary>
    /// <remarks>Use this field with the property system, such as for data binding, styling or animation in XAML. To read the value in code, use
    /// the <see cref="ControlMenu"/> property on LiveChart. Only the control can set that property.</remarks>
    public static readonly DependencyProperty ControlMenuProperty = Register<ReactiveList<ChartObjects>>(nameof(ControlMenu));

    /// <summary>The number of samples that a streaming series starts with.</summary>
    private const int DefaultSampleCount = 2024;

    /// <summary>The sampling frequency that a streaming series starts with.</summary>
    private const int DefaultFrequency = 32_000;

    /// <summary>Registers a dependency property of the chart.</summary>
    /// <typeparam name="T">The type of the property.</typeparam>
    /// <param name="name">The name of the property.</param>
    /// <param name="defaultValue">The value that the property starts with.</param>
    /// <param name="changed">What runs when the value changes, or null.</param>
    /// <returns>The identifier of the property.</returns>
    private static DependencyProperty Register<T>(string name, T? defaultValue = default, PropertyChangedCallback? changed = null)
    {
        object? boxed = defaultValue;

        // A property system that is given no callback must not be given a null one in its place.
        PropertyMetadata metadata = changed is null ? new(boxed) : new(boxed, changed);
        return DependencyProperty.Register(name, typeof(T), typeof(LiveChart), metadata);
    }

    /// <summary>Reconnects the chart when the reactive plot sources change.</summary>
    /// <param name="d">The LiveChart whose property changed.</param>
    /// <param name="e">The old and new source collections.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void ReactivePlotSourcesCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((LiveChart)d).ChangeReactivePlotSources((IEnumerable<IReactivePlotSource>?)e.NewValue);

    /// <summary>Rebuilds the Y axes and then reconnects the reactive plot sources.</summary>
    /// <param name="d">The LiveChart whose property changed.</param>
    private static void YAxisNameCallback(DependencyObject d)
    {
        var livechart = (LiveChart)d;
        livechart.YAxisSetup();
        livechart.RefreshReactivePlotSources();
    }

    /// <summary>Updates the width of the chart's right legend.</summary>
    /// <param name="d">The LiveChart whose property changed.</param>
    /// <param name="e">The old and new widths.</param>
    private static void LegendWidthCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((LiveChart)d).RightLegendViewer.Width = (double)e.NewValue;

    /// <summary>Copies a changed plotted-point count to the view model of the LiveChart.</summary>
    /// <param name="d">The LiveChart whose property changed.</param>
    /// <param name="e">The old and new point counts.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void NumberPointsPlottedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((LiveChart)d).ViewModel?.NumberPointsPlotted = (int)e.NewValue;

    /// <summary>Copies a changed chart title to the view model of the LiveChart.</summary>
    /// <param name="d">The LiveChart whose title changed.</param>
    /// <param name="e">The old and new titles.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void TitleCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((LiveChart)d).ViewModel?.Title = (string)e.NewValue;

    /// <summary>Copies a changed legend position to the view model of the LiveChart.</summary>
    /// <param name="d">The LiveChart whose property changed.</param>
    /// <param name="e">The old and new positions.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void LegendPositionCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((LiveChart)d).ViewModel?.LegendPosition = (LegendPosition)e.NewValue;

    /// <summary>Copies a changed fixed point count setting to the view model of the LiveChart.</summary>
    /// <param name="d">The LiveChart whose property changed.</param>
    /// <param name="e">The old and new settings.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void UseFixedNumberOfPointsCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((LiveChart)d).ViewModel?.UseFixedNumberOfPoints = (bool)e.NewValue;

    /// <summary>Refreshes reactive plot sources after axis metadata changes.</summary>
    private void RefreshReactivePlotSources()
    {
        if (ReactivePlotSources is null)
        {
            return;
        }

        ChangeReactivePlotSources(ReactivePlotSources);
    }
}
#endif
