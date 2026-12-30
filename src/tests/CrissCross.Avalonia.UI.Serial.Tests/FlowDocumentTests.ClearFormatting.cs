// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif
using static CrissCross.Avalonia.UI.Tests.ClearFormattingFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FlowDocument</c>.</summary>
public sealed partial class FlowDocumentTests
{
    /// <summary>Checks the markup that is left after some text is cleared.</summary>
    /// <param name="html">The document.</param>
    /// <param name="start">The first position to clear.</param>
    /// <param name="length">The number of positions to clear.</param>
    /// <param name="expected">The markup that is left.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("<b>one two</b>", 0, 3, "one<b> two</b>")]
    [Arguments("<b>one <i>two</i></b>", 4, 3, "<b>one </b>two")]
    [Arguments("<b>one</b> <i>two</i>", 0, 3, "one <i>two</i>")]
    [Arguments("<b>one</b>", 0, 0, "<b>one</b>")]
    [Arguments("<b><a href=\"https://example.com\">one two</a></b>", 0, 3, "<a href=\"https://example.com\">one<b> two</b></a>")]
    [Arguments("<b><span data-bookmark=\"here\">one</span></b>", 0, 3, "<span data-bookmark=\"here\">one</span>")]
    [Arguments("<b><del data-revision-id=\"1\">one</del></b>", 0, 3, "<del data-revision-id=\"1\">one</del>")]
    [Arguments("<span style=\"text-align:center\"><b>one</b></span>", 0, 3, "<span style=\"text-align:center\">one</span>")]
    [Arguments("<font color=\"red\">one</font>", 0, 3, "one")]
    [Arguments("<b><table><tr><td>one</td><td>two</td></tr></table></b>", 0, 3, "<table><tbody><tr><td>one</td><td><b>two</b></td></tr></tbody></table>")]
    public async Task Range_LosesItsFormatting(string html, int start, int length, string expected)
    {
        var document = new FlowDocument();
        document.SetText(html);
        document.ClearFormatting(start, length);
        await Assert.That(document.Text).IsEqualTo(expected);
    }

    /// <summary>Checks every letter keeps its place, its link and, outside the range, its formatting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RandomRange_LeavesTheRestAlone()
    {
        const int most = 3;
        const int longest = 12;
        var style = Gen.OneOf(
            "<b>|</b>",
            "<em>|</em>",
            "<u>|</u>",
            "<s>|</s>",
            "<span style=\"color:red\">|</span>",
            "<span style=\"font-size:30px\">|</span>");
        var text = Nest(style, Gen.String[Gen.Char['a', 'z'], 1, most]);
        var link = text.Select(static inner => $"<a href=\"https://example.com\">{inner}</a>");
        var line = Nest(style, Gen.OneOf(text, link));
        var html = Gen.OneOf(line, Nest(style, line.Select(static inner => $"<p>{inner}</p>")));
        var example = new FlowDocument();
        example.SetText("<a href=\"https://example.com\">a</a>");
        var plainLink = Describe(example)[0].Format;
        Gen.Select(html, Gen.Int[0, longest], Gen.Int[0, longest], Drawn.Of).Sample((source, start, length) =>
        {
            var document = new FlowDocument();
            document.SetText(source);
            var before = Describe(document);
            document.ClearFormatting(Math.Min(start, document.Length), length);
            var after = Describe(document);
            var matches = before.Count == after.Count;
            for (var index = 0; matches && index < before.Count; index++)
            {
                var letter = before[index];
                var isCleared = letter.Position >= start && letter.Position < start + length;
                matches = after[index] == (isCleared ? letter with { Format = letter.Link is null ? Plain : plainLink } : letter);
            }

            return matches;
        });

        await Assert.That(Describe(new())).IsEmpty();
    }

    /// <summary>Checks the editor clears the selected word, keeps it selected, and can undo.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Selection_IsCleared()
    {
        const string html = "<b>one two</b>";
        var editor = new Editor();
        editor.SetHtml(html);
        using var host = new ControlHost(editor);
        editor.Select(0, WordLength);
        editor.ClearFormatting();

        await Assert.That(editor.Html).IsEqualTo("one<b> two</b>");
        await Assert.That(editor.SelectionStart).IsEqualTo(0);
        await Assert.That(editor.SelectionEnd).IsEqualTo(WordLength);
        editor.Undo();
        await Assert.That(editor.Html).IsEqualTo(html);
    }

    /// <summary>Checks positions outside the document are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task WrongRange_IsRefused()
    {
        var document = new FlowDocument();
        await Assert.That(() => document.ClearFormatting(1, 1)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => document.ClearFormatting(0, -1)).Throws<ArgumentOutOfRangeException>();
    }
}
