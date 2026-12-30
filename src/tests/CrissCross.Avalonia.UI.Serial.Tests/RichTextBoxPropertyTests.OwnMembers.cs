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

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxPropertyTests
{
    /// <summary>Checks the automation peer of an editor is the rich text peer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnCreateAutomationPeer_MakesTheRichTextPeer() =>
        await Assert.That(static () => Gen.String[Gen.Char['a', 'z'], 0, Registration.Least].Sample(
            static text =>
            {
                RichTextBox editor = new() { Text = text };
                return ControlAutomationPeer.CreatePeerForElement(editor) is RichTextBoxAutomationPeer peer && peer.Value == editor.Document.PlainText;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
