// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Flag properties of <c>Card</c>.</summary>
public sealed partial class CardPropertyTests
{
    /// <summary>The header and footer flags follow their content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeaderAndFooterProperties_FollowTheContent()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (header, footer) =>
                {
                    Card card = new() { Header = header ? "h" : null!, Footer = footer ? "f" : null! };
                    return (bool)card.GetValue(Card.HasHeaderProperty) == header && (bool)card.GetValue(Card.HasFooterProperty) == footer;
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }
}
