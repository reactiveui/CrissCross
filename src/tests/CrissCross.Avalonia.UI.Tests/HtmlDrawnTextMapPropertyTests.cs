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

/// <summary>Checks the map from drawn characters to the source, whole, cut short and after an edit.</summary>
public sealed partial class HtmlDrawnTextMapPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 5_000;

    /// <summary>The longest generated source.</summary>
    private const int Longest = 8;

    /// <summary>The number of ways the drawn text of an edit can be wrong.</summary>
    private const int Faults = 4;

    /// <summary>Documents whose text is hard to place.</summary>
    private static readonly string[] Documents =
    [
        "<svg><![CDATA[x]]>y</svg>z",
        "<math><annotation-xml encoding='text/html'><![CDATA[x]]></annotation-xml></math>",
        "<math><annotation-xml encoding='application/xhtml+xml'><![CDATA[x]]></annotation-xml></math>",
        "<math><annotation-xml encoding='other'><![CDATA[x]]></annotation-xml><mi><![CDATA[y]]></mi></math>",
        "<svg><foreignObject><![CDATA[x]]></foreignObject><desc><![CDATA[y]]></desc></svg>",
        "<p>a\U000F0000b\r</p>\r\n<p>c\r\nd</p>\r",
        "<pre>\r\n&#x41;&#65;&amp;&nbsp;</pre>",
        "<p><a href=\"https://e.com/\">&am &lt &gt &quot &# &#x</a></p>",
        "<p><img src='data:image/png;base64,AA'><br></p><ul><li>i</li></ul>",
        "<table><tr><td>a</td><th>b</th></tr></table>",
    ];

    /// <summary>Checks every prefix of each document, mapped either way, places each drawn character inside the source.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CutDocuments_PlaceEveryCharacterInsideTheSource()
    {
        foreach (var document in Documents)
        {
            for (var length = 0; length <= document.Length; length++)
            {
                var source = document[..length];
                var projection = HtmlTextProjection.Create(source, ControlResourceLimits.Default);
                var drawn = projection.Text;
                for (var index = 0; index < drawn.Length; index++)
                {
                    var (start, size) = projection.GetSourceRange(index, 1);
                    await Assert.That(start >= 0 && size >= 0 && start + size <= source.Length).IsTrue();
                }

                await Assert.That(IsSameOrLeftAlone(source, drawn)).IsTrue();
                await Assert.That(IsSameOrLeftAlone(source, drawn.Length == 0 ? "x" : drawn[..^1])).IsTrue();
            }
        }
    }

    /// <summary>Checks nothing in a document head is drawn, whether the head is closed or ended by the body.</summary>
    /// <param name="source">The document.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<html><head><meta charset=\"utf-8\"> <!--c--> <?x?> <title>T</title></head><p>Body</p>")]
    [Arguments("<html><head><meta charset=\"utf-8\"> <!--c--> <?x?> <link rel=\"a\"> <p>Body</p>")]
    public async Task Head_IsNotDrawn(string source)
    {
        var document = new RichTextDocument();

        document.SetText(source);

        await Assert.That(document.RenderedText.Trim()).IsEqualTo("Body");
    }

    /// <summary>Checks a marker is read back as the number it was written for, in either plane.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Markers_AreReadBack()
    {
        Gen.Int[0, HtmlDrawnTextMap.MarkerCount + HtmlDrawnTextMap.MarkerCount].Sample(
            static number =>
            {
                var marked = new StringBuilder();
                HtmlDrawnTextMap.AppendMarker(marked, number);
                return HtmlDrawnTextMap.TryReadMarker(marked.ToString(), 0, number - 1, out var read, out var length)
                    && read == number
                    && length == marked.Length;
            },
            iter: Samples);

        await Assert.That(HtmlDrawnTextMap.ReadReference("&#", 0).Decoded).IsNull();
    }

    /// <summary>Checks an edit is either left to a whole map or moves the old places by the size of the edit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShiftedMaps_KeepTheOtherPlaces()
    {
        var text = Gen.OneOf(Gen.Const('a'), Gen.Const('b'), Gen.Const(' '), Gen.Const('&'), Gen.Const('#'), Gen.Const('<'))
            .Array[0, Longest]
            .Select(static characters => new string(characters));

        Gen.Select(text, Gen.Int[0, Longest], Gen.Int[0, Longest], text, Gen.Int[0, Faults], Gen.Int[0, Longest], Drawn.Of).Sample(
            static (before, at, removed, added, fault, hole) =>
            {
                var start = Math.Min(at, before.Length);
                var count = Math.Min(removed, before.Length - start);
                var source = before.Remove(start, count).Insert(start, added);
                var ranges = new List<SourceRange>();
                for (var index = 0; index < before.Length; index++)
                {
                    ranges.Add(new(index, index + 1));
                }

                if (fault == 1 && hole < ranges.Count)
                {
                    ranges.RemoveAt(hole);
                }
                else if (fault == Faults - 1 && hole < ranges.Count)
                {
                    ranges[hole] = new(hole, hole);
                }

                SourceRange[] original = [.. ranges];
                if (!HtmlDrawnTextMap.TryShift(before, before, ranges, source, fault == Faults ? $"{source}x" : source))
                {
                    return ranges.SequenceEqual(original);
                }

                // Where each character has a place of its own before the edit, it has one after it.
                return ranges.Count == original.Length + source.Length - before.Length
                    && ranges[^1].End <= source.Length
                    && (fault is 1 or Faults - 1 || !ranges.Exists(place => place != new SourceRange(ranges.IndexOf(place), ranges.IndexOf(place) + 1)));
            },
            iter: Samples * Longest);

        SourceRange[] three = [new(0, 1), new(1, Longest), new(Longest, Longest)];
        await Assert.That(HtmlDrawnTextMap.TryShift("abc", "abc", [.. three], "abbc", "abbc")).IsFalse();
        await Assert.That(HtmlDrawnTextMap.TryShift("abcd", "abcd", [new(0, 1), new(1, Longest)], "abbcd", "abbcd")).IsFalse();
        await Assert.That(HtmlDrawnTextMap.TryShift("ab", "ab", [new(0, 1)], "aab", "aab")).IsFalse();
        await Assert.That(HtmlDrawnTextMap.TryShift("a<", "a", [new(0, 1)], "ab<", "ab")).IsTrue();
    }

    /// <summary>Checks an edit under places of any length is shifted to places inside the new source, or left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnevenPlaces_AreShiftedInsideTheSource()
    {
        var text = Gen.OneOf(Gen.Const('a'), Gen.Const('b'), Gen.Const(' ')).Array[0, Longest].Select(static characters => new string(characters));

        Gen.Select(text, Gen.Int[1, Longest].Array[0, Longest], Gen.Int[0, Longest], Gen.Int[0, Longest], text, Drawn.Of).Sample(
            static (before, widths, at, removed, added) =>
            {
                var ranges = new List<SourceRange>();
                var position = 0;
                foreach (var width in widths)
                {
                    var start = Math.Min(position, before.Length);
                    position += width > Faults ? 1 : width;
                    ranges.Add(new(start, Math.Min(position, before.Length)));
                }

                var from = Math.Min(at, before.Length);
                var source = before.Remove(from, Math.Min(removed, before.Length - from)).Insert(from, added);
                return !HtmlDrawnTextMap.TryShift(before, before, ranges, source, source)
                    || ranges.TrueForAll(place => place.Start >= 0 && place.End <= source.Length);
            },
            iter: Samples * Longest * Longest);

        await Assert.That(HtmlDrawnTextMap.MapMarked("<p>\U000F0FFFa</p>", "a", ControlResourceLimits.Default).Count).IsEqualTo(1);

        // A character in the range of the markers that stands for no marker has no place in the source.
        await Assert.That(HtmlDrawnTextMap.ReadMarkers("a", "\U000F0005", [])[0]).IsNull();

        // The two characters of a Windows line ending share one place, and a marked order can go backwards in the source.
        await Assert.That(HtmlDrawnTextMap.MapMarked("<p>a</p>", "a\r\nb", ControlResourceLimits.Default).Count).IsEqualTo("a\r\nb".Length);
        await Assert.That(HtmlDrawnTextMap.MapMarked("<table><tr><td>a b</td></tr><caption>c d</caption></table>", "c d a b", ControlResourceLimits.Default).Count)
            .IsEqualTo("c d a b".Length);

        // A reference can stand for a character in the range of the markers, and text may be drawn that no marker stands for.
        await Assert.That(HtmlDrawnTextMap.MapMarked("<p>&#xF0FFF;a</p>", "\U000F0FFFa", ControlResourceLimits.Default).Count)
            .IsEqualTo("\U000F0FFFa".Length);
        await Assert.That(HtmlDrawnTextMap.MapMarked("<p>a</p>", "abc", ControlResourceLimits.Default).Count).IsEqualTo("abc".Length);
        await Assert.That(HtmlDrawnTextMap.TryShift("a<", "a<", [new(0, 1), new(0, "a<".Length)], "ab<", "ab<")).IsFalse();
    }

    /// <summary>Gets whether the one pass map gives up or agrees with the marked map.</summary>
    /// <param name="source">The source.</param>
    /// <param name="drawn">The drawn text.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool IsSameOrLeftAlone(string source, string drawn) =>
        HtmlDrawnTextMap.TryReadPlain(source, drawn) is not { } plain
        || plain.SequenceEqual(HtmlDrawnTextMap.MapMarked(source, drawn, ControlResourceLimits.Default));
}
