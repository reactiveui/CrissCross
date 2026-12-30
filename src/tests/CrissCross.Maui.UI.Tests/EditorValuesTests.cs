// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.Maui.UI.Controls;
#else
using CrissCross.Maui.UI.Controls;
#endif

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <see cref="EditorValues"/>.</summary>
public sealed class EditorValuesTests
{
    /// <summary>A number offered as a choice.</summary>
    private const double Half = 0.5D;

    /// <summary>Checks a choice is found, and only an index inside the list selects one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Choices_AreFoundAndSelected()
    {
        string[] items = ["a", "b"];

        await Assert.That(EditorValues.IndexOf(items, "b")).IsEqualTo(1);
        await Assert.That(EditorValues.IndexOf(items, "c")).IsEqualTo(-1);
        await Assert.That(EditorValues.IndexOf(null, "a")).IsEqualTo(-1);
        await Assert.That(EditorValues.TryGetSelected(items, 1, out var selected)).IsTrue();
        await Assert.That(selected).IsEqualTo("b");
        await Assert.That(EditorValues.TryGetSelected(items, items.Length, out _)).IsFalse();
        await Assert.That(EditorValues.TryGetSelected<string>(null, 0, out _)).IsFalse();
    }

    /// <summary>Checks the text of a choice does not follow the culture, and a date picker falls back to today.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Values_AreShownAndPicked()
    {
        var day = new DateTime(2020, 1, 2, 0, 0, 0, DateTimeKind.Unspecified);
        var today = day.AddDays(1);

        await Assert.That(EditorValues.ChoiceText(Half)).IsEqualTo("0.5");
        await Assert.That(EditorValues.ChoiceText(null)).IsEqualTo(string.Empty);
        await Assert.That(EditorValues.PickerDate(day, today)).IsEqualTo(day);
        await Assert.That(EditorValues.PickerDate(new DateTimeOffset(day, TimeSpan.Zero), today)).IsEqualTo(day);
        await Assert.That(EditorValues.PickerDate(DateOnly.FromDateTime(day), today)).IsEqualTo(day);
        await Assert.That(EditorValues.PickerDate("text", today)).IsEqualTo(today);
    }
}
