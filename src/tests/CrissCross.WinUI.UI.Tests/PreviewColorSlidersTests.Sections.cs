// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.UIExtensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.UIExtensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the sampled track of a preview slider.</summary>
public sealed partial class PreviewColorSlidersTests
{
    /// <summary>The sections of the sampled track.</summary>
    private const int Sections = 4;

    /// <summary>The component is sampled at even steps from one end of the track to the other.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ShowSections_SamplesEvenSteps()
    {
        var shown = string.Empty;
        var slider = new RgbColorSlider();
        var asked = new List<string>();
        PreviewColorSliders.ShowSections(slider, default, "Red", Sections, (_, component, position) =>
        {
            asked.Add($"{component}{position * Sections}");
            return Color.FromArgb(byte.MaxValue, (byte)(position * byte.MaxValue), 0, 0);
        });
        shown = $"{string.Join(' ', asked)}|{slider.BackgroundGradient.Count}|{slider.LeftCapColor.Color.R} {slider.RightCapColor.Color.R}";

        await Assert.That(shown).IsEqualTo("Red0 Red1 Red2 Red3 Red4|5|0 255");
    }
}
