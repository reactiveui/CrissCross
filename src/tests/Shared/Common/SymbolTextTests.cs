// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="SymbolText"/>.</summary>
public sealed class SymbolTextTests
{
    /// <summary>A code point that is no character gives no text.</summary>
    /// <param name="codePoint">The code point.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0)]
    [Arguments(-1)]
    [Arguments(0xD800)]
    [Arguments(0xDFFF)]
    [Arguments(0x110000)]
    public async Task FromCodePoint_OfNoCharacter_IsEmpty(int codePoint) =>
        await Assert.That(SymbolText.FromCodePoint(codePoint)).IsEmpty();

    /// <summary>A code point gives its character, as a surrogate pair above U+FFFF.</summary>
    /// <param name="codePoint">The code point.</param>
    /// <param name="length">The number of UTF-16 units.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0xE710, 1)]
    [Arguments(0x10FFFF, 2)]
    public async Task FromCodePoint_OfACharacter_IsThatCharacter(int codePoint, int length)
    {
        var text = SymbolText.FromCodePoint(codePoint);

        await Assert.That(text.Length).IsEqualTo(length);
        await Assert.That(char.ConvertToUtf32(text, 0)).IsEqualTo(codePoint);
    }
}
