// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using Avalonia.Automation.Peers;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using static CrissCross.Avalonia.UI.Tests.WindowsStaleProviderPropertyFixtures;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBoxAutomationPeer</c>.</summary>
public sealed partial class RichTextBoxAutomationPeerPropertyTests
{
    /// <summary>Checks a cell's provider still answers after its table or its editor has gone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task HeldCells_StillAnswerAfterTheirTableHasGone()
    {
        Gen.Int[0, Changes - 1].Array[1, Changes].Sample(
            static changes =>
            {
                var editor = new RichTextBox { Text = Table };
                var window = new Window { Content = editor };
                window.Show();
                try
                {
                    window.UpdateLayout();
                    using var context = SilentAutomationCalls.Context(window);
                    var peer = ControlAutomationPeer.CreatePeerForElement(editor);
                    var table = peer.GetChildren()[0];
                    var cell = table.GetChildren()[2];
                    var item = (IWindowsGridItemProvider)context.Node(cell).GetPatternProvider(GridItemPatternId)!;
                    var tableItem = (IWindowsTableItemProvider)item;
                    foreach (var change in changes)
                    {
                        Apply(change, window, editor, peer, table);
                    }

                    return cell.GetParent() is null
                        ? Refuses(() => item.GetContainingGrid()) && Refuses(() => tableItem.GetColumnHeaderItems()) && Refuses(() => tableItem.GetRowHeaderItems())
                        : ReferenceEquals(item.GetContainingGrid(), context.Node(table))
                            && tableItem.GetColumnHeaderItems().Length == 1
                            && tableItem.GetRowHeaderItems().Length == 0;
                }
                finally
                {
                    window.Close();
                }
            },
            iter: Samples,
            threads: 1);

        // Taking the editor out of its window takes the parent from a cell that is already held.
        var held = new RichTextBox { Text = Table };
        var shown = new Window { Content = held };
        shown.Show();
        shown.UpdateLayout();
        using var registration = SilentAutomationCalls.Context(shown);
        var cellPeer = ControlAutomationPeer.CreatePeerForElement(held).GetChildren()[0].GetChildren()[2];
        var provider = (IWindowsGridItemProvider)registration.Node(cellPeer).GetPatternProvider(GridItemPatternId)!;
        shown.Content = null;

        await Assert.That(cellPeer.GetParent()).IsNull();
        await Assert.That(() => provider.GetContainingGrid()).Throws<InvalidOperationException>();
        shown.Close();
    }

    /// <summary>Checks a text provider and its range still answer after the editor has left the window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task HeldTextProviders_StillAnswerAfterTheEditorHasGone()
    {
        Gen.Int[0, Changes - 1].Array[1, Changes].Sample(
            static changes =>
            {
                var editor = new RichTextBox { Text = "held" };
                var window = new Window { Content = editor };
                window.Show();
                try
                {
                    window.UpdateLayout();
                    using var context = SilentAutomationCalls.Context(window);
                    var peer = ControlAutomationPeer.CreatePeerForElement(editor);
                    var provider = (IWindowsTextProvider)context.Node(peer).GetPatternProvider(TextPatternId)!;
                    var range = provider.GetDocumentRange();
                    foreach (var change in changes)
                    {
                        Apply(change, window, editor, peer, peer);
                    }

                    window.Content = null;
                    window.UpdateLayout();
                    _ = provider.GetSelection();
                    _ = provider.GetVisibleRanges();
                    _ = range.GetBoundingRectangles();
                    return provider.GetDocumentRange().GetText(-1) == editor.PlainText && editor.PlainText.StartsWith(range.GetText(-1), StringComparison.Ordinal);
                }
                finally
                {
                    window.Close();
                }
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new RichTextBoxAutomationPeer(new()).GetChildren()).IsEmpty();
    }
}
