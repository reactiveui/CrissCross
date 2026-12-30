// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using BenchmarkDotNet.Attributes;
using CrissCross.Maui.UI.Controls;
using Microsoft.Maui.Dispatching;

namespace CrissCross.Maui.Benchmarks;

/// <summary>Measures choosing something in the selection controls.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("SelectionControlBenchmark")]
public class SelectionControlBenchmark
{
    /// <summary>The chip group.</summary>
    private ChipGroup _chips = null!;

    /// <summary>The segmented control.</summary>
    private SegmentedControl _segments = null!;

    /// <summary>The stepper.</summary>
    private Stepper _stepper = null!;

    /// <summary>The rating.</summary>
    private RatingControl _rating = null!;

    /// <summary>The theme switcher.</summary>
    private ThemeSwitcher _theme = null!;

    /// <summary>The stepper on its first step.</summary>
    private StepperState _firstStep = null!;

    /// <summary>The stepper on its second step.</summary>
    private StepperState _secondStep = null!;

    /// <summary>The chips with the first one selected.</summary>
    private ChipGroupState _firstChips = null!;

    /// <summary>The chips with the second one selected.</summary>
    private ChipGroupState _secondChips = null!;

    /// <summary>The segments with the first one selected.</summary>
    private SegmentedSelectionState _firstSegments = null!;

    /// <summary>The segments with the second one selected.</summary>
    private SegmentedSelectionState _secondSegments = null!;

    /// <summary>Whether the next change uses the second value.</summary>
    private bool _second;

    /// <summary>Builds the controls.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _ = DispatcherProvider.SetCurrent(new ImmediateDispatcher());
        string[] keys = ["a", "b", "c"];
        var chips = Array.ConvertAll(keys, static key => new ChipModel(key, key));
        var segments = Array.ConvertAll(keys, static key => new SegmentItem(key, key));
        var steps = Array.ConvertAll(keys, static key => new StepDescriptor(key, key));
        _firstChips = new(chips);
        _secondChips = new(Array.ConvertAll(keys, static key => new ChipModel(key, key.ToUpperInvariant())));
        _firstSegments = new(segments, "a");
        _secondSegments = new(segments, "b");
        _chips = new() { State = _firstChips };
        _segments = new() { State = _firstSegments };
        _firstStep = new(steps, "a");
        _secondStep = new(steps, "b");
        _stepper = new() { StepperState = _firstStep };
        _rating = new();
        _theme = new() { ThemeState = new(ThemeChoice.Light, ThemeChoice.Light) };
    }

    /// <summary>Selects another chip.</summary>
    /// <returns>Whether it was selected.</returns>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public bool SelectChip() => _chips.SelectChip(Next() ? "b" : "a");

    /// <summary>Selects another segment.</summary>
    /// <returns>Whether it was selected.</returns>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public bool SelectSegment() => _segments.SelectSegment(Next() ? "b" : "a");

    /// <summary>Gives the chip group another state.</summary>
    [Benchmark]
    public void ChangeChips() => _chips.State = Next() ? _secondChips : _firstChips;

    /// <summary>Gives the segmented control another state.</summary>
    [Benchmark]
    public void ChangeSegments() => _segments.State = Next() ? _secondSegments : _firstSegments;

    /// <summary>Moves the stepper.</summary>
    [Benchmark]
    public void ChangeStep() => _stepper.StepperState = Next() ? _secondStep : _firstStep;

    /// <summary>Changes the rating.</summary>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Rate() => _rating.SetRating(Next() ? _rating.MaxRating : 1);

    /// <summary>Chooses another theme.</summary>
    /// <returns>Whether it was chosen.</returns>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public bool SelectTheme() => _theme.SelectTheme(Next() ? ThemeChoice.Dark : ThemeChoice.Light);

    /// <summary>Alternates between the two values, so that every call is a change.</summary>
    /// <returns>Whether to use the second value.</returns>
    private bool Next() => _second = !_second;
}
