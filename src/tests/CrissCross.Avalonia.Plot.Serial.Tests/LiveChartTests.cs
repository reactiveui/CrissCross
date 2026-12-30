// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Tests of <see cref="LiveChart"/> that reach each case of its choices on purpose.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed partial class LiveChartTests
{
    /// <summary>A series name.</summary>
    private const string Name = "Speed";

    /// <summary>The values of a series.</summary>
    private static readonly double[] Values = [1, 2];

    /// <summary>Checks reactive sources get a date and time axis only when they declare one date kind.</summary>
    /// <param name="example">The X axis kind of each source, and whether a date and time axis is needed.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [MethodDataSource(nameof(AxisKinds))]
    public async Task ReactivePlotSources_ChooseTheXAxis(KindsAndIsDate example)
    {
        var (kinds, isDate) = example;
        var chart = new LiveChart();
        using var model = chart.ViewModel!;

        // Start from the other axis, so that leaving it alone does not pass.
        if (isDate)
        {
            model.CreateAxisWithPoints();
        }
        else
        {
            model.CreateAxisWithTimeStamp();
        }

        using var updates = new Signal<ReactivePlotUpdate>();
        var sources = new IReactivePlotSource[kinds.Length];
        for (var i = 0; i < kinds.Length; i++)
        {
            sources[i] = ReactivePlotSource.FromUpdates(new($"{Name} {i}", 0), PlotType.Line, updates, kinds[i]);
        }

        chart.ReactivePlotSources = sources;

        await Assert.That(model.IsXAxisDateTime).IsEqualTo(isDate);
    }

    /// <summary>Checks each plot type draws the data record made for it, and ignores any other record.</summary>
    /// <param name="type">The plot type.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [Arguments(UserPlotType.SignalEnumObsTicks)]
    [Arguments(UserPlotType.DataLoggerEnumObsPoints)]
    [Arguments(UserPlotType.SignalXYTimestamp)]
    [Arguments(UserPlotType.SignalXYPoints)]
    [Arguments(UserPlotType.SignalXYEnumPoints)]
    [Arguments(UserPlotType.StreamerEnumObsPoints)]
    [Arguments(UserPlotType.ScatterEnumObsPoints)]
    [Arguments(UserPlotType.ScatterPoints)]
    public async Task AssignLiveChartData_TakesOnlyTheRecordOfThePlotType(UserPlotType type)
    {
        var chart = new LiveChart();
        using var model = chart.ViewModel!;
        using var signal = new Signal<PlotSeriesPoints>();
        using var logged = new Signal<CappedSeriesValues>();

        // Neither another object nor an unknown plot type draws anything.
        chart.AssignLiveChartData(Name, type);
        chart.AssignLiveChartData(new LiveChart.ScatterPoints(new PlotSeriesPoints(Name, Values, Values, 0)), (UserPlotType)int.MaxValue);
        var ignored = model.PlotLinesCollectionUI.Count;

        object source = type switch
        {
            UserPlotType.SignalEnumObsTicks => new LiveChart.SignalEnumObsTicks([signal]),
            UserPlotType.DataLoggerEnumObsPoints => new LiveChart.DataLoggerEnumObsPoints([logged]),
            UserPlotType.SignalXYTimestamp => new LiveChart.SignalXYTimestamp(new PlotSeriesPoints(Name, Values, Values, 0)),
            UserPlotType.SignalXYPoints => new LiveChart.SignalXYPoints(new PlotSeriesPoints(Name, Values, Values, 0)),
            UserPlotType.SignalXYEnumPoints => new LiveChart.SignalXYEnumPoints([new PlotSeriesPoints(Name, Values, Values, 0)]),
            UserPlotType.StreamerEnumObsPoints => new LiveChart.StreamerEnumObsPoints([signal]),
            UserPlotType.ScatterEnumObsPoints => new LiveChart.ScatterEnumObsPoints([signal]),
            _ => new LiveChart.ScatterPoints(new PlotSeriesPoints(Name, Values, Values, 0)),
        };
        chart.AssignLiveChartData(source, type);
        var observed = new IgnoredDrawnAndCount(ignored, model.PlotLinesCollectionUI[0].GetType().Name, model.PlotLinesCollectionUI.Count);

        var expected = type switch
        {
            UserPlotType.SignalEnumObsTicks => nameof(SignalUI),
            UserPlotType.DataLoggerEnumObsPoints => nameof(DataLoggerUI),
            UserPlotType.StreamerEnumObsPoints => nameof(StreamerUI),
            UserPlotType.ScatterEnumObsPoints or UserPlotType.ScatterPoints => nameof(ScatterUI),
            _ => nameof(SignalXY_UI),
        };
        await Assert.That(observed).IsEqualTo(new(0, expected, 1));
    }
}
