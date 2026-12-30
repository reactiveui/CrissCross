// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using BenchmarkDotNet.Attributes;
using CrissCross.Avalonia.UI.Controls;
using CalendarDatePicker = CrissCross.Avalonia.UI.Controls.CalendarDatePicker;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Benchmarks;

/// <summary>Measures building the small controls from their templates and changing their values.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("ControlStateBenchmark")]
public class ControlStateBenchmark
{
    /// <summary>The width and height of the windows.</summary>
    private const int Side = 600;

    /// <summary>A rating.</summary>
    private const int Rating = 3;

    /// <summary>The year of the dates.</summary>
    private const int Year = 2030;

    /// <summary>The colour picker.</summary>
    private ColorPicker _picker = null!;

    /// <summary>The colour selector.</summary>
    private ColorSelector _selector = null!;

    /// <summary>The rating control.</summary>
    private RatingControl _rating = null!;

    /// <summary>The date and time picker.</summary>
    private DateTimePicker _date = null!;

    /// <summary>The gauge.</summary>
    private CircularGauge _gauge = null!;

    /// <summary>The square slider.</summary>
    private SquareSlider _slider = null!;

    /// <summary>Whether the next change goes the other way.</summary>
    private bool _odd;

    /// <summary>Shows the controls whose values are changed.</summary>
    /// <returns>A task that completes when everything is ready.</returns>
    [GlobalSetup]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task SetupAsync() => HeadlessUi.RunAsync(() =>
    {
        _picker = new();
        _selector = new();
        _rating = new();
        _date = new();
        _gauge = new();
        _slider = new();
        Control[] shown = [_picker, _selector, _rating, _date, _gauge, _slider];
        foreach (var control in shown)
        {
            _ = Show(control);
        }
    });

    /// <summary>Builds each small control on screen once.</summary>
    /// <returns>A task for the work.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task CreateControlsAsync() => HeadlessUi.RunAsync(static () =>
    {
        Show(new ColorPicker()).Close();
        Show(new ColorSelector()).Close();
        Show(new RatingControl()).Close();
        Show(new SegmentedControl()).Close();
        Show(new DateTimePicker()).Close();
        Show(new CircularGauge()).Close();
        Show(new SquareSlider()).Close();
        Show(new CalendarDatePicker()).Close();
        Show(new BreadcrumbBar()).Close();
        Show(new AppBar()).Close();
    });

    /// <summary>Changes the colour of the picker and of the selector.</summary>
    /// <returns>A task for the work.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ChangeColourAsync() => HeadlessUi.RunAsync(() =>
    {
        _odd = !_odd;
        var colour = _odd ? Colors.CornflowerBlue : Colors.DarkOrange;
        _picker.Color = colour;
        _selector.SelectedColor = colour;
        Dispatcher.UIThread.RunJobs();
    });

    /// <summary>Changes the values of the rating, date, gauge and slider.</summary>
    /// <returns>A task for the work.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ChangeValuesAsync() => HeadlessUi.RunAsync(() =>
    {
        _odd = !_odd;
        var value = _odd ? Rating : 1;
        _rating.Value = value;
        _date.SelectedDate = new DateTimeOffset(Year, value, value, value, 0, 0, TimeSpan.Zero);
        _gauge.Value = value;
        _slider.ValueX = value;
        Dispatcher.UIThread.RunJobs();
    });

    /// <summary>Shows content in a new window and lays it out.</summary>
    /// <param name="content">The content.</param>
    /// <returns>The window.</returns>
    private static Window Show(Control content)
    {
        var window = new Window { Content = content, Width = Side, Height = Side };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }
}
