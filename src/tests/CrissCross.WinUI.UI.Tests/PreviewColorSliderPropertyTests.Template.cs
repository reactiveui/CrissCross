// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.UIExtensions.PreviewColorSlider;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.UIExtensions.PreviewColorSlider;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks templating of <c>PreviewColorSlider</c>.</summary>
public sealed partial class PreviewColorSliderPropertyTests
{
    /// <summary>Applying the template draws the gradient.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_DrawsTheGradient() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Int[1, 10],
            static (panel, step) =>
            {
                var slider = new DrawProbe { SmallChangeBindable = step };
                var before = slider.Draws;
                _ = ShownSamples.Place(panel, slider);
                return slider.Draws > before;
            })).IsTrue();

    /// <summary>Counts the drawing.</summary>
    private sealed class DrawProbe : Subject
    {
        /// <summary>Gets the number of drawings.</summary>
        internal int Draws { get; private set; }

        /// <inheritdoc/>
        protected override void GenerateBackground() => Draws++;
    }
}
