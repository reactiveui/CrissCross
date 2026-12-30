// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlEntities"/>.</summary>
public sealed class HtmlEntitiesTests
{
    /// <summary>Checks names are found with the characters they stand for.</summary>
    /// <param name="name">The name.</param>
    /// <param name="expected">The text, or nothing.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("amp;", "&")]
    [Arguments("amp", "&")]
    [Arguments("AElig", "\u00C6")]
    [Arguments("zwnj;", "\u200C")]
    [Arguments("acE;", "\u223E\u0333")]
    [Arguments("Afr;", "\U0001D504")]
    [Arguments("CounterClockwiseContourIntegral;", "\u2233")]
    [Arguments("apos", null)]
    [Arguments("", null)]
    [Arguments("\u00E9;", null)]
    [Arguments("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa;", null)]
    public async Task GetString_GivesTheCharacters(string name, string? expected) =>
        await Assert.That(HtmlEntities.GetString(name)).IsEqualTo(expected);

    /// <summary>Checks the numbers that stand for other characters.</summary>
    /// <param name="number">The number of the reference.</param>
    /// <param name="expected">The code point.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0L, 0xFFFD)]
    [Arguments(65L, 65)]
    [Arguments(13L, 13)]
    [Arguments(0x80L, 0x20AC)]
    [Arguments(0x81L, 0x81)]
    [Arguments(0x9FL, 0x178)]
    [Arguments(0xA0L, 0xA0)]
    [Arguments(0xD800L, 0xFFFD)]
    [Arguments(0xDFFFL, 0xFFFD)]
    [Arguments(0xE000L, 0xE000)]
    [Arguments(0x10FFFFL, 0x10FFFF)]
    [Arguments(0x110000L, 0xFFFD)]
    public async Task ResolveNumber_GivesTheCodePoint(long number, int expected) =>
        await Assert.That(HtmlEntities.ResolveNumber(number)).IsEqualTo(expected);
}
