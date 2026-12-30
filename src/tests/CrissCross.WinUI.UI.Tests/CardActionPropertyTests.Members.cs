// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using CardAction = CrissCross.Reactive.WinUI.UI.Controls.CardAction;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CardAction = CrissCross.WinUI.UI.Controls.CardAction;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>CardAction</c>.</summary>
public sealed partial class CardActionPropertyTests
{
    /// <summary>A change of the content keeps the chevron state matching the setting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnContentChanged_GoesToTheChevronState() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Select(Gen.Bool, Gen.OneOf(null, "text").Array[1, 4], Drawn.Of),
            static (panel, input) =>
            {
                var (chevron, contents) = input;
                var card = new CardAction { IsChevronVisible = chevron, Content = "start" };
                _ = ShownSamples.Place(panel, card);
                foreach (var content in contents)
                {
                    card.Content = content;
                }

                var expected = chevron ? "ChevronVisible" : "ChevronCollapsed";
                return ShownSamples.State(card, "ChevronVisible", "ChevronCollapsed") is not { } state || state == expected;
            })).IsTrue();
}
