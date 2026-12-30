// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="TextBoxRules"/>.</summary>
public sealed class TextBoxRulesPropertyTests
{
    /// <summary>The longest text drawn.</summary>
    private const int Longest = 5;

    /// <summary>A disabled placeholder or button never changes, and the two button rules never both act.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowsPlaceholder_RevealClearButton_AndHidesClearButton_Agree() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Int[0, Longest], Drawn.Of)
            .Sample(static (isEnabled, hasFocus, isShown, length) =>
            {
                var placeholder = TextBoxRules.ShowsPlaceholder(isEnabled, length);
                var reveal = TextBoxRules.RevealClearButton(isEnabled, hasFocus, length);
                var hides = TextBoxRules.HidesClearButton(isEnabled, hasFocus, isShown);
                var expectedReveal = isEnabled && hasFocus ? length > 0 : (bool?)null;
                return placeholder == (isEnabled && length == 0)
                    && reveal == expectedReveal
                    && hides == (isEnabled && !hasFocus && isShown)
                    && !(reveal is not null && hides);
            })).ThrowsNothing();

    /// <summary>The mask is as long as the text and holds nothing else.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task MaskIsAsLongAsTheText() =>
        await Assert.That(static () => Gen.String.Sample(static text =>
            TextBoxRules.Mask(text) is var mask && mask.Length == text.Length && !mask.AsSpan().ContainsAnyExcept('*'))).ThrowsNothing();
}
