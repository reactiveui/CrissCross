// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.HtmlTextProjectionEditPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>HtmlTextProjection</c>.</summary>
public sealed class HtmlTextProjectionPropertyTests
{
    /// <summary>Checks typing and deleting inside words gives the same text and positions as reading the result afresh.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EditInsideAWord_GivesThePositionsOfTheEditedSource()
    {
        var document = Gen.Select(Words, HtmlTextProjectionTests.Documents(), Words, static (first, middle, last) => $"{first} {middle} {last}");

        Gen.Select(document.Array[1, MostPieces], Gen.Int[0, int.MaxValue - 1], Gen.Int[0, MostRemoved], Typed, Drawn.Of).Sample(
            static (pieces, pick, removed, typed) => Matches(string.Concat(pieces), pick, removed, typed));

        await Assert.That(Matches("<p>word</p>", 0, 1, "abc")).IsTrue();
    }

    /// <summary>Checks a word typed into a document keeps the positions without reading the source a second time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TypingInsideAWord_CarriesThePositions()
    {
        const string before = "<p>one <b>two</b></p>";
        const string after = "<p>one <b>tweo</b></p>";
        var previous = HtmlTextProjection.Create(before);
        _ = previous.GetSourceInsertionOffset(0);
        var ranges = new List<SourceRange>();
        for (var index = 0; index < previous.Length; index++)
        {
            var (start, length) = previous.GetSourceRange(index, 1);
            ranges.Add(new(start, start + length));
        }

        var isMoved = HtmlDrawnTextMap.TryShift(before, previous.Text, ranges, after, HtmlTextProjection.Create(after).Text);

        await Assert.That(isMoved).IsTrue();
        await Assert.That(ranges.Count).IsEqualTo(previous.Length + 1);
    }

    /// <summary>Checks an earlier projection still gives its own positions after a later one has taken them over.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EarlierProjection_KeepsItsPositions()
    {
        const string before = "<p>one two</p>";
        const string after = "<p>oxne two</p>";
        var previous = HtmlTextProjection.Create(before);
        var end = previous.GetSourceInsertionOffset(previous.Length);
        var next = HtmlTextProjection.Create(after, ControlResourceLimits.Default, previous);

        await Assert.That(next.GetSourceInsertionOffset(next.Length)).IsEqualTo(end + 1);
        await Assert.That(previous.GetSourceInsertionOffset(previous.Length)).IsEqualTo(end);
    }
}
