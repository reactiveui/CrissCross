// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>FilterExpression</c>.</summary>
public sealed class FilterExpressionTests
{
    /// <summary>Provides the created-date field key used by filter scenarios.</summary>
    private const string CreatedKey = "created";

    /// <summary>Provides the display name used by created-date filter scenarios.</summary>
    private const string CreatedDisplayName = "Created";

    /// <summary>Provides the name field key used by filter scenarios.</summary>
    private const string NameKey = "name";

    /// <summary>Provides the status field key.</summary>
    private const string StatusKey = "status";

    /// <summary>Provides a common object value for token scenarios.</summary>
    private const string ValueText = "value";

    /// <summary>Provides an undefined enum value used by fallback formatting tests.</summary>
    private const int UndefinedEnumValue = 999;

    /// <summary>Provides the field key used by expression scenarios.</summary>
    private const string ExpressionFieldKey = "field";

    /// <summary>Checks which expressions are active and the tokens they make.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisabledBlankAndObjectValues_DecideActivityAndTokens()
    {
        var when = new DateTimeOffset(2026, 9, 6, 8, 0, 0, TimeSpan.Zero);
        var explicitDescriptor = new FilterDescriptor(
            CreatedKey,
            CreatedDisplayName,
            FilterEditorKind.DateTime,
            [FilterOperator.NotEquals],
            [],
            null,
            false);
        var disabledExpression = new FilterExpression(NameKey, FilterOperator.Contains, ValueText, NameKey, false);
        var whitespaceExpression = new FilterExpression(NameKey, FilterOperator.Contains, "   ");
        var objectExpression = new FilterExpression(CreatedKey, FilterOperator.Equals, when);
        var fallbackToken = new FilterExpression(StatusKey, (FilterOperator)UndefinedEnumValue, ValueText).ToToken();
        var describedToken = objectExpression.ToToken(explicitDescriptor);
        await Assert.That(disabledExpression.IsActive).IsFalse();
        await Assert.That(whitespaceExpression.IsActive).IsFalse();
        await Assert.That(objectExpression.IsActive).IsTrue();
        await Assert.That(fallbackToken.DisplayText).IsEqualTo("status 999 value");
        await Assert.That(describedToken.Operator).IsEqualTo(FilterOperator.Equals);
        await Assert.That(describedToken.DisplayText).IsEqualTo("Created equals 2026-09-06 08:00");
    }

    /// <summary>Checks expressions without a value are inactive.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullAndBlankValues_AreInactive()
    {
        var nullExpression = new FilterExpression(ExpressionFieldKey, FilterOperator.Equals, null);
        var blankExpression = new FilterExpression(ExpressionFieldKey, FilterOperator.Equals, " ");
        await Assert.That(nullExpression.IsActive).IsFalse();
        await Assert.That(blankExpression.IsActive).IsFalse();
    }

    /// <summary>Checks the key of an expression.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Key_NamesFieldOperatorAndValue()
    {
        var expression = new FilterExpression(ExpressionFieldKey, FilterOperator.Contains, "value");

        await Assert.That(expression.Key).Contains($"{ExpressionFieldKey}:Contains:value");
    }

    /// <summary>Checks the display text of an expression's token.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Token_ShowsFieldAndOperator()
    {
        var start = new DateTimeOffset(2026, 7, 26, 8, 0, 0, TimeSpan.Zero);
        var activeExpression = new FilterExpression("date", FilterOperator.Equals, start);
        await Assert.That(activeExpression.ToToken().DisplayText).Contains("date Equals");
    }
}
