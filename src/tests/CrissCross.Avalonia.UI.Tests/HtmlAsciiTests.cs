// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlAscii"/>.</summary>
public sealed class HtmlAsciiTests
{
    /// <summary>Checks names match in either case only when asked, and only by their ASCII letters.</summary>
    /// <param name="name">The name of an element or attribute.</param>
    /// <param name="text">The name that is looked for.</param>
    /// <param name="ignoreCase">Whether ASCII letters match in either case.</param>
    /// <param name="expected">Whether the names are the same.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("viewBox", "viewbox", true, true)]
    [Arguments("viewBox", "viewbox", false, false)]
    [Arguments("href", "href", false, true)]
    [Arguments("href", "hre", true, false)]
    [Arguments("caf\u00E9", "caf\u00E9", true, true)]
    [Arguments("caf\u00E9", "CAF\u00E9", true, false)]
    [Arguments("caf\u00E9", "CAF\u00C9", true, false)]
    public async Task NameEquals_ComparesNames(string name, string text, bool ignoreCase, bool expected) =>
        await Assert.That(HtmlAscii.NameEquals(name, text, ignoreCase)).IsEqualTo(expected);

    /// <summary>Checks only ASCII capitals are changed, before, between and after other letters.</summary>
    /// <param name="text">The text.</param>
    /// <param name="expected">The text in small letters.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("", "")]
    [Arguments("AbC", "abc")]
    [Arguments("Ab\u00C9 CD", "ab\u00C9 cd")]
    [Arguments("AB\u00C9", "ab\u00C9")]
    [Arguments("\u00C9\u00C9AB", "\u00C9\u00C9ab")]
    public async Task ToLower_LeavesOtherLettersAlone(string text, string expected)
    {
        var characters = text.ToCharArray();

        HtmlAscii.ToLower(characters);

        await Assert.That(new string(characters)).IsEqualTo(expected);
    }

    /// <summary>Checks the white space of HTML is taken off the start, and no other.</summary>
    /// <param name="text">The text.</param>
    /// <param name="expected">The text from its first character that is not white space.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("", "")]
    [Arguments(" \t\n\f\r", "")]
    [Arguments(" \t\n\f\ra b ", "a b ")]
    [Arguments("a", "a")]
    [Arguments("\u00A0a", "\u00A0a")]
    public async Task TrimStart_TakesOffTheWhiteSpaceOfHtml(string text, string expected) =>
        await Assert.That(HtmlAscii.TrimStart(text).ToString()).IsEqualTo(expected);
}
