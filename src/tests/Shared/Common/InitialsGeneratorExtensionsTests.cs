// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_AVALONIA && REACTIVE_SHIM
using CrissCross.Reactive.Avalonia.UI.Controls;

namespace CrissCross.Reactive.Avalonia.UI.Tests;
#elif CRISSCROSS_AVALONIA
using CrissCross.Avalonia.UI.Controls;

namespace CrissCross.Avalonia.UI.Tests;
#elif CRISSCROSS_MAUI && REACTIVE_SHIM
using CrissCross.Reactive.Maui.UI.Controls;

namespace CrissCross.Reactive.Maui.UI.Tests;
#elif CRISSCROSS_MAUI
using CrissCross.Maui.UI.Controls;

namespace CrissCross.Maui.UI.Tests;
#elif CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the initials from <see cref="InitialsGeneratorExtensions"/>.</summary>
public sealed class InitialsGeneratorExtensionsTests
{
    /// <summary>The initials come from the first and the last word.</summary>
    /// <param name="name">The display name.</param>
    /// <param name="expected">The expected initials.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Cultures]
    [Arguments("John Smith", "JS")]
    [Arguments("john smith", "JS")]
    [Arguments("John Middle Smith", "JS")]
    [Arguments("John", "J")]
    [Arguments("  John   Smith  ", "JS")]
    [Arguments("John Smith (OSG)", "JS")]
    [Arguments("John Smith [Team]", "JS")]
    [Arguments("John Smith {1}", "JS")]
    [Arguments("John Smith OSG)", "JO")]
    [Arguments("John -Smith", "JS")]
    [Arguments("\"John\" @Smith", "JS")]
    [Arguments("--- Smith", "-S")]
    [Arguments("Iva\u0301n E\u0301lan", "IE\u0301")]
    [Arguments("\u0418\u0432\u0430\u043D \u041F\u0435\u0442\u0440\u043E\u0432", "\u0418\u041F")] // Cyrillic: Ivan Petrov
    public async Task InitialsFromDisplayName_UsesTheFirstAndLastWord(string name, string expected) =>
        await Assert.That(name.InitialsFromDisplayName()).IsEqualTo(expected);

    /// <summary>A name without usable letters has no initials.</summary>
    /// <param name="name">The display name.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Cultures]
    [Arguments("")]
    [Arguments("   ")]
    [Arguments("(OSG)")]
    [Arguments("\u5C71\u7530 \u592A\u90CE")] // Japanese name: Yamada Taro
    [Arguments("\u0645\u062D\u0645\u062F \u0639\u0644\u064A")] // Arabic: Muhammad Ali
    [Arguments("\u2603\u2603\u2603")]
    public async Task InitialsFromDisplayName_IsEmptyForOtherNames(string name) =>
        await Assert.That(name.InitialsFromDisplayName()).IsEqualTo(string.Empty);

    /// <summary>Each character belongs to one character set.</summary>
    /// <param name="character">The character.</param>
    /// <param name="expected">The number of the expected character set.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments('A', (int)CharacterType.Standard)]
    [Arguments('\u00E9', (int)CharacterType.Standard)] // e acute
    [Arguments('\u0416', (int)CharacterType.Standard)] // Cyrillic zhe
    [Arguments('\u03A9', (int)CharacterType.Symbolic)] // Greek capital omega
    [Arguments('\u5C71', (int)CharacterType.Symbolic)] // CJK character for mountain
    [Arguments('\u0627', (int)CharacterType.Glyph)] // Arabic alef
    [Arguments('\u0E01', (int)CharacterType.Glyph)] // Thai ko kai
    [Arguments('\u2603', (int)CharacterType.Other)]
    [Arguments('\0', (int)CharacterType.Other)]
    public async Task GetCharacterType_FindsTheSetOfACharacter(char character, int expected) =>
        await Assert.That((int)character.GetCharacterType()).IsEqualTo(expected);

    /// <summary>The first three characters decide, up to an end marker, and glyphs go first.</summary>
    /// <param name="text">The text.</param>
    /// <param name="expected">The number of the expected character set.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("", (int)CharacterType.Other)]
    [Arguments("abc", (int)CharacterType.Standard)]
    [Arguments("ab\u5C71", (int)CharacterType.Symbolic)]
    [Arguments("\u5C71a\u0627", (int)CharacterType.Glyph)]
    [Arguments("abc\u0627", (int)CharacterType.Standard)]
    [Arguments("a\0\u0627", (int)CharacterType.Standard)]
    [Arguments("a\uFEFF\u0627", (int)CharacterType.Standard)]
    public async Task GetCharacterType_ReadsTheStartOfText(string text, int expected) =>
        await Assert.That((int)text.GetCharacterType()).IsEqualTo(expected);

    /// <summary>Initials longer than the usual buffer, from many combining marks, are kept whole.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task InitialsFromDisplayName_KeepsEveryCombiningMark()
    {
        const int markCount = 20;
        var marks = new string('\u0301', markCount);

        await Assert.That($"a{marks} b".InitialsFromDisplayName()).IsEqualTo($"A{marks}B");
    }
}
