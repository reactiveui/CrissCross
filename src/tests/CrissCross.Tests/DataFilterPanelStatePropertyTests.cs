// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks which filters are active and what they are called.</summary>
public sealed class DataFilterPanelStatePropertyTests
{
    /// <summary>The most filters.</summary>
    private const int MaximumFilters = 5;

    /// <summary>Generates filters whose values may be missing or blank.</summary>
    private static readonly Gen<FilterExpression> Expression = Gen.Select(
        Gen.OneOf("name", "age"),
        Gen.Enum<FilterOperator>(),
        Gen.OneOf<object?>(null, string.Empty, "  ", "x", 0, false),
        Gen.OneOf(null, " ", "Shown"),
        Gen.Bool,
        static (key, @operator, value, name, enabled) => new FilterExpression(key, @operator, value, name, enabled));

    /// <summary>Filter values of the kinds that are formatted differently.</summary>
    private static readonly Gen<object?> Value = Gen.OneOf(
        (object?)null,
        string.Empty,
        "  ",
        "x",
        0,
        1.5,
        false,
        new DateTime(2026, 3, 4, 5, 6, 7, DateTimeKind.Utc),
        new DateTimeOffset(2026, 3, 4, 5, 6, 7, TimeSpan.FromHours(10)));

    /// <summary>Checks only enabled filters with a value are active, in order, and that the search query holds the same ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_KeepsFiltersWithValues()
    {
        var inputs = Gen.Select(Expression.Array[0, MaximumFilters], Gen.Bool, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (expressions, described) = input;
            var descriptor = new FilterDescriptor("name", "Full name", FilterEditorKind.Text);
            var state = new DataFilterPanelState(described ? [descriptor] : null, expressions);
            var active = Array.FindAll(expressions, static candidate => candidate.IsEnabled && !string.IsNullOrWhiteSpace(candidate.Value?.ToString()));
            var query = state.ToSearchQueryState("text");
            return state.ActiveExpressions.SequenceEqual(active)
                && Array.ConvertAll([.. state.ActiveTokens], static token => token.Key).SequenceEqual(Array.ConvertAll(active, static candidate => candidate.Key))
                && Array.TrueForAll([.. state.ActiveTokens], token => IsNamed(token, active, described))
                && query.ActiveFilterCount == active.Length
                && query.IsFiltered == active.Length > 0;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the filter panel's counts, commands, summary, lookup and search state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Panel_SummarizesItsActiveFilters()
    {
        var expression = Gen.Select(Gen.OneOf("name", "age"), Value, Gen.Bool, static (field, value, enabled) => new FilterExpression(field, FilterOperator.Equals, value, null, enabled));
        var inputs = Gen.Select(expression.Array[0, 4], Gen.Bool, Gen.Bool, Gen.OneOf("name", "Name", "missing"), Generators.OptionalText, Gen.Int[0, 3].Nullable(), Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (expressions, dirty, applying, key, text, results) = input;
            FilterDescriptor[] descriptors = [new("name", "First", FilterEditorKind.Text), new("name", "Second", FilterEditorKind.Text)];
            var state = new DataFilterPanelState(descriptors, expressions, dirty, applying);
            var active = Array.FindAll(expressions, static candidate => candidate.IsActive).Length;
            var summary = active switch
            {
                0 => "No filters",
                1 => "1 active filter",
                _ => string.Create(CultureInfo.InvariantCulture, $"{active} active filters"),
            };
            var query = state.ToSearchQueryState(text, results);
            var textOnly = state.ToSearchQueryState(text);
            var bare = state.ToSearchQueryState();
            return state.Descriptors.SequenceEqual(descriptors)
                && state.Expressions.SequenceEqual(expressions)
                && state.IsDirty == dirty
                && state.IsApplying == applying
                && state.DescriptorCount == descriptors.Length
                && state.ActiveFilterCount == active
                && state.CanApply == (dirty && !applying)
                && state.CanClear == (active > 0 && !applying)
                && state.SummaryText == summary
                && ReferenceEquals(state.GetDescriptor(key), key == "name" ? descriptors[0] : null)
                && query.Text == text
                && query.SubmittedText == text
                && query.ResultCount == results
                && ReferenceEquals(query.Filters, state.ActiveTokens)
                && textOnly.Text == text
                && textOnly.ResultCount is null
                && bare.Text is null
                && bare.ActiveFilterCount == active;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the shorter filter panel constructors start clean and empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Panel_ShortConstructorsStartCleanAndEmpty()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Bool, static dirty =>
        {
            FilterDescriptor[] descriptors = [new("name", "Name", FilterEditorKind.Text)];
            FilterExpression[] expressions = [new("name", FilterOperator.Equals, "x")];
            var empty = new DataFilterPanelState();
            var described = new DataFilterPanelState(descriptors);
            var filtered = new DataFilterPanelState(descriptors, expressions);
            var changed = new DataFilterPanelState(descriptors, expressions, dirty);
            return empty is { DescriptorCount: 0, ActiveFilterCount: 0, IsDirty: false, IsApplying: false }
                && described is { DescriptorCount: 1, ActiveFilterCount: 0 }
                && filtered is { ActiveFilterCount: 1, IsDirty: false }
                && changed.IsDirty == dirty
                && !changed.IsApplying;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a missing key finds no descriptor.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullKey_FindsNoDescriptor()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.RequiredText, static key =>
            new DataFilterPanelState([new(key, key, FilterEditorKind.Text)]).GetDescriptor(null!) is null);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks that a token starts with the name of a filter that has its key.</summary>
    /// <param name="token">The token.</param>
    /// <param name="active">The active filters.</param>
    /// <param name="described">Whether the name field has a descriptor.</param>
    /// <returns>Whether such a filter exists.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsNamed(FilterToken token, FilterExpression[] active, bool described) =>
        Array.Exists(active, candidate => candidate.Key == token.Key && token.DisplayText.StartsWith(ExpectedName(candidate, described), StringComparison.Ordinal));

    /// <summary>Gets the name a filter should show.</summary>
    /// <param name="expression">The filter.</param>
    /// <param name="described">Whether the name field has a descriptor.</param>
    /// <returns>The name.</returns>
    private static string ExpectedName(FilterExpression expression, bool described)
    {
        if (described && expression.FieldKey == "name")
        {
            return "Full name";
        }

        return string.IsNullOrWhiteSpace(expression.DisplayName) ? expression.FieldKey : expression.DisplayName;
    }
}
