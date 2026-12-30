// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>CsCheck properties for <see cref="SymbolText"/>.</summary>
public sealed class SymbolTextPropertyTests
{
    /// <summary>Any number gives its character, or nothing when it is not one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FromCodePoint_GivesTheCharacterOfTheCodePoint() =>
        await Assert.That(static () => Gen.OneOf(Gen.Int, Gen.Int[0, 0x10FFFF]).Sample(static codePoint =>
        {
            var text = SymbolText.FromCodePoint(codePoint);
            return codePoint > 0 && Rune.IsValid(codePoint)
                ? text == new Rune(codePoint).ToString()
                : text.Length == 0;
        })).ThrowsNothing();
}
