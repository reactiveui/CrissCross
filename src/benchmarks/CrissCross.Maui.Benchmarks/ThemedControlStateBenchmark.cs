// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using CrissCross.Maui.UI.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;

namespace CrissCross.Maui.Benchmarks;

/// <summary>Measures input handling in the themed controls that keep state between events.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("ThemedControlStateBenchmark")]
public class ThemedControlStateBenchmark
{
    /// <summary>The filter panel.</summary>
    private DataFilterPanel _panel = null!;

    /// <summary>The two states the panel loads in turn.</summary>
    private DataFilterPanelState _state = null!;

    /// <summary>The range picker.</summary>
    private DateTimeRangePicker _picker = null!;

    /// <summary>The range.</summary>
    private DateTimeRange _range = null!;

    /// <summary>The form field.</summary>
    private ReactiveFormField _field = null!;

    /// <summary>The command the controls follow.</summary>
    private Command _first = null!;

    /// <summary>The command that replaces it.</summary>
    private Command _second = null!;

    /// <summary>Builds the controls.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _ = DispatcherProvider.SetCurrent(new ImmediateDispatcher());
        _first = new(static () => { });
        _second = new(static () => { });
        List<FilterDescriptor> descriptors = [new("name", "Name", FilterEditorKind.Text)];
        _state = new(descriptors);
        _panel = new() { ApplyFiltersCommand = _first, FilterPanelState = _state };
        _range = new(DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch.AddDays(1));
        _picker = new() { ApplyRangeCommand = _first, Range = _range };
        _field = new() { Header = "Name", HelperText = "Required field" };
    }

    /// <summary>Types search text, changes the command and applies the filters.</summary>
    /// <returns>Whether the filters applied.</returns>
    [Benchmark]
    public bool ApplyFilters()
    {
        _panel.ApplyFiltersCommand = _second;
        _panel.ApplyFiltersCommand = _first;
        _panel.SearchText = "abc";
        var applied = _panel.ApplyFilters();
        _panel.SearchText = null;
        return applied;
    }

    /// <summary>Changes the command and applies the range.</summary>
    /// <returns>Whether the range applied.</returns>
    [Benchmark]
    public bool ApplyRange()
    {
        _picker.ApplyRangeCommand = _second;
        _picker.ApplyRangeCommand = _first;
        return _picker.ApplyCurrentRange();
    }

    /// <summary>Changes the state of a form field and back.</summary>
    /// <returns>The state.</returns>
    [Benchmark]
    public FormFieldState ChangeFieldState()
    {
        _field.State = FormFieldState.Invalid;
        _field.State = FormFieldState.Normal;
        return _field.State;
    }
}
