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

/// <summary>Tests for <c>RichTextBoxAutomationPeer</c>.</summary>
public sealed partial class RichTextBoxAutomationPeerPropertyTests
{
    /// <summary>Checks the peer writes text only into an editor which may be changed, and finds a range under a point.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task IsReadOnlyAndSetValueAndRangeFromPoint_FollowTheEditor() =>
        await Assert.That(static () => Gen.Select(Gen.String[Gen.Char['a', 'z'], 1, Registration.Least], Gen.Bool, Drawn.Of).Sample(
            static (text, locked) =>
            {
                RichTextBox editor = new() { IsReadOnly = locked };
                RichTextBoxAutomationPeer peer = new(editor);
                using ControlHost host = new(editor);
                var range = peer.RangeFromPoint(default);
                try
                {
                    peer.SetValue(text);
                }
                catch (InvalidOperationException)
                {
                    return peer.IsReadOnly && range is not null;
                }

                return !peer.IsReadOnly && range is not null && editor.Document.PlainText == text;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
