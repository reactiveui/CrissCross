// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks filter tokens.</summary>
public sealed class FilterTokenPropertyTests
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

    /// <summary>Checks a token keeps its values and builds its key from field, operator and value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Token_KeyNamesFieldOperatorAndValue()
    {
        var inputs = Gen.Select(Generators.RequiredText, Operator, Value, Generators.RequiredText, Gen.Bool, Gen.OneOf<object?>(null, "icon"), Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (field, applied, value, text, removable, icon) = input;
            var token = new FilterToken(field, applied, value, text, removable, icon);
            return token.Field == field
                && token.Operator == applied
                && ReferenceEquals(token.Value, value)
                && token.DisplayText == text
                && token.IsRemovable == removable
                && ReferenceEquals(token.Icon, icon)
                && token.Key == string.Create(CultureInfo.InvariantCulture, $"{field}:{applied}:{value}")
                && new FilterToken(field, applied, value, text) is { IsRemovable: true, Icon: null };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a missing field and text are kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullFieldAndText_AreKept()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Enum<FilterOperator>(), static applied =>
        {
            var token = new FilterToken(null!, applied, null, null!);
            return token is { Field: null, DisplayText: null } && token.Key == $":{applied}:";
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
