// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using Grid = System.Windows.Controls.Grid;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using Grid = System.Windows.Controls.Grid;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks dragging over the square.</summary>
public sealed class SquareSliderPropertyTests
{
    /// <summary>The length of each side of the square.</summary>
    private const int Side = 100;

    /// <summary>Verifies the head follows the pointer only while the square holds it, and stays on the square.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dragging_MovesTheHeadOnlyWhileHeld()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var slider = new SquareSlider { Width = Side, Height = Side, RangeX = 1, RangeY = 1 };
            var window = new Window { Content = slider };
            try
            {
                window.Show();
                window.UpdateLayout();
                var grid = (Grid)slider.Content;
                const double Outside = 5;
                slider.HeadX = Outside;
                grid.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = UIElement.MouseMoveEvent });
                var still = slider.HeadX > 1;
                grid.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = UIElement.MouseDownEvent });
                var held = grid.IsMouseCaptured && slider.HeadX <= 1;
                slider.HeadX = Outside;
                grid.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = UIElement.MouseMoveEvent });
                var followed = slider.HeadX <= 1;
                grid.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = UIElement.MouseUpEvent });
                slider.PickerType = PickerType.HSL;
                slider.PickerType = PickerType.HSV;
                return still && held && followed && !grid.IsMouseCaptured;
            }
            finally
            {
                window.Close();
            }
        }
    }
}
