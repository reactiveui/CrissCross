// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Automation.Peers;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of <see cref="PersonPictureAutomationPeer"/>.</summary>
public sealed partial class PersonPictureAutomationPeerPropertyTests
{
    /// <summary>Whoever the picture shows, assistive tools are told it is text of this control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Peer_ReportsTextOfThePersonPicture()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.String.Sample(
                static name =>
                {
                    PersonPictureAutomationPeer peer = new(new PersonPicture { DisplayName = name });
                    return peer.GetAutomationControlType() == AutomationControlType.Text
                        && peer.GetClassName() == nameof(PersonPicture);
                },
                threads: 1,
                iter: 30);
            return true;
        }
    }
}
