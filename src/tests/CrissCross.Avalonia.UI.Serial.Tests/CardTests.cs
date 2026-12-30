// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the card.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class CardTests
{
    /// <summary>Checks a header and footer set the flags that show them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeaderAndFooter_SetTheirFlags()
    {
        var card = new Card { Header = "header", Footer = "footer" };

        await Assert.That(card.HasHeader).IsTrue();
        await Assert.That(card.HasFooter).IsTrue();
    }
}
