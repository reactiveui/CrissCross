// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>HueSlider</c>.</summary>
public sealed partial class HueSliderPropertyTests
{
    /// <summary>Verifies pressing the circle captures the pointer until it is released.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Press_CapturesThePointerUntilReleased()
    {
        const double Turn = 360D;
        var slider = new HueSlider();
        var window = new Window { Content = slider, ShowInTaskbar = false };
        window.Show();
        window.UpdateLayout();
        var circle = Circle(slider);
        circle.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.MouseMoveEvent });
        circle.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = Mouse.MouseDownEvent });
        var captured = circle.IsMouseCaptured;
        circle.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.MouseMoveEvent });
        circle.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = Mouse.MouseUpEvent });
        var released = !circle.IsMouseCaptured;
        window.Close();
        await Assert.That(captured && released && slider.Value >= 0 && slider.Value <= Turn).IsTrue();
    }
}
