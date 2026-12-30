// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Automation;
using System.Windows.Automation.Peers;
using CsCheck;
using SystemText = System.Windows.Controls.TextBlock;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.AutomationPeers;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;

#else
using CrissCross.WPF.UI.AutomationPeers;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>The checks of <c>CardControlAutomationPeer</c> that need WPF.</summary>
public sealed partial class CardControlAutomationPeerPropertyTests
{
    /// <summary>Verifies the kind of thing a card says it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Peer_DescribesACard()
    {
        var peer = new CardControlAutomationPeer(new CardControl());
        await Assert.That(peer.GetClassName() == "CardControl"
            && peer.GetAutomationControlType() == AutomationControlType.Pane
            && ReferenceEquals(peer.GetPattern(PatternInterface.ItemContainer), peer)
            && peer.GetPattern(PatternInterface.Invoke) is null).IsTrue();
    }
}
