// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>Card</c>.</summary>
public sealed partial class CardPropertyTests
{
    /// <summary>Checks the header and footer flags are held by their fields and follow the content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task HasHeaderPropertyAndHasFooterProperty_FollowTheContent() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (header, footer) =>
            {
                Card card = new() { Header = header ? "head" : null, Footer = footer ? "foot" : null };
                return card.GetValue(Card.HasHeaderProperty) == header && card.GetValue(Card.HasFooterProperty) == footer;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
