// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#endif

/// <summary>The checks of <c>CardColor</c> that need WinUI.</summary>
public sealed partial class CardColorPropertyTests
{
    /// <summary>Verifies the swatch brush of a new card is transparent.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    /// <remarks>The property system may make the default brush again for each read, so it is compared by colour.</remarks>
    [Test]
    public async Task CardBrush_StartsTransparent()
    {
        var card = new CardColor();
        await Assert.That((card.CardBrush is SolidColorBrush { Color.A: 0 }
                && card.GetValue(CardColor.CardBrushProperty) is SolidColorBrush { Color.A: 0 })).IsTrue();
    }
}
