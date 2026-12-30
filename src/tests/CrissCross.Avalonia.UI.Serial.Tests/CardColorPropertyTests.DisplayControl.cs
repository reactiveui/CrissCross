// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Controls;
using Arc = CrissCross.Reactive.Avalonia.UI.Controls.Arc;
#else
using CrissCross.Avalonia.UI.Controls;
using Arc = CrissCross.Avalonia.UI.Controls.Arc;
#endif
using static CrissCross.Avalonia.UI.Tests.DisplayControlPropertyFixtures;
using Size = Avalonia.Size;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>CardColor</c>.</summary>
public sealed partial class CardColorPropertyTests
{
    /// <summary>Checks a colour card paints whichever of its colour and brush was set last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Card_PaintsItsLastColourOrBrush()
    {
        Gen.Select(Gen.Bool, Gen.UInt, Drawn.Of).Array[1, 6].Sample(
            static steps =>
            {
                var card = new ExposedCard();
                var colours = 0;
                var brushes = 0;
                var subtitles = 0;
                foreach (var (isBrush, value) in steps)
                {
                    var colour = Color.FromUInt32(value);
                    card.Subtitle = $"{subtitles}";
                    subtitles++;
                    if (isBrush)
                    {
                        var brush = new SolidColorBrush(colour);
                        card.Brush = brush;
                        brushes++;
                        if (!ReferenceEquals(card.CardBrush, brush))
                        {
                            return false;
                        }
                    }
                    else
                    {
                        var isNew = card.Color != colour;
                        card.Color = colour;
                        colours += isNew ? 1 : 0;
                        if (isNew && (card.CardBrush as SolidColorBrush)?.Color != colour)
                        {
                            return false;
                        }
                    }
                }

                return card.Subtitles == subtitles && card.Colours == colours && card.Brushes == brushes;
            },
            threads: 1);

        await Assert.That((new CardColor().CardBrush as SolidColorBrush)?.Color).IsEqualTo(default(Color));
    }
}
