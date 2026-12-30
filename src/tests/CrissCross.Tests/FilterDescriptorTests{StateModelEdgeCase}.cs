// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="FilterDescriptor"/>.</summary>
public sealed partial class FilterDescriptorTests
{
    /// <summary>Verifies filter descriptors choose every default operator family and format values predictably.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task FilterDescriptors_ProjectDefaultsChoicesAndAllValueFormats()
    {
        var text = new FilterDescriptor("text", "Text", FilterEditorKind.Text);
        var number = new FilterDescriptor("number", "Number", FilterEditorKind.Number);
        var date = new FilterDescriptor("date", "Date", FilterEditorKind.Date);
        var dateTime = new FilterDescriptor("dateTime", "Date time", FilterEditorKind.DateTime);
        var dateRange = new FilterDescriptor(nameof(Range).ToLowerInvariant(), nameof(Range), FilterEditorKind.DateRange);
        var choice = new FilterDescriptor("choice", "Choice", FilterEditorKind.Enum, [FilterOperator.NotEquals], ["A", "B"], "A", true);

        await Assert.That(text.SupportedOperators).IsEquivalentTo([FilterOperator.Contains, FilterOperator.Equals, FilterOperator.StartsWith, FilterOperator.EndsWith]);
        await Assert.That(number.SupportedOperators).IsEquivalentTo(
            [FilterOperator.Equals, FilterOperator.GreaterThan, FilterOperator.GreaterThanOrEqual,
                FilterOperator.LessThan, FilterOperator.LessThanOrEqual]);
        await Assert.That(date.SupportedOperators).IsEquivalentTo([FilterOperator.Equals, FilterOperator.GreaterThanOrEqual, FilterOperator.LessThanOrEqual]);
        await Assert.That(dateTime.DefaultOperator).IsEqualTo(FilterOperator.Equals);
        await Assert.That(dateRange.DefaultOperator).IsEqualTo(FilterOperator.Between);
        await Assert.That(choice.HasChoices).IsTrue();
        await Assert.That(choice.IsRequired).IsTrue();
        await Assert.That(choice.SupportsOperator(FilterOperator.NotEquals)).IsTrue();
        await Assert.That(choice.SupportsOperator(FilterOperator.Equals)).IsFalse();
        await Assert.That(text.CreateToken("needle").DisplayText).IsEqualTo("Text contains needle");
        await Assert.That(choice.CreateToken(null, FilterOperator.NotEquals, false).DisplayText).IsEqualTo("Choice does not equal ");
        var localDateTime = new DateTime(2026, 7, 26, 14, 30, 0, DateTimeKind.Utc);
        var offsetDateTime = new DateTimeOffset(2026, 7, 26, 14, 30, 0, TimeSpan.Zero);
        await Assert.That(date.CreateToken(localDateTime, FilterOperator.LessThan).DisplayText)
            .IsEqualTo("Date is less than 2026-07-26 14:30");
        await Assert.That(dateTime.CreateToken(offsetDateTime, FilterOperator.GreaterThan).DisplayText)
            .IsEqualTo("Date time is greater than 2026-07-26 14:30");
    }
}
