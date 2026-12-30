// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.UIExtensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.UIExtensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the set-up the colour sliders share.</summary>
public sealed partial class PreviewColorSlidersTests
{
    /// <summary>The difference two sizes may have.</summary>
    private const double Tolerance = 0.001D;

    /// <summary>A new slider covers a byte and paints a horizontal gradient.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Initialize_CoversAByte()
    {
        var slider = new RgbColorSlider();
        var brush = PreviewColorSliders.Initialize(slider, slider);
        await Assert.That((Math.Abs(slider.Minimum - byte.MinValue) < Tolerance
                && Math.Abs(slider.Maximum - byte.MaxValue) < Tolerance
                && ReferenceEquals(slider.Background, brush)
                && Math.Abs(brush.EndPoint.X - 1D) < Tolerance)).IsTrue();
    }

    /// <summary>A gradient given by the caller replaces the old one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetGradient_ReplacesTheStops()
    {
        var slider = new RgbColorSlider();
        GradientStop[] three = [new(), new(), new()];
        GradientStop[] one = [new()];
        PreviewColorSliders.SetGradient(slider, three);
        PreviewColorSliders.SetGradient(slider, one);
        await Assert.That((slider.BackgroundGradient.Count == 1)).IsTrue();
    }

    /// <summary>A missing gradient is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetGradient_Null_Throws()
    {
        var check = static () =>
        {
            try
            {
                PreviewColorSliders.SetGradient(new RgbColorSlider(), null!);
                return false;
            }
            catch (ArgumentNullException)
            {
                return true;
            }
        };
        await Assert.That(check()).IsTrue();
    }

    /// <summary>The settings start as the sliders document them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Metadata_HasTheDefaults() =>
        await Assert.That((Equals(PreviewColorSliders.SmallChangeMetadata().DefaultValue, 1D)
            && Equals(PreviewColorSliders.ComponentMetadata().DefaultValue, string.Empty)
            && PreviewColorSliders.ColorStateMetadata().DefaultValue is not null
            && PreviewColorSliders.CapColorMetadata("LeftCapColor").DefaultValue is null)).IsTrue();
}
