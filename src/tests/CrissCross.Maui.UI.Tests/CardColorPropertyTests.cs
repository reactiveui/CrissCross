// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the color card mirrors its properties.</summary>
public sealed class CardColorPropertyTests
{
    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var checks = BindablePropertyCheck.Holds(Text, CardColor.TitleProperty, static (CardColor c) => c.Title, static (c, v) => c.Title = v)
            + BindablePropertyCheck.Holds(Text, CardColor.SubtitleProperty, static (CardColor c) => c.Subtitle, static (c, v) => c.Subtitle = v)
            + BindablePropertyCheck.Holds(Colour, CardColor.ColorProperty, static (CardColor c) => c.Color, static (c, v) => c.Color = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the swatch, labels and description follow the properties.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_AreShown()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Text, Text, Colour, Drawn.Of), static input =>
        {
            var (title, subtitle, color) = input;
            var card = new CardColor { Title = title, Subtitle = subtitle, Color = color };
            var swatch = (SolidColorBrush)Find<Border>(card)[0].Background;
            return card.Title == title
                && card.Subtitle == subtitle
                && Equals(card.Color, color)
                && Equals(swatch.Color, color)
                && Find<Label>(card)[1].IsVisible == !string.IsNullOrWhiteSpace(subtitle)
                && SemanticProperties.GetDescription(card) == $"{title}: {subtitle} {color}";
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the swatch keeps its brush until the color changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Swatch_KeepsItsBrushForTheSameColor()
    {
        var card = new CardColor { Color = Microsoft.Maui.Graphics.Colors.Red };
        var swatch = Find<Border>(card)[0];
        var shown = swatch.Background;

        card.Title = "title";
        await Assert.That(ReferenceEquals(swatch.Background, shown)).IsTrue();

        card.Color = Microsoft.Maui.Graphics.Colors.Blue;
        await Assert.That(((SolidColorBrush)swatch.Background!).Color).IsEqualTo(Microsoft.Maui.Graphics.Colors.Blue);
    }
}
