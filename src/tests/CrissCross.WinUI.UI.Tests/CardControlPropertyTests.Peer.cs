// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>CardControl</c>.</summary>
public sealed partial class CardControlPropertyTests
{
    /// <summary>The peer of a card is a pane named for the control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnCreateAutomationPeer_DescribesACard() =>
        await Assert.That(await UiProperty.Sample(
            static () => new PeerProbe(),
            UiValues.Text,
            static (card, header) =>
            {
                card.Header = header;
                var peer = card.Make();
                return peer.GetClassName() == nameof(CardControl)
                    && peer.GetAutomationControlType() == Microsoft.UI.Xaml.Automation.Peers.AutomationControlType.Pane;
            })).IsTrue();

    /// <summary>Makes the peer.</summary>
    private sealed class PeerProbe : CardControl
    {
        /// <summary>Makes a peer of the card.</summary>
        /// <returns>The peer.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal Microsoft.UI.Xaml.Automation.Peers.AutomationPeer Make() => OnCreateAutomationPeer();
    }
}
