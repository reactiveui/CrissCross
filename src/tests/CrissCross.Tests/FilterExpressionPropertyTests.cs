// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks filter expressions.</summary>
public sealed class FilterExpressionPropertyTests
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

    /// <summary>Checks when an expression is active and which token it turns into.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Expression_BecomesATokenOrUsesItsDescriptor()
    {
        var inputs = Gen.Select(Generators.RequiredText, Operator, Value, Generators.OptionalText, Gen.Bool, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (field, applied, value, name, enabled) = input;
            var expression = new FilterExpression(field, applied, value, name, enabled);
            var key = string.Create(CultureInfo.InvariantCulture, $"{field}:{applied}:{value}");
            var shown = string.IsNullOrWhiteSpace(name) ? field : name;
            var token = expression.ToToken();
            var described = expression.ToToken(new("other", "Described", FilterEditorKind.Text));
            return expression.FieldKey == field
                && expression.Operator == applied
                && ReferenceEquals(expression.Value, value)
                && expression.DisplayName == name
                && expression.IsEnabled == enabled
                && expression.IsActive == (enabled && value is not null && !(value is string text && string.IsNullOrWhiteSpace(text)))
                && expression.Key == key
                && token.Key == key
                && token.DisplayText == string.Create(CultureInfo.InvariantCulture, $"{shown} {applied} {value}")
                && token.IsRemovable
                && described.Field == "other"
                && described.DisplayText == $"Described {Words(applied)} {Format(value)}"
                && new FilterExpression(field, applied, value) is { IsEnabled: true, DisplayName: null };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a missing field key is kept and left out of the expression's key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullFieldKey_IsKept()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Enum<FilterOperator>(), static applied =>
        {
            var expression = new FilterExpression(null!, applied, null);
            return expression is { FieldKey: null, IsActive: false } && expression.Key == $":{applied}:";
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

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
