// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;

namespace CrissCross.Core.Benchmarks;

/// <summary>Measures the shared models that controls build and read while an app runs.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("ControlModelBenchmark")]
public class ControlModelBenchmark
{
    /// <summary>The number of results of the search.</summary>
    private const int ResultCount = 42;

    /// <summary>The time a range is built from.</summary>
    private static readonly DateTimeOffset _now = new(2026, 3, 1, 12, 0, 0, TimeSpan.Zero);

    /// <summary>The filter field.</summary>
    private FilterDescriptor _descriptor = null!;

    /// <summary>The filter.</summary>
    private FilterExpression _expression = null!;

    /// <summary>A group of unchanged properties.</summary>
    private PropertyDescriptorGroup _group = null!;

    /// <summary>A search with a query and a count.</summary>
    private SearchQueryState _search = null!;

    /// <summary>Builds the inputs.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _descriptor = new("name", "Name", FilterEditorKind.Text);
        _expression = new("name", FilterOperator.Contains, "a");
        _group = new("General", [new PropertyDescriptorModel("name", "Name"), new PropertyDescriptorModel("size", "Size")]);
        _search = new("pump", resultCount: ResultCount);
    }

    /// <summary>Makes the token shown for a chosen filter.</summary>
    /// <returns>The token.</returns>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public FilterToken Token() => _descriptor.CreateToken("a");

    /// <summary>Makes the token of an expression.</summary>
    /// <returns>The token.</returns>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public FilterToken ExpressionToken() => _expression.ToToken(_descriptor);

    /// <summary>Asks a property group whether anything changed or is wrong.</summary>
    /// <returns>Whether it did.</returns>
    [Benchmark]
    public bool GroupFlags() => _group.HasValidationErrors || _group.HasModifiedDescriptors;

    /// <summary>Reads what a search box shows.</summary>
    /// <returns>The length of the text.</returns>
    [Benchmark]
    public int SearchText() => _search.NormalizedText.Length + _search.ActiveFilterCount + _search.ResultSummary.Length;

    /// <summary>Makes the range of a preset.</summary>
    /// <returns>The range.</returns>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public DateTimeRange PresetRange() => DateTimeRangePresetDefinition.LastSevenDays.CreateRange(_now);

    /// <summary>Makes the status of a command that is running.</summary>
    /// <returns>The status.</returns>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public CommandButtonStatus ButtonStatus() => CommandButtonStatus.Executing(true);
}
