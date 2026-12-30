// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Automation.Peers;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>WindowsAutomationNode</c>.</summary>
public sealed partial class WindowsAutomationNodePropertyTests
{
    /// <summary>The number Windows gives a grid.</summary>
    private const int TableGridId = 10_006;

    /// <summary>The number Windows gives a cell of a grid.</summary>
    private const int CellId = 10_007;

    /// <summary>The number Windows gives a table.</summary>
    private const int TableId = 10_012;

    /// <summary>The number Windows gives text.</summary>
    private const int TextId = 10_014;

    /// <summary>The rows and columns of the table.</summary>
    private const int Side = 2;

    /// <summary>The most words tried.</summary>
    private const int MostWords = 4;

    /// <summary>A table with a header row.</summary>
    private const string Cells = "<table><tr><th>A</th><th>B</th></tr><tr><td>c</td><td>d</td></tr></table>";

    /// <summary>Checks every cell of a table knows its place, and the table its size and headers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task GetRowAndGetColumnAndGetRowSpanAndGetColumnSpan_AgreeWithTheGrid() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, Side - 1], Gen.Int[0, Side - 1], Drawn.Of).Sample(
            static (row, column) =>
            {
                using var context = new WindowsAutomationContext(new());
                RichTextBox editor = new() { Text = Cells, IsDocumentEnabled = true };
                var node = context.Node(ControlAutomationPeer.CreatePeerForElement(editor).GetChildren()[0]);
                var grid = (IWindowsGridProvider)WindowsPatternAdapters.GetProvider(node, TableGridId)!;
                var table = (IWindowsTableProvider)WindowsPatternAdapters.GetProvider(node, TableId)!;
                var cell = (WindowsAutomationNode)grid.GetItem(row, column);
                var place = (IWindowsGridItemProvider)WindowsPatternAdapters.GetProvider(cell, CellId)!;
                return Every.One(
                    grid.GetRowCount() == Side,
                    grid.GetColumnCount() == Side,
                    place.GetRow() == row,
                    place.GetColumn() == column,
                    place.GetRowSpan() == 1,
                    place.GetColumnSpan() == 1,
                    table.GetRowOrColumnMajor() == 0,
                    table.GetColumnHeaders().Length == Side,
                    table.GetRowHeaders() is not null);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a copy of a text range compares equal, finds its own words and moves its end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task CompareAndCompareEndpointsAndFindTextAndFindAttributeAndMoveEndpointByUnit_WorkOnACopy() =>
        await Assert.That(static () => Gen.OneOf(Gen.Const("a"), Gen.Const("bb"), Gen.Const("Ab")).Array[1, MostWords].Sample(
            static words =>
            {
                RichTextBox editor = new() { Text = string.Join(' ', words) };
                using ControlHost host = new(editor);
                using var context = new WindowsAutomationContext(host.Window);
                var node = context.Node(new RichTextBoxAutomationPeer(editor));
                var all = ((IWindowsTextProvider)node.GetPatternProvider(TextId)!).GetDocumentRange();
                var copy = all.Clone();
                var same = all.Compare(copy) && all.CompareEndpoints(WindowsTextPatternRangeEndpoint.Start, copy, WindowsTextPatternRangeEndpoint.Start) == 0;
                var found = all.FindText(words[0], false, false)?.GetText(-1);
                var missing = all.FindAttribute(0, "nothing has this", false) is null;
                var moved = copy.MoveEndpointByUnit(WindowsTextPatternRangeEndpoint.End, WindowsTextUnit.Character, -1);
                return Every.One(same, string.Equals(found, words[0], StringComparison.OrdinalIgnoreCase), missing, moved == -1, all.GetEnclosingElement() is not null);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks focus asked of a node and the node found at a point are answered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task SetFocusAndElementProviderFromPoint_Answer() =>
        await Assert.That(static () => Gen.Int[1, Registration.Greatest].Sample(
            static offset =>
            {
                RichTextBox editor = new() { Text = "words" };
                using ControlHost host = new(editor);
                using var context = SilentAutomationCalls.Context(host.Window);
                var node = context.Node(new RichTextBoxAutomationPeer(editor));
                node.SetFocus();
                var root = context.RootNode;
                var bounds = context.RootNode.GetBoundingRectangle();
                return editor.IsFocused && root.ElementProviderFromPoint(bounds.Left + offset, bounds.Top + offset) is not null;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
