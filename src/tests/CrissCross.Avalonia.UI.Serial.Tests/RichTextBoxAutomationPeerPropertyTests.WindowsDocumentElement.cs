// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.Versioning;
using Avalonia.Automation.Peers;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using static CrissCross.Avalonia.UI.Tests.WindowsDocumentElementPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBoxAutomationPeer</c>.</summary>
public sealed partial class RichTextBoxAutomationPeerPropertyTests
{
    /// <summary>Checks only a table has the grid patterns, only a cell the item patterns, and a missing position is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task TablePatterns_BelongToTablesAndCells()
    {
        var editor = new RichTextBox { Text = Ragged };
        using var context = SilentAutomationCalls.Context(new() { Content = editor });
        var table = new RichTextBoxAutomationPeer(editor).GetChildren()[0];
        var cell = table.GetChildren()[0];
        var other = new RichTextBoxAutomationPeer(editor).GetChildren()[1];
        AutomationPeer[] peers = [table, cell, other];

        Gen.Select(Gen.Int[0, peers.Length - 1], Gen.Int[FirstPattern, LastPattern], Drawn.Of).Sample(
            (index, pattern) =>
            {
                var has = context.Node(peers[index]).GetPatternProvider(pattern) is not null;
                return pattern switch
                {
                    GridPatternId or TablePatternId => has == (index == 0),
                    GridItemPatternId or TableItemPatternId => has == (index == 1),
                    _ => true,
                };
            },
            iter: Samples,
            threads: 1);

        var grid = (IWindowsGridProvider)context.Node(table).GetPatternProvider(GridPatternId)!;
        var item = (IWindowsGridItemProvider)context.Node(cell).GetPatternProvider(GridItemPatternId)!;
        await Assert.That(() => grid.GetItem(1, 1)).Throws<InvalidOperationException>();
        await Assert.That(item.GetContainingGrid()).IsSameReferenceAs(context.Node(table));
    }

    /// <summary>Checks every attribute of a plain document is answered from the editor, whatever its brush.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task Attributes_ComeFromTheSegmentOrTheEditor()
    {
        string[] documents = [string.Empty, "plain", Ragged, "<p>one</p><p><i>two</i></p>", "<p><span style='color:#ff0000;font-size:20px;font-family:serif'>styled</span></p>"];
        IBrush?[] brushes = [Brushes.Red, new LinearGradientBrush(), null];

        Gen.Select(Gen.Int[0, documents.Length - 1], Gen.Int[0, brushes.Length - 1], Gen.Int[FirstAttribute, LastAttribute], Drawn.Of).Sample(
            (document, brush, attribute) =>
            {
                var editor = new RichTextBox { Text = documents[document], Foreground = brushes[brush], Background = brushes[brush] };
                using var context = SilentAutomationCalls.Context(new() { Content = editor });
                var provider = (IWindowsTextProvider)context.Node(new RichTextBoxAutomationPeer(editor)).GetPatternProvider(TextPatternId)!;
                var value = provider.GetDocumentRange().GetAttributeValue(attribute);
                if (document > 1)
                {
                    return value is not null;
                }

                return attribute switch
                {
                    FontName => Equals(value, editor.FontFamily.Name),
                    FontWeightId => Equals(value, (int)editor.FontWeight),
                    Foreground => brush == 0 ? value is int : ReferenceEquals(value, SilentAutomationCalls.NotSupported),
                    _ => value is not null,
                };
            },
            iter: Samples,
            threads: 1);

        // The random values need not reach every document with every brush, and each colour has its own fallback.
        foreach (var text in documents)
        {
            foreach (var brush in brushes)
            {
                var editor = new RichTextBox { Text = text, Foreground = brush, Background = brush };
                using var context = SilentAutomationCalls.Context(new() { Content = editor });
                var range = ((IWindowsTextProvider)context.Node(new RichTextBoxAutomationPeer(editor)).GetPatternProvider(TextPatternId)!).GetDocumentRange();
                foreach (var attribute in Enumerable.Range(FirstAttribute, LastAttribute - FirstAttribute))
                {
                    await Assert.That(range.GetAttributeValue(attribute)).IsNotNull();
                }
            }
        }

        var table = new RichTextBox { Text = Ragged };
        using var shown = SilentAutomationCalls.Context(new() { Content = table });
        var all = ((IWindowsTextProvider)shown.Node(new RichTextBoxAutomationPeer(table)).GetPatternProvider(TextPatternId)!).GetDocumentRange();
        for (var position = 0; position < table.Document.Length; position++)
        {
            var one = all.Clone();
            one.MoveEndpointByRange(WindowsTextPatternRangeEndpoint.End, one, WindowsTextPatternRangeEndpoint.Start);
            _ = one.Move(WindowsTextUnit.Character, position);
            one.ExpandToEnclosingUnit(WindowsTextUnit.Character);
            await Assert.That(one.GetAttributeValue(FontWeightId)).IsNotNull();
        }
    }

    /// <summary>Checks the segments of every cell follow one another over the whole of the cell.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task CellSegments_CoverTheirCell()
    {
        var content = Gen.OneOf(
            Gen.Const("a"),
            Gen.Const("<b>bold</b>"),
            Gen.Const("<br>"),
            Gen.Const(" "),
            Gen.Const("<p>p</p>"),
            Gen.Const("<img src='data:image/png;base64,AA'>"),
            Gen.Const("<img>"),
            Gen.Const("<ul><li>i</li></ul>"),
            Gen.Const("<table><tr><td>n<br></td><td></td></tr></table>"),
            Gen.Const("<pre>\n x\r\n</pre>"),
            Gen.Const("<svg><text>s</text></svg>"),
            Gen.Const("<a href='https://example.com/'>link</a>"));

        content.Array[0, FirstPattern % LastPattern].Array[1, TextPatternId % FirstPattern].Sample(
            static cells =>
            {
                var row = string.Concat(Array.ConvertAll(cells, static parts => $"<td>{string.Concat(parts)}</td>"));
                var html = $"<table><tr>{row}</tr></table>";
                var tables = 0;
                foreach (var segment in HtmlContentParser.Parse(html))
                {
                    if (segment.Table is not { } table)
                    {
                        continue;
                    }

                    tables++;
                    foreach (var cell in table.Cells)
                    {
                        var next = 0;
                        foreach (var part in cell.Segments)
                        {
                            if (part.StartIndex != next)
                            {
                                return false;
                            }

                            next = part.EndIndex;
                        }

                        if (next != cell.Length)
                        {
                            return false;
                        }
                    }
                }

                return tables == 1;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(HtmlContentParser.Parse(Ragged)[0].Table!.Cells.Count).IsGreaterThan(1);
    }

    /// <summary>Checks waiting on a process passes the limit on and releases it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task WaitForInputIdle_AnswersWhatTheProcessSays()
    {
        Gen.Select(Gen.Int[0, Samples], Gen.Bool, Drawn.Of).Sample(
            static (limit, isIdle) => WindowsPatternAdapters.WaitThenRelease(Process.GetCurrentProcess(), limit, (_, given) => isIdle && given == limit) == isIdle,
            iter: Samples,
            threads: 1);

        await Assert.That(WindowsPatternAdapters.WaitThenRelease(Process.GetCurrentProcess(), 0, static (_, _) => false)).IsFalse();
    }
}
