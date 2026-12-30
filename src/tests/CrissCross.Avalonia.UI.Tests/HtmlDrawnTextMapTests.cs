// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlDrawnTextMap"/>.</summary>
public sealed class HtmlDrawnTextMapTests
{
    /// <summary>The number of a marker.</summary>
    private const int Marker = 5;

    /// <summary>Checks each drawn character is placed on the character of the source it came from.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MapMarked_PlacesEveryDrawnCharacter()
    {
        var map = HtmlDrawnTextMap.MapMarked("<p>ab</p>", "ab", ControlResourceLimits.Default);

        await Assert.That(map.Count).IsEqualTo("ab".Length);
        await Assert.That(map[0].Start).IsEqualTo("<p>".Length);
        await Assert.That(map[1].Start).IsEqualTo("<p>a".Length);
    }

    /// <summary>Checks a written marker is read back, and an unfinished reference stands for nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Markers_AreReadBack()
    {
        var marked = new StringBuilder();
        HtmlDrawnTextMap.AppendMarker(marked, Marker);

        await Assert.That(HtmlDrawnTextMap.TryReadMarker(marked.ToString(), 0, Marker - 1, out var number, out var length)).IsTrue();
        await Assert.That(number).IsEqualTo(Marker);
        await Assert.That(length).IsEqualTo(marked.Length);
        await Assert.That(HtmlDrawnTextMap.ReadReference("&#", 0).Decoded).IsNull();
    }

    /// <summary>Checks the search for a numbered part stops at a bracket or a null character, and finds nothing after the last.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The first position to look at.</param>
    /// <param name="expected">The position that is found.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("ab<c", 0, 2)]
    [Arguments("ab\0c<", 0, 2)]
    [Arguments("<a\0", 1, 2)]
    [Arguments("<a", 1, -1)]
    [Arguments("a", 1, -1)]
    public async Task FindNumbered_StopsAtABracketOrANullCharacter(string source, int start, int expected) =>
        await Assert.That(HtmlDrawnTextMap.FindNumbered(source, start)).IsEqualTo(expected);

    /// <summary>Checks a null character is recorded as drawn only where the parser draws one: in the text of a drawing or formula.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadParse_RecordsTheNullCharactersThatAreDrawn()
    {
        const string source = "a\0<svg>\0</svg><math><mi>\0</mi>\0</math><p title='\0'>\0</p>";
        var inDrawing = source.IndexOf("<svg>", StringComparison.Ordinal) + "<svg>".Length;
        var inFormula = source.IndexOf("</mi>", StringComparison.Ordinal) + "</mi>".Length;

        var parsed = HtmlDrawnTextMap.ReadParse(source, static probe => HtmlDocumentNormalizer.ParseBody(probe, ControlResourceLimits.Default));

        await Assert.That(parsed.DrawnNulls.Order()).IsEquivalentTo([inDrawing, inFormula]);
        await Assert.That(parsed.Sections).IsEmpty();
    }

    /// <summary>Checks a drawn null character has the position of the null character in the source, and a dropped one has none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MapMarked_PlacesADrawnNullCharacter()
    {
        const string source = "\0<math>\0a</math>";
        var inFormula = source.IndexOf("<math>", StringComparison.Ordinal) + "<math>".Length;

        var map = HtmlDrawnTextMap.MapMarked(source, "\uFFFDa", ControlResourceLimits.Default);

        await Assert.That(map.Count).IsEqualTo("\uFFFDa".Length);
        await Assert.That(map[0]).IsEqualTo(new(inFormula, inFormula + 1));
        await Assert.That(map[1].Start).IsEqualTo(inFormula + 1);
    }
}
