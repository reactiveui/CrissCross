// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Automation.Peers;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.AutomationPeers;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#else
using CrissCross.WinUI.UI.AutomationPeers;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#endif

/// <summary>The checks of the card control's automation peer that need WinUI.</summary>
public sealed partial class CardControlAutomationPeerPropertyTests
{
    /// <summary>Verifies the peer describes a pane that can be invoked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Peer_DescribesACard() =>
        await Assert.That(await UiProperty.Sample(
            static () => new CardControl(),
            Gen.Const(0),
            static (card, _) =>
            {
                var peer = new CardControlAutomationPeer(card);
                return peer.GetClassName() == "CardControl"
                    && peer.GetAutomationControlType() == AutomationControlType.Pane
                    && peer.GetPattern(PatternInterface.Invoke) is not null;
            })).IsTrue();
}
