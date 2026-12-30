// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the conversions between descriptor values and editors.</summary>
public sealed class EditorValuesPropertyTests
{
    /// <summary>Checks a selected position and the position of a value agree with a plain list.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IndexOfAndTryGetSelected_AgreeWithAList()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 4].List[0, 5], Gen.Int[0, 4], Gen.Int[-2, 7], Drawn.Of), static input =>
        {
            var (items, value, index) = input;
            var found = EditorValues.TryGetSelected(items, index, out var selected);
            return EditorValues.IndexOf(items, value) == items.IndexOf(value)
                && found == (index >= 0 && index < items.Count)
                && selected == (found ? items[index] : 0)
                && EditorValues.IndexOf(null, value) == -1
                && !EditorValues.TryGetSelected<int>(null, index, out _);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks choices are written with the invariant culture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChoiceText_IsInvariant()
    {
        var checks = PropertyCheck.Holds(Gen.Double, static number =>
            EditorValues.ChoiceText(number) == number.ToString(CultureInfo.InvariantCulture)
            && EditorValues.ChoiceText(null).Length == 0);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a choice without text shows as empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChoiceText_WithoutText_IsEmpty() => await Assert.That(EditorValues.ChoiceText(new NullText())).IsEmpty();

    /// <summary>Checks every date type shows its own date and anything else shows today.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PickerDate_ReadsEveryDateType()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.DateTime, Gen.DateTime, Drawn.Of), static input =>
        {
            var (date, today) = input;
            var offset = new DateTimeOffset(DateTime.SpecifyKind(date, DateTimeKind.Utc));
            return EditorValues.PickerDate(date, today) == date
                && EditorValues.PickerDate(offset, today) == offset.DateTime
                && EditorValues.PickerDate(DateOnly.FromDateTime(date), today) == DateOnly.FromDateTime(date).ToDateTime(TimeOnly.MinValue)
                && EditorValues.PickerDate("x", today) == today
                && EditorValues.PickerDate(null, today) == today;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>An object without text.</summary>
    private sealed class NullText
    {
        /// <summary>Gets the missing text.</summary>
        private static string? Missing => null;

        /// <inheritdoc />
        public override string ToString() => Missing!;
    }
}
