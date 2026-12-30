// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the filter bar shows each filter and runs its commands.</summary>
public sealed class FilterBarPropertyTests
{
    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var states = OrNull(Word.Select(static word => new SearchQueryState(word)));
        var checks = BindablePropertyCheck.Holds(states, FilterBar.SearchStateProperty, static (FilterBar c) => c.SearchState, static (c, v) => c.SearchState = v)
            + BindablePropertyCheck.Holds(Commands, FilterBar.ClearFiltersCommandProperty, static (FilterBar c) => c.ClearFiltersCommand, static (c, v) => c.ClearFiltersCommand = v)
            + BindablePropertyCheck.Holds(Commands, FilterBar.RemoveFilterCommandProperty, static (FilterBar c) => c.RemoveFilterCommand, static (c, v) => c.RemoveFilterCommand = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks removing a missing filter is refused with the argument name, whatever the bar holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveFilter_NullToken_Throws()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Word, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (word, hasState, hasCommand) = input;
            var command = hasCommand ? new RecordingCommand() : null;
            var bar = new FilterBar { SearchState = hasState ? new(word) : null, RemoveFilterCommand = command };
            try
            {
                _ = bar.RemoveFilter(null!);
                return false;
            }
            catch (ArgumentNullException error)
            {
                return error.ParamName == "token" && command?.Executed.Count is null or 0;
            }
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the chips, buttons and summary match the state whichever order they are set in.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SearchState_ShowsChipsAndRunsCommands()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool.Array[0, 4], Gen.Int[0, 3].Nullable(), Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (removable, count, allowed, stateFirst) = input;
            var clear = new RecordingCommand { Allowed = allowed };
            var remove = new RecordingCommand { Allowed = allowed };
            var tokens = new List<FilterToken>(removable.Length);
            for (var index = 0; index < removable.Length; index++)
            {
                tokens.Add(new($"k{index}", FilterOperator.Equals, index, $"token {index}", removable[index]));
            }

            var state = new SearchQueryState("q", resultCount: count, filters: tokens);
            var bar = new FilterBar();
            if (stateFirst)
            {
                bar.SearchState = state;
            }

            bar.ClearFiltersCommand = clear;
            bar.RemoveFilterCommand = remove;
            bar.SearchState = state;
            var buttons = Find<Button>(bar);
            var chipsEnabled = buttons.GetRange(0, buttons.Count - 1).ConvertAll(static button => button.IsEnabled);
            var clearButton = buttons[^1];
            var removed = tokens.ConvertAll(bar.RemoveFilter);
            var expected = Array.ConvertAll(removable, r => r && allowed);
            var cleared = bar.ClearFilters();
            return SameItems(chipsEnabled, expected)
                && SameItems(removed, expected)
                && cleared == allowed
                && clear.Executed.Count == (allowed ? 1 : 0)
                && clearButton.IsEnabled == (allowed && tokens.Count > 0)
                && ReferenceEquals(bar.ClearFiltersCommand, clear)
                && ReferenceEquals(bar.RemoveFilterCommand, remove)
                && SemanticProperties.GetDescription(bar) == FilterBar.GetSummaryText(tokens.Count, state.ResultSummary);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a bar that changes state shows what a new bar shows, and keeps its chips.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SearchState_Replaced_KeepsChipsAndMatchesANewBar()
    {
        var tokens = Gen.Select(Word, Gen.Bool, static (text, removable) => new FilterSpec(text, removable)).Array[0, 4];
        var checks = PropertyCheck.Holds(Gen.Select(tokens, tokens, Gen.Bool, Drawn.Of), static input =>
        {
            var (first, second, allowed) = input;
            var remove = new RecordingCommand { Allowed = allowed };
            var bar = new FilterBar { RemoveFilterCommand = remove, SearchState = Search(first) };
            var before = Find<HorizontalStackLayout>(bar);
            var state = Search(second);
            bar.SearchState = state;
            var after = Find<HorizontalStackLayout>(bar);
            var kept = after.GetRange(0, Math.Min(first.Length, second.Length));
            return SameItems(Describe(bar), Describe(new FilterBar { RemoveFilterCommand = remove, SearchState = state }))
                && after.Count == second.Length
                && SameItems(kept, before.GetRange(0, kept.Count));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the summary counts filters in good English and adds any result text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetSummaryText_CountsTheFilters()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 5], Text, Drawn.Of), static input =>
        {
            var (count, result) = input;
            var filters = count == 1 ? "1 active filter" : $"{count} active filters";
            var expected = string.IsNullOrEmpty(result) ? filters : $"{filters}, {result}";
            return FilterBar.GetSummaryText(count, result) == (count == 0 ? "No active filters" : expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a bar without commands does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Filters_WithoutCommands_DoNothing()
    {
        var bar = new FilterBar { SearchState = null };

        await Assert.That(bar.ClearFilters()).IsFalse();
        await Assert.That(bar.RemoveFilter(new("k", FilterOperator.Equals, 1, "k"))).IsFalse();
    }

    /// <summary>Makes a search state with one filter for each text.</summary>
    /// <param name="filters">The text of each filter and whether it can be removed.</param>
    /// <returns>The state.</returns>
    private static SearchQueryState Search(FilterSpec[] filters) => new(
        "q",
        filters: Array.ConvertAll(filters, static filter => new FilterToken(filter.Text, FilterOperator.Equals, 1, filter.Text, filter.Removable)));
}
