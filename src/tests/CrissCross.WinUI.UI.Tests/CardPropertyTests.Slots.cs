// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what a <c>Card</c> reports about its header and footer.</summary>
public sealed partial class CardPropertyTests
{
    /// <summary>A card reports a header and a footer while it has them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeaderAndFooter_SetAndCleared_AreReported()
    {
        var card = new Card { Header = "head", Footer = "foot" };
        var filled = $"{card.HasHeader} {card.HasFooter}";

        card.Header = null;
        card.Footer = null;

        await Assert.That($"{filled} {card.HasHeader} {card.HasFooter}").IsEqualTo("True True False False");
    }
}
