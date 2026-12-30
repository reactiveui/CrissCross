// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.UIExtensions;
#else
using CrissCross.WPF.UI.UIExtensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the end caps of <c>RgbColorSlider</c>.</summary>
public sealed partial class RgbColorSliderPropertyTests
{
    /// <summary>Each end of the slider has a brush of its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CapColors_AreSeparateBrushes()
    {
        RgbColorSlider slider = new();
        var apart = !ReferenceEquals(slider.LeftCapColor, slider.RightCapColor);
        var changed = new List<string?>();
        slider.PropertyChanged += (_, args) => changed.Add(args.PropertyName);
        System.Windows.Media.SolidColorBrush left = new();
        System.Windows.Media.SolidColorBrush right = new();
        slider.LeftCapColor = left;
        slider.RightCapColor = right;
        await Assert.That(apart
            && ReferenceEquals(slider.LeftCapColor, left)
            && ReferenceEquals(slider.RightCapColor, right)
            && changed.Count == 2).IsTrue();
    }

    /// <summary>Cap colours can be set when nothing listens for them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CapColors_AreSetWithoutListeners()
    {
        System.Windows.Media.SolidColorBrush brush = new();
        RgbColorSlider slider = new() { LeftCapColor = brush, RightCapColor = brush };
        await Assert.That(ReferenceEquals(slider.LeftCapColor, slider.RightCapColor)).IsTrue();
    }
}
