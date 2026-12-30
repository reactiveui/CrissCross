// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using CrissCross.Plot;
#if PLOT_MAUI
using Microsoft.Maui.Controls;
#elif PLOT_AVALONIA
using Avalonia.Controls;
using Avalonia.Threading;
#else
using System.Windows.Controls;
using System.Windows.Threading;
#endif

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks the lists of a chart keep their order, and tell the controls bound to them about changes on the UI thread.</summary>
public sealed class ChartListChangesTests
{
    /// <summary>Where the items that follow the two removed ones start.</summary>
    private const int AfterRemoved = 4;

    /// <summary>The names of the series and menu entries, in the order they are added.</summary>
    private static readonly string[] Names = ["A", "B", "C", "D", "E", "F", "G", "H"];

    /// <summary>The names left after the second and fourth are removed.</summary>
    private static readonly string[] Kept = ["A", "C", "E", "F", "G", "H"];

    /// <summary>The colors a user can pick, in the order they are offered.</summary>
    private static readonly string[] Colors = ["Blue", "Red", "Orange", "Yellow", "Green", "Brown", "Violet", "Pink", "Gray"];

    /// <summary>The choices of visibility, in the order they are offered.</summary>
    private static readonly string[] Visibilities = ["Visible", "Invisible"];

    /// <summary>Checks series keep the order they were added in.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Series_KeepTheOrderTheyWereAddedIn()
    {
        using var host = new ChartHost();
        var model = host.Model;
        var adapters = AddSeries(model, Names);
        adapters[1].Dispose();
        adapters[3].Dispose();
        Pump();
        var result = new SeriesKeepTheOrderTheyWereAddedInObservation(
            Map(model.SeriesSettings, static settings => settings.Key.Name!),
            Map(model.SeriesSettings, static settings => settings.Color),
            Map(model.PlotLinesCollectionUI, static line => line.ChartSettings.Color),
            Map(model.ChartObjectsCollection, static item => item.Color));

        await Assert.That(result.Settings.AsSpan().SequenceEqual(Kept)).IsTrue();
        await Assert.That(result.LineColors.AsSpan().SequenceEqual(result.SettingColors)).IsTrue();
        await Assert.That(result.ObjectColors.AsSpan().SequenceEqual(result.SettingColors)).IsTrue();
    }

    /// <summary>Checks menu entries keep the order they were given in.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task MenuEntries_KeepTheOrderTheyWereGivenIn()
    {
        using var host = new ChartHost();
        var model = host.Model;
        var entries = Array.ConvertAll(Names, static name => new ChartObjects(name));
        model.InitializeControlMenu(entries);
        Pump();
        var added = Map(model.ControlMenu, static item => item.ItemName!);
        model.InitializeControlMenu(Array.FindAll(entries, static entry => entry.ItemName is not ("B" or "D")));
        Pump();
        var (all, fewer) = new MenuEntriesKeepTheOrderTheyWereGivenInObservation(added, Map(model.ControlMenu, static item => item.ItemName!));

        await Assert.That(all.AsSpan().SequenceEqual(Names)).IsTrue();
        await Assert.That(fewer.AsSpan().SequenceEqual(Kept)).IsTrue();
    }

    /// <summary>Checks axes keep the order they were added in.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Axes_KeepTheOrderTheyWereAddedIn()
    {
        using var host = new ChartHost();
        var model = host.Model;
        var axes = Array.ConvertAll(Names, _ => (IYAxis)host.Model.Control.Plot.Axes.AddRightAxis());
        foreach (var axis in axes)
        {
            model.Axes.Add(axis);
        }

        _ = model.Axes.Remove(axes[1]);
        _ = model.Axes.Remove(axes[3]);
        var isKept = Map(model.Axes, static axis => axis).AsSpan().SequenceEqual((IYAxis[])[axes[0], axes[2], .. axes.AsSpan(AfterRemoved)]);

        await Assert.That(isKept).IsTrue();
    }

    /// <summary>Checks the colors and visibilities a user can pick are offered in a fixed order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Choices_AreOfferedInOrder()
    {
        using var model = new RightPropertiesViewModel();
        var (colors, visibilities) = new ChoicesAreOfferedInOrderObservation(Map(model.LineColors, static color => color), Map(model.Visibilities, static choice => choice));

        await Assert.That(colors.AsSpan().SequenceEqual(Colors)).IsTrue();
        await Assert.That(visibilities.AsSpan().SequenceEqual(Visibilities)).IsTrue();
    }

    /// <summary>Checks changes made on another thread reach bound controls on the UI thread, in the order they were made.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task ChangesFromAnotherThread_AreRaisedOnTheUiThreadInOrder()
    {
        using var host = new ChartHost();
        var model = host.Model;
        var userInterface = Environment.CurrentManagedThreadId;
        List<int> threads = [];
        Watch(model.PlotLinesCollectionUI, threads);
        Watch(model.ChartObjectsCollection, threads);
        Watch(model.SeriesSettings, threads);
        Watch(model.ControlMenu, threads);
        Bind(model.PlotLinesCollectionUI);
        Bind(model.ChartObjectsCollection);
        Bind(model.SeriesSettings);
        Bind(model.ControlMenu);

        Exception? failure = null;
        var worker = new Thread(() =>
        {
            try
            {
                var adapters = AddSeries(model, Names);
                adapters[1].Dispose();
                adapters[3].Dispose();
                model.InitializeControlMenu(Array.ConvertAll(Kept, static name => new ChartObjects(name)));
            }
            catch (Exception exception)
            {
                failure = exception;
            }
        });
        worker.Start();
        worker.Join();
        Pump();
        var result = new ChangesFromAnotherThreadAreRaisedOnTheUiThreadInOrderObservation(
            failure?.ToString() ?? string.Empty,
            threads.Count,
            threads.FindAll(thread => thread != userInterface).Count,
            Map(model.SeriesSettings, static settings => settings.Key.Name!),
            Map(model.SeriesSettings, static settings => settings.Color),
            Map(model.PlotLinesCollectionUI, static line => line.ChartSettings.Color),
            Map(model.ChartObjectsCollection, static item => item.Color),
            Map(model.ControlMenu, static item => item.ItemName!));

        await Assert.That(result.Failure).IsEqualTo(string.Empty);
        await Assert.That(result.Events).IsGreaterThan(0);
        await Assert.That(result.OffUi).IsEqualTo(0);
        await Assert.That(result.Settings.AsSpan().SequenceEqual(Kept)).IsTrue();
        await Assert.That(result.LineColors.AsSpan().SequenceEqual(result.SettingColors)).IsTrue();
        await Assert.That(result.ObjectColors.AsSpan().SequenceEqual(result.SettingColors)).IsTrue();
        await Assert.That(result.Menu.AsSpan().SequenceEqual(Kept)).IsTrue();
    }

    /// <summary>Reads one value from each item of a list, in the order of the list.</summary>
    /// <typeparam name="TItem">The item type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="items">The list.</param>
    /// <param name="read">Reads the value.</param>
    /// <returns>The values.</returns>
    private static TValue[] Map<TItem, TValue>(IEnumerable<TItem> items, Func<TItem, TValue> read)
    {
        List<TValue> values = [];
        foreach (var item in items)
        {
            values.Add(read(item));
        }

        return [.. values];
    }

    /// <summary>Draws one data logger series for each name.</summary>
    /// <param name="model">The chart.</param>
    /// <param name="names">The series names.</param>
    /// <returns>The adapters, in the order of the names.</returns>
    private static IReactivePlotAdapter[] AddSeries(LiveChartViewModel model, string[] names)
    {
#if PLOT_MAUI
        var factory = new MauiReactivePlotAdapterFactory(model);
#elif PLOT_AVALONIA
        var factory = new AvaloniaReactivePlotAdapterFactory(model);
#else
        var factory = new WpfReactivePlotAdapterFactory(model);
#endif
        return Array.ConvertAll(names, name => factory.Create(new(name, 0), PlotType.DataLogger));
    }

    /// <summary>Notes the thread of every change to a list.</summary>
    /// <param name="list">The list.</param>
    /// <param name="threads">Receives the thread of each change.</param>
    private static void Watch(object list, List<int> threads) =>
        ((INotifyCollectionChanged)list).CollectionChanged += (_, _) =>
        {
            lock (threads)
            {
                threads.Add(Environment.CurrentManagedThreadId);
            }
        };

    /// <summary>Binds a control to a list.</summary>
    /// <param name="list">The list.</param>
    private static void Bind(System.Collections.IEnumerable list)
    {
#if PLOT_MAUI
        BindableLayout.SetItemsSource(new VerticalStackLayout(), list);
#else
        _ = new ItemsControl { ItemsSource = list };
#endif
    }

    /// <summary>Runs the work that waits for the UI thread.</summary>
    private static void Pump()
    {
#if PLOT_MAUI
        PlotTestApp.Drain();
#elif PLOT_AVALONIA
        Dispatcher.UIThread.RunJobs();
#else
        Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.ContextIdle);
#endif
    }
}
