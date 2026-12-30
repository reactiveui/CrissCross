// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Automation.Peers;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;
#else
namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Automation of <c>CardControl</c>.</summary>
public sealed partial class CardControlPropertyTests
{
    /// <summary>The card gives automation a peer of its own, owned by it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnCreateAutomationPeer_GivesThePeerOfTheCard()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.String.Sample(
                static header =>
                {
                    PeeredCard card = new() { Header = header };
                    return card.Peer() is FrameworkElementAutomationPeer peer && ReferenceEquals(peer.Owner, card);
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }

    /// <summary>A card whose peer factory the test can call.</summary>
    private sealed class PeeredCard : CardControl
    {
        /// <summary>Creates the peer.</summary>
        /// <returns>The peer.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal AutomationPeer Peer() => OnCreateAutomationPeer();
    }
}
