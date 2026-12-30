// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="PersonText"/>.</summary>
public sealed class PersonTextTests
{
    /// <summary>Checks which initials are shown.</summary>
    /// <param name="initials">The initials given.</param>
    /// <param name="fromName">The initials from the name.</param>
    /// <param name="expected">The initials shown.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("XY", "AB", "XY")]
    [Arguments("", "AB", "AB")]
    [Arguments("  ", "AB", "AB")]
    [Arguments(null, null, "")]
    public async Task Initials_PrefersTheOnesGiven(string? initials, string? fromName, string expected) =>
        await Assert.That(PersonText.Initials(initials, fromName)).IsEqualTo(expected);

    /// <summary>Checks what the badge says.</summary>
    /// <param name="number">The badge number.</param>
    /// <param name="glyph">The badge glyph.</param>
    /// <param name="expected">The badge text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [Arguments(0, null, "")]
    [Arguments(0, "!", "!")]
    [Arguments(-1, "!", "")]
    [Arguments(7, "!", "7")]
    [Arguments(99, null, "99")]
    [Arguments(100, null, "99+")]
    public async Task Badge_FollowsTheNumberThenTheGlyph(int number, string? glyph, string expected) =>
        await Assert.That(PersonText.Badge(number, glyph)).IsEqualTo(expected);
}
