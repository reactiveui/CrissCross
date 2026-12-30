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

/// <summary>Checks editing a flow document against the same edit of a string.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class FlowDocumentPropertyTests
{
    /// <summary>The number of documents each property is given.</summary>
    private const int Samples = 100;

    /// <summary>The changes made by setting the text and then refreshing.</summary>
    private const int Changes = 2;

    /// <summary>A position after the end of a document with one character.</summary>
    private const int PastTheEnd = 2;

    /// <summary>Text that is drawn exactly as it is written.</summary>
    private static readonly Gen<string> Words = Gen.Char['a', 'e'].Array[1, 12].Select(static letters => new string(letters));

    /// <summary>A document with a range inside it.</summary>
    private static readonly Gen<Drawn<string, int, int>> Ranges =
        Words.SelectMany(static text => Gen.Int[0, text.Length - 1].SelectMany(
            start => Gen.Int[1, text.Length - start].Select(length => Drawn.Of(text, start, length))));

    /// <summary>Checks a wrapped document and the text set on it are what is read back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetText_IsReadBack()
    {
        Words.Sample(
            static text =>
            {
                var core = new RichTextDocument();
                var document = new FlowDocument(core);
                var changes = 0;
                document.TextChanged += (_, _) => changes++;
                document.SetText(text);
                document.Refresh();
                return changes == Changes
                    && document.Text == text
                    && document.PlainText == text
                    && core.RenderedText == text
                    && document.Length == text.Length
                    && document.ContentStart.Offset == 0
                    && document.ContentEnd.Offset == text.Length
                    && ReadBlocks(document) == text;
            },
            iter: Samples);

        await Assert.That(new FlowDocument().Length).IsEqualTo(0);
    }

    /// <summary>Checks appending and inserting add the text where a string would.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppendAndInsert_MatchAString()
    {
        Gen.Select(Words, Words, Gen.Int[0, 100], Drawn.Of).Sample(
            static (text, added, position) =>
            {
                var appended = Create(text);
                appended.AppendText(added);
                var offset = position % (text.Length + 1);
                var inserted = Create(text);
                inserted.Insert(offset, added);
                return appended.PlainText == text + added && inserted.PlainText == text.Insert(offset, added);
            },
            iter: Samples);

        await Assert.That(static () => Create("a").Insert(PastTheEnd, "b")).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks deleting and replacing change the text as they would a string.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DeleteAndReplace_MatchAString()
    {
        Gen.Select(Ranges, Words, Drawn.Of).Sample(
            static (range, added) =>
            {
                var (text, start, length) = range;
                var deleted = Create(text);
                deleted.Delete(start, length);
                var replaced = Create(text);
                replaced.Replace(start, length, added);
                var removed = Create(text);
                removed.Replace(start, length, null);
                return deleted.PlainText == text.Remove(start, length)
                    && replaced.PlainText == text.Remove(start, length).Insert(start, added)
                    && removed.PlainText == deleted.PlainText;
            },
            iter: Samples);

        await Assert.That(static () => Create("a").Delete(1, 1)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks formatting a range never changes the text, and toggling it again takes it off.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Formatting_KeepsTheText()
    {
        Gen.Select(Ranges, Gen.OneOf(Enum.GetValues<TextFormatType>()), Drawn.Of).Sample(
            static (range, format) =>
            {
                var (text, start, length) = range;
                var document = Create(text);
                var on = document.ToggleFormatting(start, length, format);
                var kept = document.PlainText == text;
                var off = document.ToggleFormatting(start, length, format);
                _ = document.ToggleFormatting(start, length, format);
                document.ClearFormatting(start, length);
                var cleared = document.PlainText == text;
                document.ClearFormatting();
                return on && !off && kept && cleared && document.PlainText == text && document.Text == text;
            },
            iter: Samples);

        await Assert.That(static () => Create("a").ToggleFormatting(0, -1, TextFormatType.Bold)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks a range is the same text whether it is read by offsets, by pointers in either order or as HTML.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Ranges_ReadTheSameText()
    {
        Ranges.Sample(
            static range =>
            {
                var (text, start, length) = range;
                var document = Create(text);
                var first = document.GetTextPointer(start);
                var last = document.GetTextPointer(start + length);
                var expected = text[start..(start + length)];
                return document.GetRange(last, first) == new DocumentSpan(start, length)
                    && document.GetTextRange(first, last) == expected
                    && Create(document.GetHtmlRange(start, length)).PlainText == expected;
            },
            iter: Samples);

        await Assert.That(static () => Create("a").GetTextPointer(PastTheEnd)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => Create("a").GetRange(Create("a").ContentStart, Create("a").ContentEnd)).Throws<InvalidOperationException>();
    }

    /// <summary>Creates a document.</summary>
    /// <param name="text">The content.</param>
    /// <returns>The document.</returns>
    private static FlowDocument Create(string text)
    {
        var document = new FlowDocument();
        document.SetText(text);
        return document;
    }

    /// <summary>Reads the text of the runs in the blocks.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The text.</returns>
    private static string ReadBlocks(FlowDocument document)
    {
        var text = new StringBuilder();
        foreach (var block in document.Blocks)
        {
            foreach (var inline in ((FlowDocument.Paragraph)block).Inlines)
            {
                _ = text.Append(((FlowDocument.RunInline)inline).Text);
            }
        }

        return text.ToString();
    }
}
