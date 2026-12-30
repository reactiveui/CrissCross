// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="HtmlAscii"/>.</summary>
public sealed class HtmlAsciiPropertyTests
{
    /// <summary>Checks any text is put in small letters one character at a time, each as HTML has it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToLower_AgreesWithChangingEachCharacter() =>
        await Assert.That(static () => Gen.String.Sample(static text =>
        {
            var characters = text.ToCharArray();
            HtmlAscii.ToLower(characters);
            return new string(characters) == string.Create(text.Length, text, static (span, source) =>
            {
                for (var index = 0; index < span.Length; index++)
                {
                    span[index] = char.IsAsciiLetterUpper(source[index]) ? char.ToLowerInvariant(source[index]) : source[index];
                }
            });
        })).ThrowsNothing();

    /// <summary>Checks a name is the same as itself, as its small letters only when case is ignored, and never as a longer name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NameEquals_FollowsTheCaseRule() =>
        await Assert.That(static () => Gen.String.Sample(static text =>
        {
            var characters = text.ToCharArray();
            HtmlAscii.ToLower(characters);
            var lower = new string(characters);
            return HtmlAscii.NameEquals(text, text, false)
                && HtmlAscii.NameEquals(text, text, true)
                && HtmlAscii.NameEquals(text, lower, false) == (text == lower)
                && (!Ascii.IsValid(text) || HtmlAscii.NameEquals(text, lower, true))
                && !HtmlAscii.NameEquals(text, $"{text}x", true);
        })).ThrowsNothing();

    /// <summary>Checks what is left of any text after trimming starts with no white space of HTML and ends the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TrimStart_LeavesTheEndOfTheText() =>
        await Assert.That(static () => Gen.String[" \t\n\f\rab\u00A0"].Sample(static text =>
        {
            var trimmed = HtmlAscii.TrimStart(text).ToString();
            return text.EndsWith(trimmed, StringComparison.Ordinal)
                && (trimmed.Length == 0 || !" \t\n\f\r".Contains(trimmed[0], StringComparison.Ordinal))
                && text[..(text.Length - trimmed.Length)].Trim(' ', '\t', '\n', '\f', '\r').Length == 0;
        })).ThrowsNothing();
}
