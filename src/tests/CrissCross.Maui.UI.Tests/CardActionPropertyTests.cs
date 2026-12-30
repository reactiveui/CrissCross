// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the card action keeps its chevron setting.</summary>
public sealed class CardActionPropertyTests
{
    /// <summary>Checks the bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var checks = BindablePropertyCheck.Holds(Gen.Bool, CardAction.IsChevronVisibleProperty, static (CardAction c) => c.IsChevronVisible, static (c, v) => c.IsChevronVisible = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the chevron setting keeps its value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsChevronVisible_RoundTrips()
    {
        var checks = PropertyCheck.Holds(Gen.Bool, static visible => new CardAction { IsChevronVisible = visible }.IsChevronVisible == visible);

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(new CardAction().IsChevronVisible).IsTrue();
    }
}
