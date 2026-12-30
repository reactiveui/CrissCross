// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>FilterDescriptor</c>.</summary>
public sealed partial class FilterDescriptorTests
{
    /// <summary>Provides the created-date field key used by filter scenarios.</summary>
    private const string CreatedKey = "created";

    /// <summary>Provides the display name used by created-date filter scenarios.</summary>
    private const string CreatedDisplayName = "Created";

    /// <summary>Provides the status field key.</summary>
    private const string StatusKey = "status";

    /// <summary>Provides an undefined enum value used by fallback formatting tests.</summary>
    private const int UndefinedEnumValue = 999;

    /// <summary>Provides the shared status filter key.</summary>
    private const string StatusFilterKey = "status";

    /// <summary>Provides the shared closed-state value.</summary>
    private const string ClosedState = "Closed";

    /// <summary>Provides an undefined preset for fallback-label behavior.</summary>
    private const int UndefinedPresetValue = 999;

    /// <summary>Checks the default operator and display text of explicit and fallback descriptors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExplicitAndFallbackDescriptors_ChooseOperatorsAndText()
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
        var fallbackDescriptor = new FilterDescriptor(StatusKey, "Status", (FilterEditorKind)UndefinedEnumValue);

        await Assert.That(explicitDescriptor.DefaultOperator).IsEqualTo(FilterOperator.NotEquals);
        await Assert.That(explicitDescriptor.HasChoices).IsFalse();
        await Assert.That(explicitDescriptor.SupportsOperator(FilterOperator.Contains)).IsFalse();
        await Assert.That(explicitDescriptor.CreateDisplayText(FilterOperator.Equals, when)).IsEqualTo("Created equals 2026-09-06 08:00");
        await Assert.That(explicitDescriptor.CreateDisplayText((FilterOperator)UndefinedEnumValue, null)).IsEqualTo("Created 999 ");
        await Assert.That(fallbackDescriptor.DefaultOperator).IsEqualTo(FilterOperator.Equals);
    }

    /// <summary>Exercises descriptor overloads, operator labels and value formatting.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task FilterDescriptor_OverloadsAndFormatting_CoverEveryOperatorLabel()
    {
        var explicitOperators = new[] { FilterOperator.NotEquals, };
        var explicitChoices = new object?[] { "Open", };
        var descriptor = new FilterDescriptor(
            StatusFilterKey,
            "Status",
            FilterEditorKind.Enum,
            explicitOperators,
            explicitChoices,
            "Open");
        var required = new FilterDescriptor(
            "created",
            "Created",
            FilterEditorKind.DateTime,
            null,
            null,
            null,
            true);
        var operators = Enum.GetValues<FilterOperator>();
        var displayTexts = new List<string>(operators.Length);

        foreach (var @operator in operators)
        {
            displayTexts.Add(descriptor.CreateDisplayText(@operator, "value"));
        }

        var dateText = required.CreateDisplayText(
            FilterOperator.Equals,
            new DateTime(2026, 7, 26, 12, 30, 0, DateTimeKind.Utc));
        var offsetText = required.CreateDisplayText(
            FilterOperator.Equals,
            new DateTimeOffset(2026, 7, 26, 12, 30, 0, TimeSpan.Zero));
        var nullText = required.CreateDisplayText(FilterOperator.Equals, null);
        var unknownText = descriptor.CreateDisplayText((FilterOperator)int.MaxValue, "value");

        await Assert.That(descriptor.HasChoices).IsTrue();
        await Assert.That(descriptor.DefaultValue).IsEqualTo("Open");
        await Assert.That(descriptor.SupportsOperator(FilterOperator.NotEquals)).IsTrue();
        await Assert.That(descriptor.SupportsOperator(FilterOperator.Equals)).IsFalse();
        await Assert.That(descriptor.CreateToken(ClosedState).IsRemovable).IsTrue();
        await Assert.That(descriptor.CreateToken(ClosedState, FilterOperator.NotEquals).Operator)
            .IsEqualTo(FilterOperator.NotEquals);
        await Assert.That(displayTexts.Count).IsEqualTo(operators.Length);
        await Assert.That(dateText).Contains("2026-07-26 12:30");
        await Assert.That(offsetText).Contains("2026-07-26 12:30");
        await Assert.That(nullText).EndsWith("equals ");
        await Assert.That(unknownText).Contains(int.MaxValue.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    /// <summary>Checks an undefined editor kind defaults to equality.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UndefinedEditor_DefaultsToEquals()
    {
        var unknownDescriptor = new FilterDescriptor("unknown", "Unknown", (FilterEditorKind)UndefinedPresetValue);
        await Assert.That(unknownDescriptor.DefaultOperator).IsEqualTo(FilterOperator.Equals);
    }

    /// <summary>Checks empty choices and date formatting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmptyChoicesAndDates_AreProjected()
    {
        var start = new DateTimeOffset(2026, 7, 26, 8, 0, 0, TimeSpan.Zero);
        var descriptor = new FilterDescriptor("date", "Date", FilterEditorKind.Date, null, [], null, false);
        await Assert.That(descriptor.HasChoices).IsFalse();
        await Assert.That(descriptor.CreateDisplayText(FilterOperator.Equals, start)).Contains("2026-07-26 08:00");
    }

    /// <summary>Checks choices and the text for a null value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChoicesAndNullValue_AreProjected()
    {
        var descriptor = new FilterDescriptor("choice", "Choice", FilterEditorKind.Text, null, ["one"], null, false);

        await Assert.That(descriptor.HasChoices).IsTrue();
        await Assert.That(descriptor.CreateDisplayText(FilterOperator.Equals, null)).EndsWith(" ");
    }
}
