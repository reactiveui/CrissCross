// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;
using CrissCross.Maui.UI.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;

namespace CrissCross.Maui.Benchmarks;

/// <summary>Measures updating the controls that frame other content.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("LayoutControlBenchmark")]
public class LayoutControlBenchmark
{
    /// <summary>The expander.</summary>
    private CardExpander _expander = null!;

    /// <summary>The colour card.</summary>
    private CardColor _color = null!;

    /// <summary>The person picture.</summary>
    private PersonPicture _person = null!;

    /// <summary>Whether the next change uses the second value.</summary>
    private bool _second;

    /// <summary>Builds the controls.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _ = DispatcherProvider.SetCurrent(new ImmediateDispatcher());
        _expander = new() { Header = new Label { Text = "Details" }, ExpandedContent = new Label { Text = "More" } };
        _color = new() { Title = "Accent" };
        _person = new();
    }

    /// <summary>Opens or closes the expander.</summary>
    [Benchmark]
    public void Expand() => _expander.IsExpanded = Next();

    /// <summary>Shows another colour.</summary>
    [Benchmark]
    public void ChangeColor() => _color.Color = Next() ? Colors.Red : Colors.Blue;

    /// <summary>Shows another person.</summary>
    [Benchmark]
    public void ChangePerson() => _person.DisplayName = Next() ? "Ada Lovelace" : "Grace Hopper";

    /// <summary>Alternates between the two values, so that every call is a change.</summary>
    /// <returns>Whether to use the second value.</returns>
    private bool Next() => _second = !_second;
}
