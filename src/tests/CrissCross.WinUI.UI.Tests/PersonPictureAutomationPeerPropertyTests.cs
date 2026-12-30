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

/// <summary>Checks <c>PersonPictureAutomationPeer</c>.</summary>
public sealed class PersonPictureAutomationPeerPropertyTests
{
    /// <summary>A peer of any picture reports a text element named for the control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAutomationControlTypeCoreAndGetClassNameCore_DescribeAPicture() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            UiValues.Text,
            static (_, name) =>
            {
                using var picture = new PersonPicture { DisplayName = name };
                var peer = new CoreProbe(picture);
                return peer.Kind == Microsoft.UI.Xaml.Automation.Peers.AutomationControlType.Text
                    && peer.Name == nameof(PersonPicture);
            })).IsTrue();

    /// <summary>Reads the core answers of a peer.</summary>
    /// <param name="owner">The picture.</param>
    private sealed class CoreProbe(PersonPicture owner) : PersonPictureAutomationPeer(owner)
    {
        /// <summary>Gets the control type.</summary>
        internal Microsoft.UI.Xaml.Automation.Peers.AutomationControlType Kind => GetAutomationControlTypeCore();

        /// <summary>Gets the class name.</summary>
        internal string Name => GetClassNameCore();
    }
}
