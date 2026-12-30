// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using Card = CrissCross.Reactive.WinUI.UI.Controls.CardColor;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Card = CrissCross.WinUI.UI.Controls.CardColor;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a <c>CardColor</c> that gets a new template.</summary>
public sealed partial class CardColorPropertyTests
{
    /// <summary>The swatch of a new template is at least as high as it is wide.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_NewSwatch_IsAsHighAsWide()
    {
        var card = new Card();
        var replaced = false;
        var square = false;
        await TestWindow.Show(card, async () =>
        {
            var old = TestWindow.Find<FrameworkElement>(card, "PART_Swatch")!;
            PartTemplates.Reapply(card);
            var swatch = TestWindow.Find<FrameworkElement>(card, "PART_Swatch")!;
            replaced = !ReferenceEquals(old, swatch);
            square = await TestWindow.WaitUntil(() => swatch.ActualWidth > 0D && DoubleComparison.AreClose(swatch.MinHeight, swatch.ActualWidth));
        });

        await Assert.That(replaced).IsTrue();
        await Assert.That(square).IsTrue();
    }
}
