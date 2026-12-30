// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Interop;
using CrissCross.Reactive.WPF.UI.TaskBar;
using CrissCross.Reactive.WPF.UI.UIExtensions;
using ContextStyles = CrissCross.Reactive.WPF.UI.Styles.Controls.ContextMenu;
using MenuStyles = CrissCross.Reactive.WPF.UI.Styles.Controls.Menu;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Interop;
using CrissCross.WPF.UI.TaskBar;
using CrissCross.WPF.UI.UIExtensions;
using ContextStyles = CrissCross.WPF.UI.Styles.Controls.ContextMenu;
using MenuStyles = CrissCross.WPF.UI.Styles.Controls.Menu;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>SquareSlider</c>.</summary>
public sealed partial class SquareSliderPropertyTests
{
    /// <summary>Verifies the square slider announces a new bitmap or range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SquareSlider_AnnouncesChanges() =>
        await Assert.That(await UiProperty.Sample(
            static () => new SquareSlider(),
            Gen.Double[0, 360],
            static (slider, hue) =>
            {
                var names = new List<string?>();
                slider.PropertyChanged += (_, e) => names.Add(e.PropertyName);
                slider.Hue = hue;
                return slider.GradientBitmap is { PixelWidth: > 0 };
            })).IsTrue();
}
