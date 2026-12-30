// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.ParsedStructurePropertyFixtures;
using Thickness = Avalonia.Thickness;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FlowDocument</c>.</summary>
public sealed partial class FlowDocumentPropertyTests
{
    /// <summary>Checks a table keeps its size, and each cell its place, background and border.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Table_KeepsItsShapeAndStyle()
    {
        Gen.Select(Gen.Int[1, Most], Gen.Int[1, Most], Gen.Int[1, Widest], Gen.UInt, Gen.Int[1, Most], Drawn.Of).Sample(Keeps, iter: ParsedStructurePropertyFixtures.Samples, threads: 1);

        await Assert.That(new RichTextTableCell().RowSpan).IsEqualTo(new RichTextTableCell().ColumnSpan);
    }

    /// <summary>Checks a link keeps its target and a page break is kept, before a block or on its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task LinksAndBreaks_AreKept()
    {
        Gen.Select(Gen.String[Gen.Char['a', 'z'], 1, 6], Gen.Bool, Drawn.Of).Sample(
            static (word, isOwnLine) =>
            {
                var document = new FlowDocument();
                var link = $"<a href=\"https://example.com/\" target=\"{word}\">{word}</a>";
                document.SetText(isOwnLine ? $"<p>{link}</p><br style=\"break-before:page\"><p>x</p>" : $"<p>{link}</p><p style=\"break-before:page\">x</p>");
                var targets = 0;
                var breaks = 0;
                var before = 0;
                foreach (var segment in document.Segments)
                {
                    targets += segment.HyperlinkTarget == word ? 1 : 0;
                    breaks += segment.IsPageBreak ? 1 : 0;
                    before += segment.BreakPageBefore ? 1 : 0;
                }

                var pointer = document.ContentEnd;
                return Every.One(
                    targets == 1,
                    breaks == (isOwnLine ? 1 : 0),
                    isOwnLine || before == 1,
                    ReferenceEquals(pointer.Document, document) && pointer.Offset == document.Length);
            },
            iter: ParsedStructurePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new FlowDocument().ContentStart.Offset).IsEqualTo(0);
    }
}
