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

/// <summary>Tests for <c>RichTextDocument</c>.</summary>
public sealed partial class RichTextDocumentPropertyTests
{
    /// <summary>Checks text appended, inserted, deleted and replaced matches the same edits of a string.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppendTextAndInsertAndDeleteAndReplace_MatchAString() =>
    await Assert.That(static () => Gen.Select(Gen.String[Gen.Char['a', 'z'], 1, 20], Gen.String[Gen.Char['a', 'z'], 1, 20], Gen.Int[0, 100], Drawn.Of).Sample(static (first, second, place) =>
    {
        RichTextDocument document = new();
        document.AppendText(first);
        var at = place % first.Length;
        document.Insert(at, second);
        var expected = first.Insert(at, second);
        document.Delete(at, 1);
        expected = expected.Remove(at, 1);
        document.Replace(0, 1, second);
        expected = second + expected[1..];
        return document.PlainText == expected;
    })).ThrowsNothing();
}
