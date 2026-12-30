// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="TextBoxRules"/>.</summary>
public sealed class TextBoxRulesTests
{
    /// <summary>The placeholder shows only when it is allowed and there is no text.</summary>
    /// <param name="isEnabled">Whether the placeholder is allowed.</param>
    /// <param name="length">The length of the text.</param>
    /// <param name="expected">Whether it shows.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, 0, true)]
    [Arguments(true, 1, false)]
    [Arguments(false, 0, false)]
    public async Task ShowsPlaceholder_NeedsAnEmptyBox(bool isEnabled, int length, bool expected) =>
        await Assert.That(TextBoxRules.ShowsPlaceholder(isEnabled, length)).IsEqualTo(expected);

    /// <summary>The clear button follows the text only while the box has focus.</summary>
    /// <param name="isEnabled">Whether the button is allowed.</param>
    /// <param name="hasFocus">Whether the box has focus.</param>
    /// <param name="length">The length of the text.</param>
    /// <param name="expected">The new visibility, or null to leave it.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, true, 1, true)]
    [Arguments(true, true, 0, false)]
    [Arguments(true, false, 1, null)]
    [Arguments(false, true, 1, null)]
    public async Task RevealClearButton_FollowsTheText(bool isEnabled, bool hasFocus, int length, bool? expected) =>
        await Assert.That(TextBoxRules.RevealClearButton(isEnabled, hasFocus, length)).IsEqualTo(expected);

    /// <summary>A shown button is hidden when the box loses focus.</summary>
    /// <param name="isEnabled">Whether the button is allowed.</param>
    /// <param name="hasFocus">Whether the box has focus.</param>
    /// <param name="isShown">Whether the button is shown.</param>
    /// <param name="expected">Whether to hide it.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, false, true, true)]
    [Arguments(true, true, true, false)]
    [Arguments(true, false, false, false)]
    [Arguments(false, false, true, false)]
    public async Task HidesClearButton_OnlyWithoutFocus(bool isEnabled, bool hasFocus, bool isShown, bool expected) =>
        await Assert.That(TextBoxRules.HidesClearButton(isEnabled, hasFocus, isShown)).IsEqualTo(expected);

    /// <summary>Checks the mask has one asterisk for each character.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task Mask_HidesEachCharacter()
    {
        await Assert.That(TextBoxRules.Mask("abc")).IsEqualTo("***");
        await Assert.That(TextBoxRules.Mask(null)).IsEqualTo(string.Empty);
    }
}
