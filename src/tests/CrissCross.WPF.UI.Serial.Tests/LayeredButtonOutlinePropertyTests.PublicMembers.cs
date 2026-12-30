// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;
#else
namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Member properties of <c>LayeredButtonOutline</c>.</summary>
public sealed class LayeredButtonOutlinePropertyTests
{
    /// <summary>A button without the outline part takes every outline request without fault and stays as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OutlineRequests_WithoutThePart_ChangeNothing()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Enum<ButtonOutlineKind>(), Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (kind, inset, enabled) =>
                {
                    System.Windows.Controls.Button button = new() { IsEnabled = enabled };
                    var opacity = button.Opacity;
                    LayeredButtonOutline.Show(button, kind, inset);
                    LayeredButtonOutline.OnLoaded(button, new(FrameworkElement.LoadedEvent));
                    LayeredButtonOutline.OnIsEnabledChanged(button, new(UIElement.IsEnabledProperty, !enabled, enabled));
                    return button.IsEnabled == enabled && button.Opacity.CompareTo(opacity) == 0;
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }
}
