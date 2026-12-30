// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.CardControl;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.CardControl;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the content state of <c>CardControl</c>.</summary>
public sealed partial class CardControlPropertyTests
{
    /// <summary>The content state says whether there is content, for each new content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnContentChanged_ShowsWhetherThereIsContent() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.OneOf(null, string.Empty, "text", " ").Array[1, 6],
            static (panel, contents) =>
            {
                var card = new Subject();
                _ = ShownSamples.Place(panel, card);
                foreach (var content in contents)
                {
                    card.Content = content;
                    var expected = string.IsNullOrEmpty(content) ? "WithoutContent" : "WithContent";
                    if (ShownSamples.State(card, "WithContent", "WithoutContent") is { } state && state != expected)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
