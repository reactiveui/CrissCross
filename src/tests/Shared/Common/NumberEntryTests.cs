// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="NumberEntry"/>.</summary>
public sealed class NumberEntryTests
{
    /// <summary>A typed digit joins the number, taking the place of a lone zero.</summary>
    /// <param name="text">The number so far.</param>
    /// <param name="digit">The digit.</param>
    /// <param name="expected">The number afterwards.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("", "7", "7")]
    [Arguments("0", "7", "7")]
    [Arguments("-0", "7", "-7")]
    [Arguments("10", "7", "107")]
    [Arguments("0.", "0", "0.0")]
    public async Task AppendDigit_ReplacesALoneZero(string text, string digit, string expected) =>
        await Assert.That(NumberEntry.AppendDigit(text, digit)).IsEqualTo(expected);

    /// <summary>A key in either run of digit keys gives its digit, and any other key gives nothing.</summary>
    /// <param name="fromTopRowZero">The distance of the key from the zero of the top row.</param>
    /// <param name="fromKeypadZero">The distance of the key from the zero of the keypad.</param>
    /// <param name="expected">The digit.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0, -40, "0")]
    [Arguments(9, -31, "9")]
    [Arguments(40, 0, "0")]
    [Arguments(49, 9, "9")]
    [Arguments(-1, -41, null)]
    [Arguments(10, -30, null)]
    [Arguments(50, 10, null)]
    public async Task DigitFor_ReadsBothRunsOfDigitKeys(int fromTopRowZero, int fromKeypadZero, string? expected) =>
        await Assert.That(NumberEntry.DigitFor(fromTopRowZero, fromKeypadZero)).IsEqualTo(expected);

    /// <summary>A separator is added once, with a zero in front when nothing was typed.</summary>
    /// <param name="text">The number so far.</param>
    /// <param name="expected">The number afterwards.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("", "0.")]
    [Arguments("-", "-0.")]
    [Arguments("12", "12.")]
    [Arguments("1.2", "1.2")]
    public async Task AppendSeparator_AddsOneSeparator(string text, string expected) =>
        await Assert.That(NumberEntry.AppendSeparator(text, ".")).IsEqualTo(expected);
}
