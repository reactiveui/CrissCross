// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks filter descriptors and the tokens they create.</summary>
public sealed class FilterDescriptorPropertyTests
{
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

    /// <summary>The words that describe each operator, in the order of the enum values.</summary>
    private static readonly string[] OperatorWords =
    [
        "equals",
        "does not equal",
        "contains",
        "starts with",
        "ends with",
        "is greater than",
        "is greater than or equal to",
        "is less than",
        "is less than or equal to",
        "between",
    ];

    /// <summary>Operators, including one that has no words.</summary>
    private static readonly Gen<FilterOperator> Operator = Gen.Int[0, OperatorWords.Length].Select(static number => (FilterOperator)number);

    /// <summary>Checks a descriptor's operators, their defaults and the tokens it creates.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Descriptor_CreatesTokensWithItsOperators()
    {
        var operators = Gen.OneOf(Gen.Const((FilterOperator[]?)null), Operator.Array[0, 3].Select(static items => (FilterOperator[]?)items));
        var inputs = Gen.Select(Gen.Enum<FilterEditorKind>(), operators, Value, Operator.Nullable(), Operator, Gen.Bool, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (kind, supported, value, chosen, probe, flag) = input;
            object?[]? choices = flag ? [value] : null;
            var descriptor = new FilterDescriptor("key", "Name", kind, supported, choices, value, flag);
            var expected = supported is { Length: > 0 } ? supported : DefaultOperators(kind);
            var applied = chosen ?? expected[0];
            var text = $"Name {Words(applied)} {Format(value)}";
            var token = descriptor.CreateToken(value, chosen, flag);
            return descriptor.Key == "key"
                && descriptor.DisplayName == "Name"
                && descriptor.EditorKind == kind
                && descriptor.SupportedOperators.SequenceEqual(expected)
                && ReferenceEquals(descriptor.Choices, choices)
                && ReferenceEquals(descriptor.DefaultValue, value)
                && descriptor.IsRequired == flag
                && descriptor.HasChoices == flag
                && descriptor.DefaultOperator == expected[0]
                && descriptor.SupportsOperator(probe) == Array.IndexOf(expected, probe) >= 0
                && descriptor.CreateDisplayText(applied, value) == text
                && token.Field == "key"
                && token.Operator == applied
                && ReferenceEquals(token.Value, value)
                && token.DisplayText == text
                && token.IsRemovable == flag
                && descriptor.CreateToken(value, chosen).IsRemovable
                && descriptor.CreateToken(value).Operator == expected[0];
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the shorter descriptor constructors use the same defaults as the longest one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Descriptor_ShortConstructorsUseDefaults()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Enum<FilterEditorKind>(), Operator, Drawn.Of), static input =>
        {
            var (kind, single) = input;
            object?[] choices = ["choice"];
            FilterDescriptor[] made =
            [
                new("key", "Name", kind),
                new("key", "Name", kind, [single]),
                new("key", "Name", kind, [single], choices),
                new("key", "Name", kind, [single], choices, "default"),
            ];
            return made[0].SupportedOperators.SequenceEqual(DefaultOperators(kind))
                && made[1].DefaultOperator == single
                && made[1].Choices is null
                && ReferenceEquals(made[2].Choices, choices)
                && made[2].DefaultValue is null
                && made[3].DefaultValue is "default"
                && Array.TrueForAll(made, static descriptor => !descriptor.IsRequired);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks every constructor keeps a missing key and name, which show as empty text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullKeyAndName_AreKeptByEveryConstructor()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Enum<FilterEditorKind>(), static kind =>
        {
            FilterDescriptor[] descriptors =
            [
                new(null!, null!, kind),
                new(null!, null!, kind, null),
                new(null!, null!, kind, null, null),
                new(null!, null!, kind, null, null, null),
                new(null!, null!, kind, null, null, null, true),
            ];
            return Array.TrueForAll(
                descriptors,
                static descriptor => descriptor is { Key: null, DisplayName: null }
                    && descriptor.CreateDisplayText(FilterOperator.Equals, null) == " equals ");
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>States which operators each editor offers by default.</summary>
    /// <param name="kind">The editor kind.</param>
    /// <returns>The operators, preferred first.</returns>
    private static FilterOperator[] DefaultOperators(FilterEditorKind kind) => kind switch
    {
        FilterEditorKind.Text => [FilterOperator.Contains, FilterOperator.Equals, FilterOperator.StartsWith, FilterOperator.EndsWith],
        FilterEditorKind.Number => [FilterOperator.Equals, FilterOperator.GreaterThan, FilterOperator.GreaterThanOrEqual, FilterOperator.LessThan, FilterOperator.LessThanOrEqual],
        FilterEditorKind.Date or FilterEditorKind.DateTime => [FilterOperator.Equals, FilterOperator.GreaterThanOrEqual, FilterOperator.LessThanOrEqual],
        FilterEditorKind.DateRange => [FilterOperator.Between],
        _ => [FilterOperator.Equals],
    };

    /// <summary>Gets the words for an operator.</summary>
    /// <param name="applied">The operator.</param>
    /// <returns>The words, or the value itself for an unnamed operator.</returns>
    private static string Words(FilterOperator applied) =>
        (int)applied < OperatorWords.Length ? OperatorWords[(int)applied] : applied.ToString();

    /// <summary>Formats a value as filter text shows it.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Dates to the minute, anything else in the invariant culture.</returns>
    private static string? Format(object? value) => value switch
    {
        DateTime date => date.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
        DateTimeOffset date => date.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
        _ => Convert.ToString(value, CultureInfo.InvariantCulture),
    };
}
