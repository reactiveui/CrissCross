// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>Card</c>.</summary>
public sealed class CardPropertyTests
{
    /// <summary>Verifies HasFooter follows whether the card has a footer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HasFooter_FollowsTheFooter() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Card(),
            UiValues.Flag,
            static (owner, present) =>
            {
                owner.Footer = present ? "footer" : null!;
                return owner.HasFooter == present;
            })).IsTrue();

    /// <summary>Verifies Header keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Header_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Card(),
            Card.HeaderProperty,
            UiValues.Content,
            static (owner, value) => owner.Header = value,
            static owner => owner.Header!)).IsTrue();

    /// <summary>Verifies HasHeader follows whether the card has a header.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HasHeader_FollowsTheHeader() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Card(),
            UiValues.Flag,
            static (owner, present) =>
            {
                owner.Header = present ? "header" : null!;
                return owner.HasHeader == present;
            })).IsTrue();
}
