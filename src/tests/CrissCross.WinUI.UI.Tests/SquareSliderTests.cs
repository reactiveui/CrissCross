// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the template and notifications of <see cref="SquareSlider"/>.</summary>
public sealed partial class SquareSliderTests
{
    /// <summary>A range change and a new bitmap are announced, and a new template takes the parts over.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_AreAnnounced_AcrossTemplates()
    {
        var slider = new SquareSlider();
        List<string?> announced = [];
        await TestWindow.Show(slider, () =>
        {
            slider.PropertyChanged += (_, args) => announced.Add(args.PropertyName);
            slider.RangeX++;
            var template = slider.Template;
            slider.Template = new();
            _ = slider.ApplyTemplate();
            slider.RangeY++;
            slider.Template = template;
            _ = slider.ApplyTemplate();
            slider.GradientBitmap = null;
            slider.Hue++;
        });

        await Assert.That(announced).Contains(nameof(SquareSlider.RangeX));
        await Assert.That(announced).Contains(nameof(SquareSlider.RangeY));
        await Assert.That(announced).Contains(nameof(SquareSlider.GradientBitmap));
    }
}
