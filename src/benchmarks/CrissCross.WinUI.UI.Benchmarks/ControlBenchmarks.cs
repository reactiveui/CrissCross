// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.WinUI.UI.Benchmarks;

/// <summary>Measures the controls on the UI thread as their values change.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("ControlBenchmarks")]
public class ControlBenchmarks : IDisposable
{
    /// <summary>The changes made in one invocation.</summary>
    private const int Repeats = 100;

    /// <summary>The children of each panel.</summary>
    private const int Children = 50;

    /// <summary>The width and height given to a panel.</summary>
    private const double Space = 800D;

    /// <summary>The number of values a rating or color goes through.</summary>
    private const int Values = 5;

    /// <summary>The rating control.</summary>
    private Controls.RatingControl _rating = null!;

    /// <summary>The number box.</summary>
    private Controls.NumberBox _numberBox = null!;

    /// <summary>The color picker.</summary>
    private Controls.ColorPicker _colorPicker = null!;

    /// <summary>The gauge.</summary>
    private CircularGauge _gauge = null!;

    /// <summary>The person picture.</summary>
    private Controls.PersonPicture _person = null!;

    /// <summary>The navigation view.</summary>
    private Controls.NavigationView _navigation = null!;

    /// <summary>The panels that are measured and arranged.</summary>
    private Panel[] _panels = [];

    /// <summary>Makes the controls.</summary>
    /// <returns>A task that completes when the controls are ready.</returns>
    [GlobalSetup]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task Setup() =>
        UiThread.Run(() =>
        {
            _rating = new();
            _numberBox = new();
            _colorPicker = new();
            _gauge = new();
            _person = new();
            _ = _rating.ApplyTemplate();
            _ = _numberBox.ApplyTemplate();
            _ = _colorPicker.ApplyTemplate();
            _ = _gauge.ApplyTemplate();
            _ = _person.ApplyTemplate();

            // The navigation view makes a page only from a registration.
            PageRegistrations.Register(static data => new Microsoft.UI.Xaml.Controls.Grid { DataContext = data });
            PageRegistrations.Register(static data => new Microsoft.UI.Xaml.Controls.StackPanel { DataContext = data });
            _navigation = new();
            _ = _navigation.MenuItems.Add(new Controls.NavigationViewItem(typeof(Microsoft.UI.Xaml.Controls.Grid)));
            _ = _navigation.MenuItems.Add(new Controls.NavigationViewItem(typeof(Microsoft.UI.Xaml.Controls.StackPanel)));
            _panels = [Fill(new WrapPanel()), Fill(new StatusBarPanel()), Fill(new TreeGridHeaderPanel())];
        });

    /// <summary>Releases the controls.</summary>
    /// <returns>A task that completes after the release.</returns>
    [GlobalCleanup]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task Cleanup() => UiThread.Run(Dispose);

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Changes a rating.</summary>
    /// <returns>A task that completes after the changes.</returns>
    [Benchmark(OperationsPerInvoke = Repeats)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task RatingValue() =>
        Repeat(index => _rating.Value = index % Values);

    /// <summary>Changes the number in a number box.</summary>
    /// <returns>A task that completes after the changes.</returns>
    [Benchmark(OperationsPerInvoke = Repeats)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task NumberBoxValue() =>
        Repeat(index => _numberBox.Value = index);

    /// <summary>Changes the color of a color picker.</summary>
    /// <returns>A task that completes after the changes.</returns>
    [Benchmark(OperationsPerInvoke = Repeats)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ColorPickerColor() =>
        Repeat(index => _colorPicker.SelectedColor = Windows.UI.Color.FromArgb(byte.MaxValue, (byte)index, (byte)(index % Values), 0));

    /// <summary>Changes the reading of a gauge.</summary>
    /// <returns>A task that completes after the changes.</returns>
    [Benchmark(OperationsPerInvoke = Repeats)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task GaugeValue() =>
        Repeat(index => _gauge.Value = index);

    /// <summary>Changes the name of a person picture.</summary>
    /// <returns>A task that completes after the changes.</returns>
    [Benchmark(OperationsPerInvoke = Repeats)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task PersonName() =>
        Repeat(index => _person.DisplayName = (index & 1) == 0 ? "Ada Lovelace" : "Grace Hopper");

    /// <summary>Moves between two destinations of a navigation view.</summary>
    /// <returns>A task that completes after the navigation.</returns>
    [Benchmark(OperationsPerInvoke = Repeats)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task Navigate() =>
        Repeat(index => _navigation.Navigate((index & 1) == 0 ? typeof(Microsoft.UI.Xaml.Controls.Grid) : typeof(Microsoft.UI.Xaml.Controls.StackPanel)));

    /// <summary>Measures and arranges panels.</summary>
    /// <returns>A task that completes after the layouts.</returns>
    [Benchmark(OperationsPerInvoke = Repeats)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task PanelLayout() =>
        Repeat(index =>
        {
            var space = Space - (index & 1);
            foreach (var panel in _panels)
            {
                panel.Measure(new(space, space));
                panel.Arrange(new(0, 0, space, space));
            }
        });

    /// <summary>Queues notifications and drops the presenter.</summary>
    /// <returns>A task that completes after the queueing.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task SnackbarQueue() =>
        UiThread.Run(static () =>
        {
            using var presenter = new SnackbarPresenter();
            for (var index = 0; index < Repeats; index++)
            {
                presenter.AddToQue(new(presenter) { Timeout = TimeSpan.FromHours(1) });
            }
        });

    /// <summary>Makes controls and applies their templates.</summary>
    /// <returns>A task that completes after the controls are made.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ApplyTemplates() =>
        UiThread.Run(static () =>
        {
            Control[] controls =
            [
                new Controls.TitleBar(), new DateTimePicker(), new Controls.TimePicker(),
                new Controls.AutoSuggestBox(), new CheckBoxModern(), new Controls.PersonPicture(),
                new Controls.ListView(), new SquareSlider(), new RaisedBorder(), new Controls.PasswordBox(),
            ];
            foreach (var control in controls)
            {
                _ = control.ApplyTemplate();
            }
        });

    /// <summary>Releases the controls that hold resources.</summary>
    /// <param name="disposing">True when the caller releases the object.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _navigation.Dispose();
        _person.Dispose();
    }

    /// <summary>Gives a panel its children.</summary>
    /// <param name="panel">The panel.</param>
    /// <returns>The same panel.</returns>
    private static Panel Fill(Panel panel)
    {
        const double Size = 40D;
        for (var index = 0; index < Children; index++)
        {
            panel.Children.Add(new Microsoft.UI.Xaml.Controls.Border { Width = Size, Height = Size });
        }

        return panel;
    }

    /// <summary>Runs a change many times on the UI thread.</summary>
    /// <param name="change">The change, given the number of the repeat.</param>
    /// <returns>A task that completes after the last change.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Task Repeat(Action<int> change) =>
        UiThread.Run(() =>
        {
            for (var index = 0; index < Repeats; index++)
            {
                change(index);
            }
        });
}
