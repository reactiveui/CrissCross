// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="CardColor"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class CardColorPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks repainting from a brush leaves the card painted with that brush.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Repaint_PaintsWithTheBrush()
    {
        var card = new RepaintedCardColor();
        Gen.UInt.Sample(
            value =>
            {
                card.Brush = new global::Avalonia.Media.SolidColorBrush(value);
                card.Repaint();
                return ReferenceEquals(card.CardBrush, card.Brush);
            },
            threads: 1);

        await Assert.That(card.CardBrush).IsNotNull();
    }

    /// <summary>Checks <c>Title</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CardColor()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Title = value;
                return EqualityComparer<string>.Default.Equals(
                    target.Title,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CardColor.TitleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CardColor.TitleProperty.Name).IsEqualTo(nameof(CardColor.Title));
    }

    /// <summary>Checks <c>Subtitle</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Subtitle_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CardColor()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Subtitle = value;
                return EqualityComparer<string>.Default.Equals(
                    target.Subtitle,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CardColor.SubtitleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CardColor.SubtitleProperty.Name).IsEqualTo(nameof(CardColor.Subtitle));
    }

    /// <summary>Checks <c>SubtitleFontSize</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SubtitleFontSize_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CardColor()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SubtitleFontSize = value;
                return EqualityComparer<double>.Default.Equals(
                    target.SubtitleFontSize,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CardColor.SubtitleFontSizeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CardColor.SubtitleFontSizeProperty.Name).IsEqualTo(nameof(CardColor.SubtitleFontSize));
    }

    /// <summary>Checks <c>Color</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Color_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CardColor()),
            Gen.UInt.Select(global::Avalonia.Media.Color.FromUInt32),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Color = value;
                return EqualityComparer<global::Avalonia.Media.Color>.Default.Equals(
                    target.Color,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CardColor.ColorProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CardColor.ColorProperty.Name).IsEqualTo(nameof(CardColor.Color));
    }

    /// <summary>Checks <c>Brush</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Brush_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CardColor()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Brush = value;
                return EqualityComparer<global::Avalonia.Media.IBrush>.Default.Equals(
                    target.Brush,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CardColor.BrushProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CardColor.BrushProperty.Name).IsEqualTo(nameof(CardColor.Brush));
    }

    /// <summary>A color card that can be repainted from a test.</summary>
    private sealed class RepaintedCardColor : CardColor
    {
        /// <summary>Repaints the card.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Repaint() => OnBrushPropertyChanged();
    }
}
