// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks search state.</summary>
public sealed class SearchQueryStatePropertyTests
{
    /// <summary>A result count that is more than one.</summary>
    private const int SecondCount = 2;

    /// <summary>Checks a search state trims its query, counts its filters and summarizes its results.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SearchState_DerivesQueryAndSummary()
    {
        var filters = Gen.OneOf(
            Gen.Const((FilterToken[]?)null),
            Gen.Const(static () => new FilterToken("name", FilterOperator.Equals, 1, "one")).Array[0, 3].Select(static items => (FilterToken[]?)items));
        var count = Gen.OneOf(Gen.OneOf((int?)null, 0, 1, SecondCount), Gen.Int.Nullable());
        var inputs = Gen.Select(Generators.OptionalText, Generators.OptionalText, Generators.OptionalText, Gen.Bool, count, filters, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (text, debounced, submitted, searching, results, tokens) = input;
            var state = new SearchQueryState(text, debounced, submitted, searching, results, tokens);
            var summary = results switch
            {
                null => string.Empty,
                1 => "1 result",
                _ => string.Create(CultureInfo.InvariantCulture, $"{results.Value} results"),
            };
            return state.Text == text
                && state.DebouncedText == debounced
                && state.SubmittedText == submitted
                && state.IsSearching == searching
                && state.ResultCount == results
                && ReferenceEquals(state.Filters, tokens)
                && state.NormalizedText == (text?.Trim() ?? string.Empty)
                && state.HasQuery == !string.IsNullOrWhiteSpace(text)
                && state.ActiveFilters.SequenceEqual(tokens ?? [])
                && state.ActiveFilterCount == (tokens?.Length ?? 0)
                && state.IsFiltered == tokens is { Length: > 0 }
                && state.ResultSummary == summary;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
