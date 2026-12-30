// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;
using CrissCross.Maui.UI.Controls;
using Microsoft.Maui.Dispatching;

namespace CrissCross.Maui.Benchmarks;

/// <summary>Measures updating the controls that page, search, edit and show data.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("DataControlBenchmark")]
public class DataControlBenchmark
{
    /// <summary>The number of rows paged.</summary>
    private const int RowCount = 1_000;

    /// <summary>The number of rows on a page.</summary>
    private const int PageSize = 25;

    /// <summary>The pager.</summary>
    private DataPager _pager = null!;

    /// <summary>The property grid.</summary>
    private PropertyGridLite _grid = null!;

    /// <summary>The filter bar.</summary>
    private FilterBar _filterBar = null!;

    /// <summary>The search box.</summary>
    private SearchBox _search = null!;

    /// <summary>The process value.</summary>
    private ProcessValueIndicator _indicator = null!;

    /// <summary>The first search.</summary>
    private SearchQueryState _pumps = null!;

    /// <summary>The second search.</summary>
    private SearchQueryState _valves = null!;

    /// <summary>The first reading.</summary>
    private ProcessValueState _low = null!;

    /// <summary>The second reading.</summary>
    private ProcessValueState _high = null!;

    /// <summary>Whether the next change uses the second value.</summary>
    private bool _second;

    /// <summary>Builds the controls.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _ = DispatcherProvider.SetCurrent(new ImmediateDispatcher());
        FilterToken[] tokens = [new("name", FilterOperator.Contains, "a", "Name contains a"), new("size", FilterOperator.Equals, 1, "Size is 1")];
        _pumps = new("pump", resultCount: PageSize, filters: tokens);
        _valves = new("valve", resultCount: RowCount, filters: tokens);
        _low = new("Flow", 1, "l/s", 0, RowCount);
        _high = new("Flow", PageSize, "l/s", 0, RowCount);
        PropertyDescriptorModel[] properties = [new("name", "Name", new() { Value = "Pump" }), new("size", "Size", new() { Value = "Large" })];
        _pager = new() { PaginationState = new(0, PageSize, RowCount) };
        _grid = new() { PropertyGridState = new(properties) };
        _filterBar = new();
        _search = new();
        _indicator = new();
    }

    /// <summary>Moves to another page.</summary>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ChangePage() => _pager.MoveToPage(Next() ? 1 : 0);

    /// <summary>Edits a property.</summary>
    /// <returns>Whether the value was taken.</returns>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public bool EditProperty() => _grid.EditProperty("name", Next() ? "Valve" : "Pump");

    /// <summary>Shows the filters of another search.</summary>
    [Benchmark]
    public void ChangeFilters() => _filterBar.SearchState = Next() ? _valves : _pumps;

    /// <summary>Gives the search box another state and submits it.</summary>
    /// <returns>Whether it was submitted.</returns>
    [Benchmark]
    public bool Search()
    {
        _search.SearchState = Next() ? _valves : _pumps;
        return _search.SubmitSearch();
    }

    /// <summary>Shows a new reading.</summary>
    [Benchmark]
    public void ChangeReading() => _indicator.State = Next() ? _high : _low;

    /// <summary>Alternates between the two values, so that every call is a change.</summary>
    /// <returns>Whether to use the second value.</returns>
    private bool Next() => _second = !_second;
}
