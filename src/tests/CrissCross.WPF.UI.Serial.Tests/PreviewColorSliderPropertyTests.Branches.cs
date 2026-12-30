// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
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

/// <summary>Takes both sides of the choices in <c>PreviewColorSlider</c>.</summary>
public sealed partial class PreviewColorSliderPropertyTests
{
    /// <summary>A new cap brush is announced to a listener, and kept when there is none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CapColors_AreAnnouncedOnlyToAListener()
    {
        OwnSlider slider = new();
        System.Windows.Media.SolidColorBrush brush = new(System.Windows.Media.Colors.Red);
        slider.LeftCapColor = brush;
        slider.RightCapColor = brush;
        var names = new List<string?>();
        slider.PropertyChanged += (_, e) => names.Add(e.PropertyName);
        slider.LeftCapColor = brush;
        slider.RightCapColor = brush;
        await Assert.That(ReferenceEquals(slider.LeftCapColor, brush) && ReferenceEquals(slider.RightCapColor, brush) && names.Count == 2).IsTrue();
    }

    /// <summary>A slider of the user's own.</summary>
    private sealed class OwnSlider : PreviewColorSlider
    {
        /// <inheritdoc/>
        protected override void GenerateBackground() => SetBackgroundGradient([]);
    }
}
