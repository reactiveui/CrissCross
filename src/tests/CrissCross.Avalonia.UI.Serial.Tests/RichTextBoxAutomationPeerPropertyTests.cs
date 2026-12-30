// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using RichTextBox = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using RichTextBox = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif
using static CrissCross.Avalonia.UI.Tests.EditorSurfacePropertyFixtures;
using Button = Avalonia.Controls.Button;
using TopLevel = Avalonia.Controls.TopLevel;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBoxAutomationPeer</c>.</summary>
public sealed partial class RichTextBoxAutomationPeerPropertyTests
{
    /// <summary>Checks the peer and its ranges describe and change the document.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Peer_DescribesAndChangesTheDocument()
    {
        Gen.Select(Word, Word, Gen.Bool, Gen.Int[-1, 8], Drawn.Of).Sample(Describes, iter: Samples, threads: 1);

        await Assert.That(new RichTextBoxAutomationPeer(new RichTextBox()).Value).IsEmpty();
    }
}
