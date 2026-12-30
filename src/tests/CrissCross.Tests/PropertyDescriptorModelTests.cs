// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>PropertyDescriptorModel</c>.</summary>
public sealed partial class PropertyDescriptorModelTests
{
    /// <summary>Provides the review category and step key.</summary>
    private const string ReviewKey = "review";

    /// <summary>Provides the status field key.</summary>
    private const string StatusKey = "status";

    /// <summary>Provides the summary field and step key.</summary>
    private const string SummaryKey = "summary";

    /// <summary>Provides the summary display name used by descriptor scenarios.</summary>
    private const string SummaryDisplayName = "Summary";

    /// <summary>Provides the trimmed title key expected from descriptor construction.</summary>
    private const string TitleKey = "title";

    /// <summary>Provides a non-integral numeric value used by value-format scenarios.</summary>
    private const double NumericValue = 12.5D;

    /// <summary>Provides the display name used by Boolean value scenarios.</summary>
    private const string BooleanDisplayName = "Boolean";

    /// <summary>Checks blank and missing parts of a descriptor fall back and values are formatted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BlankAndMissingParts_UseFallbacks()
    {
        var resetCommand = new DelegateCommand();
        var general = new PropertyDescriptorModel(
            " title ",
            " Title ",
            new PropertyDescriptorOptions { Value = string.Empty, OriginalValue = string.Empty, TemplateKey = "   ", Choices = null, ValidationMessages = null });
        var modified = new PropertyDescriptorModel(
            StatusKey,
            "Status",
            new PropertyDescriptorOptions { Category = ReviewKey, Value = true, OriginalValue = false, ResetCommand = resetCommand });
        var invalid = new PropertyDescriptorModel(
            SummaryKey,
            SummaryDisplayName,
            new PropertyDescriptorOptions { Value = new DateTimeOffset(2026, 9, 6, 8, 0, 0, TimeSpan.Zero), ValidationMessages = [new ValidationMessage(SummaryKey, SummaryDisplayName, "Required")] });

        await Assert.That(general.Key).IsEqualTo(TitleKey);
        await Assert.That(general.Category).IsEqualTo("General");
        await Assert.That(general.TemplateKey).IsNull();
        await Assert.That(general.HasValue).IsFalse();
        await Assert.That(general.HasChoices).IsFalse();
        await Assert.That(general.IsModified).IsFalse();
        await Assert.That(general.ValueDisplayText).IsEmpty();
        await Assert.That(modified.ValueDisplayText).IsEqualTo("True");
        await Assert.That(invalid.ValueDisplayText).IsEqualTo("2026-09-06 08:00");
    }

    /// <summary>Checks a descriptor without options has no messages.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NoOptions_HasNoValidationMessages()
    {
        var descriptor = new PropertyDescriptorModel("key", "Key");
        await Assert.That(descriptor.HasValidationMessages).IsFalse();
    }

    /// <summary>Checks value text for each kind of value, and reset availability.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValuesOfEachKind_AreFormatted()
    {
        var command = new DelegateCommand();
        var nullValue = new PropertyDescriptorModel("null", "Null", new PropertyDescriptorOptions { Value = null, OriginalValue = null, });
        var dateValue = new PropertyDescriptorModel("date", "Date", new PropertyDescriptorOptions { Value = new DateTime(2026, 7, 26, 8, 0, 0, DateTimeKind.Utc), });
        var booleanValue = new PropertyDescriptorModel("boolean", BooleanDisplayName, new PropertyDescriptorOptions { Value = true, OriginalValue = false, ResetCommand = command, });
        var numericValue = new PropertyDescriptorModel("number", "Number", new PropertyDescriptorOptions { Value = NumericValue, });

        await Assert.That(nullValue.ValueDisplayText).IsEmpty();
        await Assert.That(dateValue.ValueDisplayText).IsEqualTo("2026-07-26 08:00");
        await Assert.That(booleanValue.ValueDisplayText).IsEqualTo("True");
        await Assert.That(numericValue.ValueDisplayText).IsEqualTo("12.5");
        await Assert.That(booleanValue.CanReset).IsTrue();
    }

    /// <summary>Checks blank, false and changed values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BlankFalseAndChangedValues_AreProjected()
    {
        var command = new DelegateCommand();
        var emptyText = new PropertyDescriptorModel("empty", "Empty", new PropertyDescriptorOptions { Value = " ", });
        var falseValue = new PropertyDescriptorModel("false", "False", new PropertyDescriptorOptions { Value = false, });
        var modified = new PropertyDescriptorModel("modified", "Modified", new PropertyDescriptorOptions { Value = "new", OriginalValue = "old", ResetCommand = command, });
        await Assert.That(emptyText.HasValue).IsFalse();
        await Assert.That(falseValue.ValueDisplayText).IsEqualTo("False");
        await Assert.That(modified.IsModified).IsTrue();
    }
}
