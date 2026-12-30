// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;
using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
using CsCheck;
using ReactiveUI.Primitives.Signals;
#if REACTIVE_SHIM
using AppBarButton = CrissCross.Reactive.WPF.UI.Controls.AppBarButton;
#else
using AppBarButton = CrissCross.WPF.UI.Controls.AppBarButton;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks what the settings popup of the live chart offers and what its editors and actions change.</summary>
public sealed partial class LiveChartPropertyTests
{
    /// <summary>The name of the series under test.</summary>
    private const string Name = "series";

    /// <summary>The number of series types.</summary>
    private const int TypeCount = 11;

    /// <summary>The name of the input for the lowest vertical limit.</summary>
    private const string BottomLabel = "Y minimum";

    /// <summary>The name of the input for the highest vertical limit.</summary>
    private const string TopLabel = "Y maximum";

    /// <summary>The start of a range that holds none of the data.</summary>
    private const int FarFrom = 2000;

    /// <summary>The end of a range that holds none of the data.</summary>
    private const int FarTo = 3000;

    /// <summary>How far two widths may be apart and still match.</summary>
    private const double ToleranceForSettings = 1e-9;

    /// <summary>The share of a length that reaches its middle.</summary>
    private const double Middle = 0.5;

    /// <summary>The points of a small series.</summary>
    private static readonly double[] ValuesForSettings = [1, 2, 3];

    /// <summary>Checks each kind of series offers the settings that apply to it, and no others.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EachSeriesType_OffersItsOwnSettings()
    {
        var done = await ChartGen.Holds(
            Gen.Int[0, TypeCount - 1],
            static index =>
            {
                var type = (PlotType)index;
                using var host = new Shown();
                using Signal<ReactivePlotUpdate> feed = new();
                host.Chart.ReactivePlotSources = [ReactivePlotSource.FromUpdates(new(Name, 0), type, feed)];
                feed.OnNext(Points(type, 1));
                var labels = SeriesLabels(host.Open());

                List<string> expected = ["Visible", "Pause feed", "Include in plot legend", "Series name", "Color", "Retained points", type.ToString()];
                if (type is PlotType.Signal or PlotType.SignalXY)
                {
                    expected.Add("Pointer values");
                }

                if (type != PlotType.Bar)
                {
                    expected.AddRange(["Line width", "Marker size", "Line and points"]);
                }

                if (type == PlotType.Streamer)
                {
                    expected.AddRange(["Streaming display", "Sample interval"]);
                }

                if (type == PlotType.Area)
                {
                    expected.AddRange(["Baseline mode", "Custom baseline"]);
                }

                expected.Sort(StringComparer.Ordinal);
                return labels.Count == 1 && string.Join('|', labels[0]) == string.Join('|', expected);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a series without reactive settings offers its own editors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ASeriesWithoutAFeed_OffersItsOwnSettings()
    {
        var done = await ChartGen.Holds(
            Gen.Bool,
            static isSignal =>
            {
                using var host = new Shown();
                if (isSignal)
                {
                    host.Model.InitializeLinesForSignalPoints(new PlotSeriesPoints(Name, ValuesForSettings, ValuesForSettings, 0));
                }
                else
                {
                    host.Model.InitializeLinesForScatterPoints(new(Name, ValuesForSettings, ValuesForSettings, 0));
                }

                var labels = SeriesLabels(host.Open());
                var expected = isSignal
                    ? "Color|Line width|Pointer values|Series name|Visible"
                    : "Color|Line width|Pause feed|Series name|Visible";
                return labels.Count == 1 && string.Join('|', labels[0]) == expected;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the point count editor takes positive whole numbers only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ThePointCountEditor_TakesPositiveWholeNumbersOnly()
    {
        var done = await ChartGen.Holds(
            Gen.Int[-LargestForSettings, LargestForSettings],
            static count =>
            {
                using var host = new Shown();
                var editor = Editor(host.Open(), "Number of recent samples shown when the point limit is enabled; must be positive.");
                var before = host.Chart.NumberPointsPlotted;
                Commit(editor, count.ToString(CultureInfo.CurrentCulture));
                return Validation.GetHasError(editor) == (count <= 0)
                    && host.Chart.NumberPointsPlotted == (count > 0 ? count : before);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the line width editor takes widths of zero and above only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task TheLineWidthEditor_TakesWidthsOfZeroAndAboveOnly()
    {
        var done = await ChartGen.Holds(
            Gen.Int[-LargestForSettings, LargestForSettings],
            static width =>
            {
                using var host = new Shown();
                host.Model.InitializeLinesForScatterPoints(new(Name, ValuesForSettings, ValuesForSettings, 0));
                var settings = host.Model.PlotLinesCollectionUI[0].ChartSettings;
                var before = settings.LineWidth;
                var editor = Editor(host.Open(), "Thickness of connecting lines in pixels.");
                Commit(editor, width.ToString(CultureInfo.CurrentCulture));
                return Validation.GetHasError(editor) == (width < 0) && Math.Abs(settings.LineWidth - (width < 0 ? before : width)) < ToleranceForSettings;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks fitting the axes brings every point back into view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FitAxesNow_ShowsEveryPoint()
    {
        var done = await ChartGen.Holds(
            Gen.Int[-LargestForSettings, LargestForSettings].Array[2, ChartGen.Longest],
            static ys =>
            {
                using var host = new Shown();
                var x = new double[ys.Length];
                var y = new double[ys.Length];
                for (var i = 0; i < ys.Length; i++)
                {
                    x[i] = i;
                    y[i] = ys[i];
                }

                host.Model.InitializeLinesForScatterPoints(new(Name, x, y, 0));
                var popup = host.Open();
                var plot = host.Model.WpfPlot1vm!.Plot;
                var axis = host.Model.YAxisList[0];
                plot.Axes.SetLimitsX(FarFrom, FarTo, host.Model.XAxis1);
                plot.Axes.SetLimitsY(FarFrom, FarTo, axis);
                Click(Action(popup, "Fit axes now"));
                return host.Model.XAxis1.Min <= 0 && host.Model.XAxis1.Max >= ys.Length - 1
                    && Array.TrueForAll(y, value => axis.Min <= value && value <= axis.Max);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a fixed range is applied only when both axes have a minimum below the maximum.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ApplyFixedRanges_NeedsOrderedLimits()
    {
        var done = await ChartGen.Holds(
            Gen.Int[-LargestForSettings, LargestForSettings].Array[4],
            static limits =>
            {
                using var host = new Shown();
                var popup = host.Open();
                var x = host.Model.XAxis1;
                var y = host.Model.YAxisList[0];
                var before = new ApplyFixedRangesNeedsOrderedLimitsObservation(x.Min, x.Max, y.Min, y.Max);
                Input(popup, "X minimum").Text = limits[0].ToString(CultureInfo.CurrentCulture);
                Input(popup, "X maximum").Text = limits[1].ToString(CultureInfo.CurrentCulture);
                Input(popup, BottomLabel).Text = limits[2].ToString(CultureInfo.CurrentCulture);
                Input(popup, TopLabel).Text = limits[3].ToString(CultureInfo.CurrentCulture);
                Click(Action(popup, "Apply fixed ranges"));
                var hasError = Array.Exists([.. Find<TextBlock>(popup)], static t => t.Text.StartsWith("Enter finite numbers", StringComparison.Ordinal));
                var isOrdered = limits[0] < limits[1] && limits[2] < limits[3];
                var expected = isOrdered ? new ApplyFixedRangesNeedsOrderedLimitsObservation(limits[0], limits[1], limits[2], limits[3]) : before;
                return hasError != isOrdered
                    && new ApplyFixedRangesNeedsOrderedLimitsObservation(x.Min, x.Max, y.Min, y.Max) == expected
                    && (!isOrdered || !host.Model.WpfPlot1vm!.Plot.Axes.ContinuouslyAutoscale);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks choosing a vertical axis fills in its range, and choosing none leaves the range as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ChoosingAnAxis_FillsInItsRange()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[-LargestForSettings, 0], Gen.Int[1, LargestForSettings], Drawn.Of),
            static range =>
            {
                var (low, high) = range;
                using var host = new Shown();
                host.Model.YAxesSetup(new(["First", "Second"], ["#FF0000", "#00FF00"]));
                host.Model.WpfPlot1vm!.Plot.Axes.SetLimitsY(low, high, host.Model.YAxisList[1]);
                var popup = host.Open();
                var choice = Choice(popup, "Select the vertical axis whose range will be set.");
                choice.SelectedIndex = 1;
                var bottom = Input(popup, BottomLabel).Text;
                var top = Input(popup, TopLabel).Text;
                choice.SelectedItem = null;
                return bottom == low.ToString(CultureInfo.CurrentCulture)
                    && top == high.ToString(CultureInfo.CurrentCulture)
                    && Input(popup, BottomLabel).Text == bottom
                    && Input(popup, TopLabel).Text == top;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the delivery settings are applied and kept, or refused with a message.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ApplyAndReconnect_KeepsValidDeliverySettings()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[-LargestForSettings, LargestForSettings], Gen.Int[-LargestForSettings, LargestForSettings], Gen.Int[0, 2], Gen.Int[0, 2], Drawn.Of),
            static input =>
            {
                var (window, size, overflow, errors) = input;
                using var host = new Shown();
                using Signal<ReactivePlotUpdate> feed = new();
                host.Chart.ReactivePlotSources = [ReactivePlotSource.FromUpdates(new(Name, 0), PlotType.Line, feed)];
                feed.OnNext(Points(PlotType.Line, 1));
                var settings = host.Model.SeriesSettings[0];
                var popup = host.Open();
                var windowText = window.ToString(CultureInfo.CurrentCulture);
                var sizeText = size.ToString(CultureInfo.CurrentCulture);
                Input(popup, "Batch window (milliseconds)").Text = windowText;
                Input(popup, "Maximum batch size").Text = sizeText;
                var overflowChoice = Choices<ReactivePlotOverflowStrategy>(popup);
                var errorChoice = Choices<ReactivePlotErrorMode>(popup);
                overflowChoice.SelectedIndex = overflow;
                errorChoice.SelectedIndex = errors;
                var chosen = new ApplyAndReconnectKeepsValidDeliverySettingsObservation(overflowChoice.SelectedItem, errorChoice.SelectedItem);
                Click(Action(popup, "Apply and reconnect feeds"));
                if (window < 0 || size <= 0)
                {
                    return Array.Exists([.. Find<TextBlock>(popup)], static t => t.Text.StartsWith("Use a nonnegative batch window", StringComparison.Ordinal))
                        && host.Model.SeriesSettings.Count == 1
                        && ReferenceEquals(host.Model.SeriesSettings[0], settings);
                }

                var reopened = host.Popup;
                return !ReferenceEquals(reopened, popup)
                    && host.Model.SeriesSettings.Count == 0
                    && Input(reopened, "Batch window (milliseconds)").Text == windowText
                    && Input(reopened, "Maximum batch size").Text == sizeText
                    && chosen.Equals(new(
                        Choices<ReactivePlotOverflowStrategy>(reopened).SelectedItem,
                        Choices<ReactivePlotErrorMode>(reopened).SelectedItem));
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks only the left button going down on the settings button closes an open popup.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClosesSettings_NeedsALeftPressOnTheButton()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Bool, Gen.Int[0, 2], Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of),
            static input =>
            {
                var (isOpen, button, isPressed, isPreview, isInside) = input;
                System.Windows.Size size = new(LargestForSettings, LargestForSettings);
                var position = isInside ? new Point(LargestForSettings * Middle, LargestForSettings * Middle) : new Point(LargestForSettings + 1, LargestForSettings + 1);
                var closes = LiveChart.ClosesSettings(
                    isOpen,
                    (MouseButton)button,
                    isPressed ? MouseButtonState.Pressed : MouseButtonState.Released,
                    isPreview ? Mouse.PreviewMouseDownEvent : Mouse.MouseDownEvent,
                    size,
                    position);
                return closes == (isOpen && (MouseButton)button == MouseButton.Left && isPressed && isPreview && isInside);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks each kind of series that has settings of its own, or lacks some, every time.</summary>
    /// <param name="type">The kind of series.</param>
    /// <param name="setting">A setting that it offers.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(PlotType.Signal, "Pointer values")]
    [Arguments(PlotType.Bar, "Retained points")]
    [Arguments(PlotType.Area, "Custom baseline")]
    [Arguments(PlotType.Streamer, "Sample interval")]
    public async Task ASeries_OffersTheSettingOfItsType(PlotType type, string setting)
    {
        using var host = new Shown();
        using Signal<ReactivePlotUpdate> feed = new();
        host.Chart.ReactivePlotSources = [ReactivePlotSource.FromUpdates(new(Name, 0), type, feed)];
        feed.OnNext(Points(type, 1));

        var labels = string.Join('|', SeriesLabels(host.Open())[0]);

        await Assert.That(labels).Contains(setting);
    }

    /// <summary>Makes two points for a series.</summary>
    /// <param name="type">The kind of series.</param>
    /// <param name="sequence">The update number.</param>
    /// <returns>The update.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ReactivePlotUpdate Points(PlotType type, long sequence) =>
        new(new(Name, 0), type, ReactivePlotUpdateKind.Replace, ValuesForSettings, ValuesForSettings, PlotXAxisKind.Numeric, sequence);

    /// <summary>Finds every element of a type below an element, in the order they were added.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="root">The element to search.</param>
    /// <returns>The elements.</returns>
    private static List<T> Find<T>(DependencyObject root)
        where T : DependencyObject
    {
        List<T> found = [];
        Add(root, found);
        return found;

        static void Add(DependencyObject element, List<T> found)
        {
            if (element is T match)
            {
                found.Add(match);
            }

            foreach (var child in LogicalTreeHelper.GetChildren(element))
            {
                if (child is DependencyObject dependency)
                {
                    Add(dependency, found);
                }
            }
        }
    }

    /// <summary>Gets the sorted setting names of each series section.</summary>
    /// <param name="popup">The popup content.</param>
    /// <returns>The names for each series.</returns>
    private static List<List<string>> SeriesLabels(DependencyObject popup)
    {
        List<List<string>> sections = [];
        foreach (var expander in Find<Expander>(popup))
        {
            if (!Equals(expander.Header, Name))
            {
                continue;
            }

            List<string> labels = [];
            foreach (var text in Find<TextBlock>((DependencyObject)expander.Content))
            {
                if (text.FontWeight == FontWeights.SemiBold)
                {
                    labels.Add(text.Text);
                }
            }

            labels.Sort(StringComparer.Ordinal);
            sections.Add(labels);
        }

        return sections;
    }

    /// <summary>Finds the bound editor with a description.</summary>
    /// <param name="popup">The popup content.</param>
    /// <param name="description">The description.</param>
    /// <returns>The editor.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static TextBox Editor(DependencyObject popup, string description) =>
        Find<TextBox>(popup).Find(box => Equals(box.ToolTip, description))!;

    /// <summary>Finds the value input with a name.</summary>
    /// <param name="popup">The popup content.</param>
    /// <param name="label">The name.</param>
    /// <returns>The input.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static TextBox Input(DependencyObject popup, string label) => Editor(popup, label);

    /// <summary>Finds the choice with a description.</summary>
    /// <param name="popup">The popup content.</param>
    /// <param name="description">The description.</param>
    /// <returns>The choice.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ComboBox Choice(DependencyObject popup, string description) =>
        Find<ComboBox>(popup).Find(box => Equals(box.ToolTip, description))!;

    /// <summary>Finds the choice among the values of an enumeration.</summary>
    /// <typeparam name="T">The enumeration.</typeparam>
    /// <param name="popup">The popup content.</param>
    /// <returns>The choice.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ComboBox Choices<T>(DependencyObject popup)
        where T : struct, Enum =>
        Find<ComboBox>(popup).Find(static box => box.ItemsSource is T[])!;

    /// <summary>Finds the action button with a name.</summary>
    /// <param name="popup">The popup content.</param>
    /// <param name="label">The name.</param>
    /// <returns>The button.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static AppBarButton Action(DependencyObject popup, string label) =>
        Find<AppBarButton>(popup).Find(button => System.Windows.Automation.AutomationProperties.GetName(button) == label)!;

    /// <summary>Puts text in a bound editor and writes it to the source.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="text">The text.</param>
    private static void Commit(TextBox editor, string text)
    {
        editor.Text = text;
        editor.GetBindingExpression(TextBox.TextProperty)!.UpdateSource();
    }

    /// <summary>Clicks a button and runs the queued work.</summary>
    /// <param name="button">The button.</param>
    private static void Click(Button button)
    {
        button.RaiseEvent(new(ButtonBase.ClickEvent));
        Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.ApplicationIdle);
    }

    /// <summary>A chart in a shown window, with one vertical axis.</summary>
    private sealed class Shown : IDisposable
    {
        /// <summary>The chart and its view model.</summary>
        private readonly ChartHost _host = new();

        /// <summary>The window that shows the chart.</summary>
        private readonly Window _window;

        /// <summary>Initializes a new instance of the <see cref="Shown"/> class.</summary>
        internal Shown()
        {
            Chart.LegendPosition = LegendPosition.Right;
            Model.YAxesSetup(new(["Value"], ["#FFFFFF"]));
            _window = new() { Content = Chart, ShowInTaskbar = false };
            _window.Show();
            Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.ApplicationIdle);
        }

        /// <summary>Gets the chart.</summary>
        internal LiveChart Chart => _host.Chart;

        /// <summary>Gets the chart's view model.</summary>
        internal LiveChartViewModel Model => _host.Model;

        /// <summary>Gets the content of the popup that is open now.</summary>
        internal DependencyObject Popup => ChartPointer.FindSettingsPopup(Chart)!.Child;

        /// <inheritdoc/>
        public void Dispose()
        {
            if (ChartPointer.FindSettingsPopup(Chart) is { } popup)
            {
                popup.IsOpen = false;
            }

            _window.Content = null;
            _window.Close();
            _host.Dispose();
        }

        /// <summary>Opens the settings popup.</summary>
        /// <returns>The popup content.</returns>
        internal DependencyObject Open()
        {
            Click(Chart.PlotSettings);
            return Popup;
        }
    }
}
