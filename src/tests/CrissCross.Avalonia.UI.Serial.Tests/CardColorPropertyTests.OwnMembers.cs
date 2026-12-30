// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>CardColor</c>.</summary>
public sealed partial class CardColorPropertyTests
{
    /// <summary>Checks a subclass hears each change of the subtitle and the colour.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnSubtitlePropertyChangedAndOnColorPropertyChanged_HearEachChange() =>
        await Assert.That(static () => Gen.Select(Gen.String.Where(static s => s.Length > 0), Gen.UInt.Where(static c => c != 0), Drawn.Of).Sample(
            static (subtitle, raw) =>
            {
                Heard card = new() { Subtitle = subtitle, Color = Color.FromUInt32(raw) };
                return card.Subtitles == 1 && card.Colours == 1 && card.CardBrush is SolidColorBrush brush && brush.Color == card.Color;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>A card which counts the changes it hears.</summary>
    [System.Diagnostics.DebuggerDisplay("Heard: {Subtitles}, {Colours}")]
    private sealed class Heard : CardColor
    {
        /// <summary>Gets the number of subtitle changes.</summary>
        internal int Subtitles { get; private set; }

        /// <summary>Gets the number of colour changes.</summary>
        internal int Colours { get; private set; }

        /// <inheritdoc/>
        protected override void OnSubtitlePropertyChanged()
        {
            Subtitles++;
            base.OnSubtitlePropertyChanged();
        }

        /// <inheritdoc/>
        protected override void OnColorPropertyChanged()
        {
            Colours++;
            base.OnColorPropertyChanged();
        }
    }
}
