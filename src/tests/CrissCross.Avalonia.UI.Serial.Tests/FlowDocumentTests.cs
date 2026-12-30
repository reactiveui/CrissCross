// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the blocks, ranges and changes of a flow document.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class FlowDocumentTests
{
    /// <summary>The first paragraph.</summary>
    private const string First = "first";

    /// <summary>The second paragraph.</summary>
    private const string Second = "second";

    /// <summary>A position in the first paragraph.</summary>
    private const int Middle = 2;

    /// <summary>The number of paragraphs.</summary>
    private const int ParagraphCount = 2;

    /// <summary>Checks each paragraph has its own block, with its own alignment.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Paragraphs_HaveTheirOwnBlocks()
    {
        var document = Create($"<p style=\"text-align:right\">{First}</p><p style=\"text-align:center\">{Second}</p>");

        await Assert.That(document.Blocks.Count).IsEqualTo(ParagraphCount);
        await Assert.That(GetText(document.Blocks[0])).IsEqualTo(First);
        await Assert.That(GetText(document.Blocks[1])).IsEqualTo(Second);
        await Assert.That(document.Blocks[0].TextAlignment).IsEqualTo(TextAlignment.Right);
        await Assert.That(document.Blocks[1].TextAlignment).IsEqualTo(TextAlignment.Center);
    }

    /// <summary>Checks a line break stays inside its paragraph.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LineBreak_StaysInTheParagraph()
    {
        var document = Create($"{First}<br>{Second}");
        await Assert.That(document.Blocks.Count).IsEqualTo(1);
        await Assert.That(GetText(document.Blocks[0])).IsEqualTo($"{First}|{Second}");
    }

    /// <summary>Checks a range works in both directions and stops at the ends.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Range_GivesTheTextBetweenPointers()
    {
        var document = Create($"<b>{First}</b>");
        var middle = document.GetTextPointer(Middle);

        await Assert.That(document.GetTextRange(middle, document.ContentEnd)).IsEqualTo(First[Middle..]);
        await Assert.That(document.GetTextRange(document.ContentEnd, middle)).IsEqualTo(First[Middle..]);
        await Assert.That(document.GetTextRange(middle, middle)).IsEmpty();
        await Assert.That(document.GetHtmlRange(0, document.Length)).Contains(First);
        var empty = new FlowDocument();
        await Assert.That(empty.GetTextRange(empty.ContentStart, empty.ContentEnd)).IsEmpty();
    }

    /// <summary>Checks positions outside the document, and pointers of another document, are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WrongPositions_AreRefused()
    {
        var document = Create(First);
        await Assert.That(() => document.GetTextPointer(-1)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => document.GetTextPointer(document.Length + 1)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => document.ToggleFormatting(0, -1, TextFormatType.Bold)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => document.GetRange(new FlowDocument().ContentStart, document.ContentEnd)).Throws<InvalidOperationException>();
        await Assert.That(static () => new FlowDocument(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks a pointer that is past the end, because text was removed, gives only the text that is left.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OldPointer_StopsAtTheEnd()
    {
        var document = Create($"{First}{Second}");
        var end = document.ContentEnd;
        var past = document.GetTextPointer(document.Length - 1);
        document.Delete(First.Length, Second.Length);

        await Assert.That(document.GetTextRange(document.ContentStart, end)).IsEqualTo(First);
        await Assert.That(document.GetTextRange(past, end)).IsEmpty();
        await Assert.That(() => document.Delete(document.Length, 1)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => new FlowDocument().Delete(0, 0)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks preformatted text is split at every kind of line ending.</summary>
    /// <param name="ending">The line ending.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("\n")]
    [Arguments("\r")]
    [Arguments("\r\n")]
    public async Task PreformattedText_HasLineBreaks(string ending)
    {
        var document = Create($"<pre>{First}{ending}{ending}{Second}</pre>");
        await Assert.That(GetText(document.Blocks[0])).IsEqualTo($"{First}||{Second}");
    }

    /// <summary>Checks blocks first read after several changes show the latest content, and then follow later changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Blocks_ReadAfterChanges_ShowTheContentAndFollowIt()
    {
        var document = Create($"<p>{First}</p>");
        document.SetText($"<p>{Second}</p>");

        var blocks = document.Blocks;
        await Assert.That(blocks.Count).IsEqualTo(1);
        await Assert.That(GetText(blocks[0])).IsEqualTo(Second);

        document.SetText($"<p>{First}</p><p>{Second}</p>");
        await Assert.That(blocks.Count).IsEqualTo(ParagraphCount);
        await Assert.That(GetText(blocks[0])).IsEqualTo(First);
        await Assert.That(document.Blocks).IsSameReferenceAs(blocks);
    }

    /// <summary>Creates a document.</summary>
    /// <param name="html">The content.</param>
    /// <returns>The document.</returns>
    private static FlowDocument Create(string html)
    {
        var document = new FlowDocument();
        document.SetText(html);
        return document;
    }

    /// <summary>Joins the text of a paragraph.</summary>
    /// <param name="block">The paragraph.</param>
    /// <returns>The text, with a bar for each line break.</returns>
    private static string GetText(IFlowBlock block)
    {
        var text = new StringBuilder();
        foreach (var inline in ((FlowDocument.Paragraph)block).Inlines)
        {
            _ = text.Append(inline is FlowDocument.RunInline run ? run.Text : "|");
        }

        return text.ToString();
    }
}
