// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks page requests and the search they carry.</summary>
public sealed class PageRequestPropertyTests
{
    /// <summary>The largest page index and size.</summary>
    private const int Largest = 1_000;

    /// <summary>The most filters.</summary>
    private const int MaximumFilters = 4;

    /// <summary>The number of ordinary page numbers drawn for each largest one.</summary>
    private const int OrdinaryPageWeight = 4;

    /// <summary>Checks out of range input is corrected and the query flags follow the text and filters.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Request_CorrectsItsInput()
    {
        var filter = Gen.OneOf("x", "y").Select(static value => new FilterToken("name", FilterOperator.Equals, value, value));
        var inputs = Gen.Select(Gen.Int[-1, Largest], Gen.Int[-1, Largest], Gen.OneOf(null, string.Empty, " ", "name"), filter.Array[0, MaximumFilters], Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (index, size, text, filters) = input;
            var request = new PageRequest(index, size, text, false, new SearchQueryState(text, filters: filters));
            var hasText = !string.IsNullOrWhiteSpace(text);
            return request.PageIndex == Math.Max(0, index)
                && request.PageSize == Math.Max(1, size)
                && request.Offset == Math.Max(0, index) * Math.Max(1, size)
                && request.HasSort == hasText
                && request.HasQuery == (hasText || filters.Length > 0)
                && request.FilterSnapshotKey == string.Join('|', Array.ConvertAll(filters, static token => token.Key));
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a page request keeps its sort and query, and shows a one-based page number.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PageRequest_KeepsItsSortAndQuery()
    {
        var index = Weighted.Choose(Weighted.Of(1, Gen.Const(int.MaxValue)), Weighted.Of(OrdinaryPageWeight, Gen.Int[-2, 100]));
        var inputs = Gen.Select(index, Gen.Int[-2, 100], Generators.OptionalText, Gen.Bool, Gen.Bool, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (page, size, sort, descending, searched) = input;
            var query = searched ? new SearchQueryState("text") : null;
            var request = new PageRequest(page, size, sort, descending, query);
            var shown = string.Create(CultureInfo.InvariantCulture, $"Page {Math.Max(0L, page) + 1}, {Math.Max(1, size)} per page");
            return request.SortKey == sort
                && request.SortDescending == descending
                && ReferenceEquals(request.QueryState, query)
                && request.HasQuery == searched
                && request.ActiveFilters.Count == 0
                && request.DisplayText == shown
                && new PageRequest(page, size) is { SortKey: null, SortDescending: false, QueryState: null, HasSort: false }
                && new PageRequest(page, size, sort) is { SortDescending: false, QueryState: null }
                && new PageRequest(page, size, sort, descending) is { QueryState: null };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
