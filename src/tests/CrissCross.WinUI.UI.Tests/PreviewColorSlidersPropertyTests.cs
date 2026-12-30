// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Color = Windows.UI.Color;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.UIExtensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.UIExtensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the gradient painted from any colours.</summary>
public sealed class PreviewColorSlidersPropertyTests
{
    /// <summary>The difference two sizes may have.</summary>
    private const double Tolerance = 0.001D;

    /// <summary>The stops are spread evenly and the caps take the end colours.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowPreview_SpreadsTheStops() =>
        await Assert.That(await UiProperty.Sample(
            static () => new RgbColorSlider(),
            Gen.Byte.Select(static value => Color.FromArgb(byte.MaxValue, value, value, value)).Array[2, 8],
            static (slider, colors) =>
            {
                PreviewColorSliders.ShowPreview(slider, colors);
                var stops = slider.BackgroundGradient;
                return stops.Count == colors.Length
                    && Math.Abs(stops[0].Offset) < Tolerance
                    && Math.Abs(stops[^1].Offset - 1D) < Tolerance
                    && slider.LeftCapColor.Color == colors[0]
                    && slider.RightCapColor.Color == colors[^1];
            })).IsTrue();
}
