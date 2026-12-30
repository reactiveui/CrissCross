// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.Plot;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Makes calls on a view model and keeps a plain record of what it should then hold.</summary>
internal sealed class ChartModel
{
    /// <summary>The top of a manually scaled axis.</summary>
    private const double ManualTop = 100;

    /// <summary>The position of the single test point.</summary>
    private static readonly double[] OnePoint = [1];

    /// <summary>What each call does.</summary>
    private static readonly Dictionary<ChartCall, Action<ChartModel, CallArguments>> Calls = new()
    {
        [ChartCall.Scatter] = static (m, a) => m.ReplaceStreams(a, a.Count, true, m._view.InitializeScatterPlotLines),
        [ChartCall.ScatterPoints] = static (m, a) => m.ReplaceStreams(a, a.Count, false, m._view.InitializeLinesForScatterObservablesPoints),
        [ChartCall.Signals] = static (m, a) => m.ReplaceStreams(a, a.Count, true, m._view.InitializeSignalPlotLines),
        [ChartCall.TimedSignal] = static (m, a) => m.ReplaceFixed(a, 1, true, data => m._view.InitializeSignalPlotLines(data[0])),
        [ChartCall.Loggers] = static (m, a) => m.ReplaceLoggers(a),
        [ChartCall.FixedSignal] = static (m, a) => m.ReplaceFixed(a, 1, false, data => m._view.InitializeLinesForSignalPoints(data[0])),
        [ChartCall.FixedSignals] = static (m, a) => m.ReplaceFixed(a, a.Count, false, m._view.InitializeLinesForSignalPoints),
        [ChartCall.Streamers] = static (m, a) => m.ReplaceStreamers(a),
        [ChartCall.AppendScatter] = static (m, a) => m.AppendScatter(a),
        [ChartCall.ClearContent] = static (m, _) => m.ClearContent(),
        [ChartCall.YAxes] = static (m, a) => m.SetUpAxes(a),
        [ChartCall.HideAxes] = static (m, _) => m.HideAxes(),
        [ChartCall.ManualScale] = static (m, _) => m.ManualScale(),
        [ChartCall.AddCrosshair] = static (m, _) => m.AddCrosshair(),
        [ChartCall.ClearCrosshairs] = static (m, _) => m.ClearCrosshairs(),
        [ChartCall.AddAxisLine] = static (m, a) => m.AddAxisLine(a),
        [ChartCall.ClearAxisLines] = static (m, _) => m.ClearAxisLines(),
        [ChartCall.AddLabel] = static (m, a) => m.AddLabel(a),
        [ChartCall.ClearLabels] = static (m, _) => m.ClearLabels(),
        [ChartCall.ControlMenu] = static (m, a) => m.SetControlMenu(a),
        [ChartCall.UpdateChartObjects] = static (m, _) => m.ListSeries(),
        [ChartCall.Theme] = static (m, a) => m.ApplyTheme(a),
        [ChartCall.PointsAxis] = static (m, _) => m._view.CreateAxisWithPoints(),
        [ChartCall.TimeAxis] = static (m, _) => m._view.CreateAxisWithTimeStamp(),
        [ChartCall.Window] = static (m, a) => m.SetPointWindow(a),
        [ChartCall.Panel] = static (m, a) => m.SetPanel(a),
        [ChartCall.CollapsePanel] = static (m, _) => m.CollapsePanel(),
        [ChartCall.StaleStream] = static (m, a) => m.SendStale(a),
    };

    /// <summary>The view model under test.</summary>
    private readonly LiveChartViewModel _view;

    /// <summary>The names of the series.</summary>
    private readonly List<string> _series = [];

    /// <summary>The names in the chart object collection.</summary>
    private readonly List<string> _objects = [];

    /// <summary>The names in the control menu.</summary>
    private readonly List<string> _menu = [];

    /// <summary>The labels and visibility of the Y axes.</summary>
    private readonly List<LabelAndVisible> _axes = [];

    /// <summary>The streams of the current series.</summary>
    private readonly List<Action<int>> _streams = [];

    /// <summary>The streams of removed series.</summary>
    private readonly List<Action<int>> _stale = [];

    /// <summary>The number of crosshairs.</summary>
    private int _crosshairs;

    /// <summary>The number of axis lines.</summary>
    private int _axisLines;

    /// <summary>The number of labels.</summary>
    private int _labels;

    /// <summary>The next series number.</summary>
    private int _next;

    /// <summary>Whether a date axis was asked for.</summary>
    private bool _isDate;

    /// <summary>The theme.</summary>
    private ReactivePlotTheme _theme;

    /// <summary>The title.</summary>
    private string _title = " ";

    /// <summary>The legend position.</summary>
    private LegendPosition _legend;

    /// <summary>The selected settings.</summary>
    private ChartObjects? _selected;

    /// <summary>Whether crosshairs are on.</summary>
    private bool _isCrossHair;

    /// <summary>The panel visibility.</summary>
    private Visibility _panel = Visibility.Collapsed;

    /// <summary>Initializes a new instance of the <see cref="ChartModel"/> class from a new view model.</summary>
    /// <param name="view">The view model.</param>
    internal ChartModel(LiveChartViewModel view)
    {
        _view = view;
        _theme = view.CurrentTheme;
        _legend = view.LegendPosition;
        foreach (var label in (string[])["Phase [ \u00B0 ]", "[um]", "[\u00B0C]"])
        {
            _axes.Add(new(label, view.YAxisList[_axes.Count].IsVisible));
        }
    }

    /// <summary>Makes one call and records what it should do.</summary>
    /// <param name="call">The call.</param>
    /// <param name="arguments">The generated arguments.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal void Apply(ChartCall call, CallArguments arguments) => Calls[call](this, arguments);

    /// <summary>Compares the view model with the record.</summary>
    /// <returns>True if they match.</returns>
    internal bool Matches() => SeriesMatch() && AxesMatch() && AnnotationsMatch() && SettingsMatch();

    /// <summary>Creates streams for new series.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="count">How many.</param>
    /// <returns>The streams.</returns>
    private static Signal<T>[] Streams<T>(int count)
    {
        var streams = new Signal<T>[count];
        for (var i = 0; i < count; i++)
        {
            streams[i] = new();
        }

        return streams;
    }

    /// <summary>Compares a list of settings with a list of names.</summary>
    /// <param name="settings">The settings.</param>
    /// <param name="names">The names.</param>
    /// <returns>True if they match in order.</returns>
    private static bool Named(IEnumerable<ChartObjects> settings, List<string> names)
    {
        var index = 0;
        foreach (var item in settings)
        {
            if (index >= names.Count || item.ItemName != names[index])
            {
                return false;
            }

            index++;
        }

        return index == names.Count;
    }

    /// <summary>Compares the series, chart objects and control menu.</summary>
    /// <returns>True if they match.</returns>
    private bool SeriesMatch()
    {
        List<ChartObjects> lines = [];
        foreach (var line in _view.PlotLinesCollectionUI)
        {
            lines.Add(line.ChartSettings);
        }

        return Named(lines, _series) && Named(_view.ChartObjectsCollection, _objects) && Named(_view.ControlMenu, _menu);
    }

    /// <summary>Compares the Y axes.</summary>
    /// <returns>True if they match.</returns>
    private bool AxesMatch()
    {
        var isSame = _view.YAxisList.Count == _axes.Count;
        for (var i = 0; isSame && i < _axes.Count; i++)
        {
            isSame = _view.YAxisList[i].Label.Text == _axes[i].Label && _view.YAxisList[i].IsVisible == _axes[i].Visible;
        }

        return isSame;
    }

    /// <summary>Compares the crosshairs, axis lines and labels.</summary>
    /// <returns>True if they match.</returns>
    private bool AnnotationsMatch() =>
        _view.CrosshairCollection.Count == _crosshairs && _view.AxisLinesUI.Count == _axisLines && _view.LabelCollection.Count == _labels;

    /// <summary>Compares the settings.</summary>
    /// <returns>True if they match.</returns>
    private bool SettingsMatch() =>
        _view.IsXAxisDateTime == _isDate && _view.CurrentTheme == _theme
        && _view.WpfPlot1vm!.Plot.FigureBackground.Color == CrissCross.Plot.Color.FromHex(_theme.FigureBackground)
        && _view.Title == _title && _view.LegendPosition == _legend && ReferenceEquals(_view.SelectedSetting, _selected)
        && _view.CrossHairEnabled == _isCrossHair && _view.RightPropertyVisibility == _panel;

    /// <summary>Gives the next series name.</summary>
    /// <returns>The name.</returns>
    private string NextName()
    {
        var name = $"series{_next}";
        _next++;
        return name;
    }

    /// <summary>Records that all series are replaced and only their axis is shown.</summary>
    /// <param name="names">The new series names.</param>
    /// <param name="axis">Their Y axis.</param>
    /// <param name="isDate">Whether the call asks for a date axis.</param>
    private void Replaced(string[] names, int axis, bool isDate)
    {
        _isDate = isDate;
        _series.Clear();
        _series.AddRange(names);
        ListSeries();
        _menu.Clear();
        _labels = 0;
        for (var i = 0; i < _axes.Count; i++)
        {
            _axes[i] = new(_axes[i].Label, i == axis);
        }
    }

    /// <summary>Prepares new series. Nothing is prepared on a chart without Y axes, which refuses every series.</summary>
    /// <param name="arguments">The arguments.</param>
    /// <param name="count">How many series.</param>
    /// <param name="names">The names.</param>
    /// <param name="axis">The Y axis.</param>
    /// <returns>True if the call can be made.</returns>
    private bool Prepare(CallArguments arguments, int count, out string[] names, out int axis)
    {
        if (_axes.Count == 0)
        {
            names = [];
            axis = 0;
            return false;
        }

        names = new string[count];
        for (var i = 0; i < count; i++)
        {
            names[i] = NextName();
        }

        axis = arguments.Axis % _axes.Count;
        _stale.AddRange(_streams);
        _streams.Clear();
        return true;
    }

    /// <summary>Pushes one item to each stream, which names the series and picks its axis.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="streams">The streams.</param>
    /// <param name="names">The series names.</param>
    /// <param name="axis">The Y axis.</param>
    /// <param name="item">Makes an item from a name and axis.</param>
    private void Push<T>(Signal<T>[] streams, string[] names, int axis, Func<string, int, T> item)
    {
        for (var i = 0; i < streams.Length; i++)
        {
            var stream = streams[i];
            var name = names[i];
            stream.OnNext(item(name, axis));
            _streams.Add(other => stream.OnNext(item(name, other)));
        }
    }

    /// <summary>Replaces the series with streamed ones.</summary>
    /// <param name="arguments">The arguments.</param>
    /// <param name="count">How many series.</param>
    /// <param name="isDate">Whether the call asks for a date axis.</param>
    /// <param name="initialize">The call.</param>
    private void ReplaceStreams(CallArguments arguments, int count, bool isDate, Action<IEnumerable<IObservable<PlotSeriesPoints>>> initialize)
    {
        if (!Prepare(arguments, count, out var names, out var axis))
        {
            return;
        }

        var streams = Streams<PlotSeriesPoints>(names.Length);
        initialize(streams);
        Push(streams, names, axis, static (name, index) => new PlotSeriesPoints(name, OnePoint, OnePoint, index));
        Replaced(names, axis, isDate);
    }

    /// <summary>Replaces the series with data loggers.</summary>
    /// <param name="arguments">The arguments.</param>
    private void ReplaceLoggers(CallArguments arguments)
    {
        if (!Prepare(arguments, arguments.Count, out var names, out var axis))
        {
            return;
        }

        var streams = Streams<CappedSeriesValues>(names.Length);
        _view.InitializeDataLoggerPlotLinesWithPoints(streams);
        Push(streams, names, axis, static (name, index) => new CappedSeriesValues(name, OnePoint, index, 1));
        Replaced(names, axis, false);
    }

    /// <summary>Replaces the series with streamers, which need a point count first.</summary>
    /// <param name="arguments">The arguments.</param>
    private void ReplaceStreamers(CallArguments arguments)
    {
        _view.NumberPointsPlotted = arguments.Count;
        ReplaceStreams(arguments, arguments.Count, false, streams => _view.InitializeLinesForSignalObservablesPoints(streams, 1, 1));
    }

    /// <summary>Replaces the series with fixed ones.</summary>
    /// <param name="arguments">The arguments.</param>
    /// <param name="count">How many series.</param>
    /// <param name="isDate">Whether the call asks for a date axis.</param>
    /// <param name="initialize">The call.</param>
    private void ReplaceFixed(CallArguments arguments, int count, bool isDate, Action<PlotSeriesPoints[]> initialize)
    {
        if (!Prepare(arguments, count, out var names, out var axis))
        {
            return;
        }

        var data = new PlotSeriesPoints[names.Length];
        for (var i = 0; i < names.Length; i++)
        {
            data[i] = new(names[i], OnePoint, OnePoint, axis);
        }

        initialize(data);
        Replaced(names, axis, isDate);
    }

    /// <summary>Adds one scatter series and shows its axis.</summary>
    /// <param name="arguments">The arguments.</param>
    private void AppendScatter(CallArguments arguments)
    {
        if (_axes.Count == 0)
        {
            return;
        }

        var index = arguments.Axis % _axes.Count;
        var name = NextName();
        _view.InitializeLinesForScatterPoints(new(name, OnePoint, OnePoint, index));
        _series.Add(name);
        ListSeries();
        _axes[index] = new(_axes[index].Label, true);
    }

    /// <summary>Records that the chart object collection lists the current series.</summary>
    private void ListSeries()
    {
        _view.UpdateChartObjectsCollection();
        _objects.Clear();
        _objects.AddRange(_series);
    }

    /// <summary>Clears the chart content.</summary>
    private void ClearContent()
    {
        _view.ClearContent();
        _stale.AddRange(_streams);
        _streams.Clear();
        _series.Clear();
        _objects.Clear();
        _menu.Clear();
        _labels = 0;
    }

    /// <summary>Replaces the Y axes.</summary>
    /// <param name="arguments">The arguments.</param>
    private void SetUpAxes(CallArguments arguments)
    {
        var names = new string[arguments.Axis];
        var colors = new string[arguments.Axis];
        _axes.Clear();
        for (var i = 0; i < arguments.Axis; i++)
        {
            names[i] = $"axis{arguments.Count}{i}";
            colors[i] = "#FF0000";
            _axes.Add(new(names[i], true));
        }

        _view.YAxesSetup(new(names, colors));
    }

    /// <summary>Hides the Y axes.</summary>
    private void HideAxes()
    {
        _view.HideAllYAxis();
        for (var i = 0; i < _axes.Count; i++)
        {
            _axes[i] = new(_axes[i].Label, false);
        }
    }

    /// <summary>Scales the Y axes by hand and checks their limits at once.</summary>
    /// <exception cref="InvalidOperationException">An axis was left unscaled.</exception>
    private void ManualScale()
    {
        _view.ManualScaleY();
        foreach (var vertical in _view.YAxisList)
        {
            if (vertical.Min.CompareTo(0D) != 0 || vertical.Max.CompareTo(ManualTop) != 0)
            {
                throw new InvalidOperationException("ManualScaleY left an axis unscaled.");
            }
        }
    }

    /// <summary>Adds a crosshair, which needs a Y axis.</summary>
    private void AddCrosshair()
    {
        if (_axes.Count == 0)
        {
            return;
        }

        _view.AddCrosshair();
        _crosshairs++;
    }

    /// <summary>Removes the crosshairs.</summary>
    private void ClearCrosshairs()
    {
        _view.ClearAxisCrosshairs();
        _crosshairs = 0;
    }

    /// <summary>Adds an axis line, which needs a Y axis.</summary>
    /// <param name="arguments">The arguments.</param>
    private void AddAxisLine(CallArguments arguments)
    {
        if (_axes.Count == 0)
        {
            return;
        }

        _view.AxisLinesUI.Add(new(_view.WpfPlot1vm!, arguments.Count, LinePattern.Solid));
        _view.InitializeAxisLines();
        _axisLines++;
    }

    /// <summary>Removes the axis lines.</summary>
    private void ClearAxisLines()
    {
        _view.ClearAxisLines();
        _axisLines = 0;
    }

    /// <summary>Adds a label.</summary>
    /// <param name="arguments">The arguments.</param>
    private void AddLabel(CallArguments arguments)
    {
        var plot = _view.WpfPlot1vm!.Plot;
        var (count, axis, _) = arguments;
        _view.LabelCollection.Add(new(plot.Add.Marker(count, axis), plot.Add.Text($"label{count}", count, axis)));
        _labels++;
    }

    /// <summary>Removes the labels.</summary>
    private void ClearLabels()
    {
        _view.ClearLabels();
        _labels = 0;
    }

    /// <summary>Replaces the control menu, or gives it nothing.</summary>
    /// <param name="arguments">The arguments.</param>
    private void SetControlMenu(CallArguments arguments)
    {
        if (!arguments.Flag)
        {
            _view.InitializeControlMenu(null);
            return;
        }

        var settings = new ChartObjects[arguments.Axis];
        _menu.Clear();
        for (var i = 0; i < settings.Length; i++)
        {
            _menu.Add(NextName());
            settings[i] = new(_menu[i]);
        }

        _view.InitializeControlMenu(settings);
    }

    /// <summary>Applies a theme.</summary>
    /// <param name="arguments">The arguments.</param>
    private void ApplyTheme(CallArguments arguments)
    {
        _theme = arguments.Flag ? ReactivePlotTheme.Light : ReactivePlotTheme.Dark;
        _view.ApplyTheme(_theme);
    }

    /// <summary>Changes the point window and checks that every series takes it at once.</summary>
    /// <param name="arguments">The arguments.</param>
    /// <exception cref="InvalidOperationException">A series did not take the point window.</exception>
    private void SetPointWindow(CallArguments arguments)
    {
        var (count, axis, flag) = arguments;
        _view.NumberPointsPlotted = count;
        _view.NumberPointsPlotted = count + axis;
        _view.UseFixedNumberOfPoints = !flag;
        _view.UseFixedNumberOfPoints = flag;
        foreach (var line in _view.PlotLinesCollectionUI)
        {
            if (line.NumberPointsPlotted != count + axis || line.UseFixedNumberOfPoints != flag)
            {
                throw new InvalidOperationException("A series did not take the point window.");
            }
        }
    }

    /// <summary>Changes the panel settings.</summary>
    /// <param name="arguments">The arguments.</param>
    private void SetPanel(CallArguments arguments)
    {
        _title = $"title{arguments.Count}";
        _legend = arguments.Flag ? LegendPosition.Right : LegendPosition.Top;
        _selected = arguments.Flag ? new() : null;
        _isCrossHair = arguments.Flag;
        _panel = arguments.Flag ? Visibility.Visible : Visibility.Hidden;
        _view.Title = _title;
        _view.LegendPosition = _legend;
        _view.SelectedSetting = _selected;
        _view.CrossHairEnabled = _isCrossHair;
        _view.RightPropertyVisibility = _panel;
    }

    /// <summary>Runs the command that closes the panel.</summary>
    private void CollapsePanel()
    {
        using var run = _view.LinePropCommand.Execute().Subscribe();
        _panel = Visibility.Collapsed;
    }

    /// <summary>Lets removed series ask for another axis, which must change nothing.</summary>
    /// <param name="arguments">The arguments.</param>
    private void SendStale(CallArguments arguments)
    {
        foreach (var stream in _stale)
        {
            stream(arguments.Axis);
        }
    }
}
