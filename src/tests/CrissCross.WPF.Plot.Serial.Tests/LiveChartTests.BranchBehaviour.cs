// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using System.Windows.Input;
using CrissCross.Plot;
using CsCheck;
#if REACTIVE_SHIM
using AppBarIcons = CrissCross.Reactive.WPF.UI.Controls.AppBarIcons;
#else
using AppBarIcons = CrissCross.WPF.UI.Controls.AppBarIcons;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Tests of the chart view in the states it is seldom in.</summary>
public sealed partial class LiveChartTests
{
    /// <summary>A title given to a chart.</summary>
    private const string Title = "title";

    /// <summary>A point window given to a chart.</summary>
    private const int Window = 7;

    /// <summary>The size of the picture a plot is drawn at.</summary>
    private const int Side = 400;

    /// <summary>The clicks that show a legend and then hide it.</summary>
    private const int ClicksToShowAndHide = 2;

    /// <summary>Verifies a chart without a view model keeps the values set on it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_WithoutAViewModel_KeepTheirValues()
    {
        LiveChart chart = new() { ViewModel = null };
        chart.TitleContent = Title;
        chart.NumberPointsPlotted = Window;
        chart.LegendPosition = LegendPosition.Right;
        chart.UseFixedNumberOfPoints = !chart.UseFixedNumberOfPoints;

        var kept = new TitleContentNumberPointsPlottedAndLegendPosition(chart.TitleContent, chart.NumberPointsPlotted, chart.LegendPosition);

        await Assert.That(kept).IsEqualTo(new(Title, Window, LegendPosition.Right));
    }

    /// <summary>Verifies only signal series show pointer values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SynchronizePointerValues_MarksOnlySignalSeries()
    {
        LiveChart chart = new();
        PlotType[] types = [PlotType.Signal, PlotType.SignalXY, PlotType.Scatter];
        foreach (var type in types)
        {
            chart.ViewModel!.SeriesSettings.Add(new(new(type.ToString(), 0), type, "Red"));
        }

        ChartPointerRules.SynchronizePointerValues(chart.ViewModel!.SeriesSettings, chart.ViewModel.PlotLinesCollectionUI, true);
        System.Text.StringBuilder marks = new();
        foreach (var settings in chart.ViewModel.SeriesSettings)
        {
            _ = marks.Append(settings.IsCrossHairVisible ? 'y' : 'n');
        }

        var shown = marks.ToString();

        await Assert.That(shown).IsEqualTo("yyn");
    }

    /// <summary>Verifies a chart that lost its view model leaves the lines of that model alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CrossHair_AfterTheViewModelIsRemoved_DoesNotChangeItsLines()
    {
        LiveChart chart = new();
        var model = chart.ViewModel!;
        chart.AssignLiveChartData(new LiveChart.SignalEnumObsTicks([new SilentTicks()]), UserPlotType.SignalEnumObsTicks);
        var line = model.PlotLinesCollectionUI[0].ChartSettings;
        model.CrossHairEnabled = true;
        var whileConnected = line.IsCrossHairVisible;
        chart.ViewModel = null;
        model.CrossHairEnabled = false;

        var (connected, removed) = new WhileConnectedAndIsCrossHairVisible(whileConnected, line.IsCrossHairVisible);

        using (Assert.Multiple())
        {
            await Assert.That(connected).IsTrue();
            await Assert.That(removed).IsTrue();
        }
    }

    /// <summary>Verifies the pointer shows a drag cursor only over a line that can be dragged.</summary>
    /// <param name="isDraggable">Whether the line under the pointer can be dragged.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task MovePointer_ShowsDraggingOnlyOverADraggableLine(bool isDraggable)
    {
        LiveChart chart = new();
        chart.ViewModel!.AddCrosshair();
        var lines = chart.ViewModel.CrosshairCollection[0].PlotLine!;
        lines.HorizontalLine.IsDraggable = isDraggable;
        lines.VerticalLine.IsDraggable = isDraggable;
        var plot = chart.ViewModel.WpfPlot1vm!.Plot;
        ChartPointer.ToggleLock(chart);
        chart.ViewModel.YAxisList[0].IsVisible = true;
        plot.Axes.SetLimitsX(-Window, Window, chart.ViewModel.XAxis1);
        plot.Axes.SetLimitsY(-Window, Window, chart.ViewModel.YAxisList[0]);
        using var picture = plot.GetImage(Side, Side);
        ChartPointer.PutUnderPointer(chart, new(lines.VerticalLine.X, lines.HorizontalLine.Y));
        Mouse.OverrideCursor = Cursors.Wait;
        ChartPointer.Move(chart);
        var after = Mouse.OverrideCursor;
        Mouse.OverrideCursor = null;

        var changed = DragName(after);

        await Assert.That(changed).IsEqualTo(isDraggable ? "drag" : "arrow");
    }

    /// <summary>Verifies unloading the chart drops the connection to its sources.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Unloaded_DisconnectsTheSources()
    {
        CountedSource updates = new();
        LiveChart chart = new();
        chart.RaiseEvent(new(FrameworkElement.LoadedEvent));
        chart.ReactivePlotSources = [ReactivePlotSource.FromUpdates(new("series", 0), PlotType.Signal, updates)];
        var connected = updates.Subscribers;
        chart.RaiseEvent(new(FrameworkElement.UnloadedEvent));

        var (whileLoaded, afterwards) = new ConnectedAndSubscribers(connected, updates.Subscribers);

        using (Assert.Multiple())
        {
            await Assert.That(whileLoaded).IsEqualTo(1);
            await Assert.That(afterwards).IsEqualTo(0);
        }
    }

    /// <summary>Verifies the settings open after the chart has dropped its connection, and say no state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenPlotSettings_WithoutAConnection_ShowsNoState()
    {
        LiveChart chart = new();
        chart.RaiseEvent(new(FrameworkElement.LoadedEvent));
        chart.ReactivePlotSources = [ReactivePlotSource.FromUpdates(new("series", 0), PlotType.Signal, new CountedSource())];
        chart.RaiseEvent(new(FrameworkElement.UnloadedEvent));
        using var host = ChartPointer.HostUnseen(chart);
        chart.PlotSettings.RaiseEvent(new(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
        var popup = ChartPointer.FindSettingsPopup(chart)!;
        var shown = Texts(popup.Child);
        popup.IsOpen = false;

        await Assert.That(shown).Contains("State: .");
    }

    /// <summary>Verifies the series selector shows the legend of the chosen place, and hides it again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SeriesSelector_ShowsAndHidesTheChosenLegend()
    {
        LiveChart chart = new();
        using var host = ChartPointer.HostUnseen(chart);
        chart.PlotSettings.RaiseEvent(new(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
        var popup = ChartPointer.FindSettingsPopup(chart)!;
        var selector = Find(popup.Child, "Series selector")!;
        chart.TopLegendViewer.Visibility = Visibility.Collapsed;
        chart.RightLegendViewer.Visibility = Visibility.Collapsed;
        System.Text.StringBuilder states = new();
        foreach (var position in new[] { LegendPosition.Top, LegendPosition.Right })
        {
            chart.LegendPosition = position;
            chart.TopLegendViewer.Visibility = Visibility.Collapsed;
            chart.RightLegendViewer.Visibility = Visibility.Collapsed;
            for (var click = 0; click < ClicksToShowAndHide; click++)
            {
                selector.RaiseEvent(new(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
                _ = states.Append(chart.TopLegendViewer.Visibility == Visibility.Visible ? 'T' : '-')
                    .Append(chart.RightLegendViewer.Visibility == Visibility.Visible ? 'R' : '-')
                    .Append(' ');
            }
        }

        popup.IsOpen = false;

        var seen = states.ToString();

        await Assert.That(seen).IsEqualTo("T- -- -R -- ");
    }

    /// <summary>Verifies a settings value that is not text is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SettingsValue_ThatIsNotText_IsRefused()
    {
        var isValid = new LiveChart.SettingsValueValidationRule(nameof(LiveChart.NumberPointsPlotted)).Validate(Window, CultureInfo.InvariantCulture).IsValid;

        await Assert.That(isValid).IsFalse();
    }

    /// <summary>Says whether a cursor is one of the two shown over a line that can be dragged.</summary>
    /// <param name="cursor">The cursor.</param>
    /// <returns>The name of its kind.</returns>
    private static string DragName(System.Windows.Input.Cursor? cursor) => cursor == Cursors.SizeNS || cursor == Cursors.SizeWE ? "drag" : "arrow";

    /// <summary>Finds the button with an automation name in a part of the settings.</summary>
    /// <param name="root">The part.</param>
    /// <param name="name">The name.</param>
    /// <returns>The button, or null.</returns>
    private static System.Windows.Controls.Button? Find(DependencyObject root, string name)
    {
        if (root is System.Windows.Controls.Button button && System.Windows.Automation.AutomationProperties.GetName(button) == name)
        {
            return button;
        }

        foreach (var child in LogicalTreeHelper.GetChildren(root))
        {
            if (child is DependencyObject element && Find(element, name) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    /// <summary>Joins the text shown in a part of the settings.</summary>
    /// <param name="root">The part.</param>
    /// <returns>The text.</returns>
    private static string Texts(DependencyObject root)
    {
        if (root is System.Windows.Controls.TextBlock block)
        {
            return $"{block.Text}\n";
        }

        System.Text.StringBuilder found = new();
        foreach (var child in LogicalTreeHelper.GetChildren(root))
        {
            if (child is DependencyObject element)
            {
                _ = found.Append(Texts(element));
            }
        }

        return found.ToString();
    }

    /// <summary>A signal stream that never publishes.</summary>
    private sealed class SilentTicks : IObservable<PlotSeriesPoints>
    {
        /// <inheritdoc />
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public IDisposable Subscribe(IObserver<PlotSeriesPoints> observer) => new ActionDisposable(static () => { });
    }

    /// <summary>A source of updates that counts who is listening.</summary>
    private sealed class CountedSource : IObservable<ReactivePlotUpdate>
    {
        /// <summary>Gets the number of current listeners.</summary>
        public int Subscribers { get; private set; }

        /// <inheritdoc />
        public IDisposable Subscribe(IObserver<ReactivePlotUpdate> observer)
        {
            Subscribers++;
            return new ActionDisposable(() => Subscribers--);
        }
    }
}
