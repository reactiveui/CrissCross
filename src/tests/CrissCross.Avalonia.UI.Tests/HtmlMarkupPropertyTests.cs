// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="HtmlMarkup"/>.</summary>
public sealed class HtmlMarkupPropertyTests
{
    /// <summary>The longest name or value of a sample.</summary>
    private const int Longest = 8;

    /// <summary>Checks the bracket found is the first at or after a place, and the end of the text when there is none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindBracket_FindsTheFirstOne() =>
        await Assert.That(static () => Gen.Select(Gen.String[Gen.Char["a<> "], 0, Longest], Gen.Int[0, Longest], Drawn.Of).Sample(static (source, place) =>
        {
            var start = Math.Min(place, source.Length);
            var expected = start;
            while (expected < source.Length && source[expected] != '<')
            {
                expected++;
            }

            return HtmlMarkup.FindBracket(source, start) == expected;
        })).ThrowsNothing();

    /// <summary>Checks the name, the attribute value and the end of a written tag are read back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WrittenTags_AreReadBack()
    {
        var name = Gen.String[Gen.Char['a', 'z'], 1, Longest];
        var value = Gen.String[Gen.Char["ab >/='"], 0, Longest];

        await Assert.That(() => Gen.Select(name, name, value, Drawn.Of).Sample(static (element, attribute, text) =>
        {
            var tag = $"<{element} {attribute}=\"{text}\">";
            var source = $"{tag}after";
            return HtmlMarkup.IsMarkup(source, 0)
                && HtmlMarkup.GetName(source).SequenceEqual(element)
                && HtmlMarkup.GetAttribute(source, 0, attribute).SequenceEqual(text)
                && HtmlMarkup.FindTagEnd(source, 0) == tag.Length - 1;
        })).ThrowsNothing();
    }
}
