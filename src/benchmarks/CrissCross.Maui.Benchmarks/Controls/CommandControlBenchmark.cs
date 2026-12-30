// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;
using CrissCross.Maui.UI.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;

namespace CrissCross.Maui.Benchmarks;

/// <summary>Measures the state changes of the button controls.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("CommandControlBenchmark")]
public class CommandControlBenchmark
{
    /// <summary>The command button.</summary>
    private CommandButton _button = null!;

    /// <summary>The button that can cancel.</summary>
    private AsyncCommandButton _async = null!;

    /// <summary>The card action.</summary>
    private CardAction _cardAction = null!;

    /// <summary>The chip.</summary>
    private Chip _chip = null!;

    /// <summary>The first chip model.</summary>
    private ChipModel _open = null!;

    /// <summary>The second chip model.</summary>
    private ChipModel _closed = null!;

    /// <summary>Whether the next change uses the second value.</summary>
    private bool _second;

    /// <summary>Builds the controls.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _ = DispatcherProvider.SetCurrent(new ImmediateDispatcher());
        _button = new() { Text = "Save", Command = new Command(static () => { }) };
        _async = new() { Text = "Load", Command = new Command(static () => { }), CancelCommand = new Command(static () => { }) };
        _cardAction = new() { Text = "Open" };
        _chip = new();
        _open = new("open", "Open");
        _closed = new("closed", "Closed", new() { IsSelected = true });
    }

    /// <summary>Starts or ends a command.</summary>
    [Benchmark]
    public void ChangeExecuting() => _button.IsExecuting = Next();

    /// <summary>Starts or ends a command that can be cancelled.</summary>
    [Benchmark]
    public void ChangeCancellableExecuting() => _async.IsExecuting = Next();

    /// <summary>Shows or hides the chevron.</summary>
    [Benchmark]
    public void ChangeChevron() => _cardAction.IsChevronVisible = Next();

    /// <summary>Gives the chip another model.</summary>
    [Benchmark]
    public void ChangeChip() => _chip.Model = Next() ? _closed : _open;

    /// <summary>Alternates between the two values, so that every call is a change.</summary>
    /// <returns>Whether to use the second value.</returns>
    private bool Next() => _second = !_second;
}
