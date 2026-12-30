// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Automation.Peers;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBoxAutomationPeer</c>.</summary>
public sealed partial class RichTextBoxAutomationPeerPropertyTests
{
    /// <summary>The furthest a position is asked for.</summary>
    private const int Furthest = 20;

    /// <summary>Checks ranges stay inside the text, and reading and selecting one agree.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task GetRangeAndDocumentRangeAndSelectionRange_StayInsideTheText() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, Furthest], Gen.Int[0, Furthest], Gen.Bool, Drawn.Of).Sample(
            static (start, length, top) =>
            {
                const string words = "some words here";
                RichTextBox editor = new() { Text = words };
                using ControlHost host = new(editor);
                RichTextBoxAutomationPeer peer = new(editor);
                var changes = 0;
                peer.TextSelectionChanged += (_, _) => changes++;
                var range = peer.GetRange(Math.Min(start, words.Length), Math.Min(length, words.Length - Math.Min(start, words.Length)));
                range.Select();
                range.ScrollIntoView(top);
                range.ScrollIntoView();
                var selected = peer.SelectionRange;
                return Every.One(
                    peer.DocumentRange.GetText() == words,
                    range.Start >= 0 && range.End >= range.Start && range.End <= words.Length,
                    selected.Start == range.Start && selected.End == range.End,
                    range.GetText() == words[range.Start..range.End],
                    range.GetText(0).Length == 0,
                    range.GetBoundingRectangles() is not null,
                    changes <= 1);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the peer describes the editor as a document.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task GetAutomationControlTypeCoreAndGetClassNameCoreAndGetPlaceholderTextCoreAndGetChildrenCore_DescribeTheEditor() =>
        await Assert.That(static () => Gen.String[Gen.Char['a', 'z'], 0, Furthest].Sample(
            static placeholder =>
            {
                Editor editor = new() { Watermark = placeholder };
                using ControlHost host = new(editor);
                var peer = editor.Peer();
                return Every.One(
                    peer is RichTextBoxAutomationPeer,
                    peer.GetAutomationControlType() == AutomationControlType.Edit,
                    peer.GetClassName().Contains("RichTextBox", StringComparison.Ordinal),
                    (peer.GetPlaceholderText() ?? string.Empty) == placeholder,
                    peer.GetChildren() is not null);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>An editor which shows its peer.</summary>
    [System.Diagnostics.DebuggerDisplay("Editor: {Text}")]
    private sealed class Editor : RichTextBox
    {
        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(RichTextBox);

        /// <summary>Makes the peer.</summary>
        /// <returns>The peer.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal AutomationPeer Peer() => OnCreateAutomationPeer();
    }
}
