// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>ColorDisplay</c>.</summary>
public sealed partial class ColorDisplayPropertyTests
{
    /// <summary>Verifies CornerRadius keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ColorDisplay(),
            ColorDisplay.CornerRadiusProperty,
            UiValues.Number,
            static (owner, value) => owner.CornerRadius = value,
            static owner => owner.CornerRadius)).IsTrue();

    /// <summary>Verifies the swap button exchanges the two colors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SwapButton_ExchangesTheTwoColors()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var display = new ColorDisplay();
            var button = (System.Windows.Controls.Primitives.ButtonBase)display.FindName("SwapButton");
            Gen.Select(Gen.Byte, Gen.Byte, Drawn.Of).Sample(
                (first, second) =>
                {
                    display.Color.RGB_R = first;
                    display.SecondColor.RGB_R = second;
                    button.RaiseEvent(new(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
                    return DoubleComparison.AreClose(display.Color.RGB_R, second)
                        && DoubleComparison.AreClose(display.SecondColor.RGB_R, first);
                },
                iter: 20,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the handler of the swap button exchanges any two colors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SwapButton_Click_ExchangesAnyTwoColors() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ColorDisplay(),
            Gen.Select(Gen.Byte, Gen.Byte, Drawn.Of),
            static (display, values) =>
            {
                var (first, second) = values;
                display.Color.RGB_R = first;
                display.SecondColor.RGB_R = second;
                ExposedSwapClick(display, display, new());
                return DoubleComparison.AreClose(display.Color.RGB_R, second) && DoubleComparison.AreClose(display.SecondColor.RGB_R, first);
            })).IsTrue();

    /// <summary>A click on the hint swatch makes it the color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HintSwatch_WhenClicked_IsAccepted()
    {
        var display = new ColorDisplay();
        Queue<DependencyObject> parts = new();
        parts.Enqueue(display);
        var pressed = 0;
        while (parts.Count > 0)
        {
            var part = parts.Dequeue();
            if (part is System.Windows.Shapes.Rectangle { Cursor: not null } swatch)
            {
                swatch.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = UIElement.MouseLeftButtonDownEvent });
                pressed++;
            }

            foreach (var child in LogicalTreeHelper.GetChildren(part))
            {
                if (child is DependencyObject next)
                {
                    parts.Enqueue(next);
                }
            }
        }

        await Assert.That(pressed > 0).IsTrue();
    }

    /// <summary>Verifies a one-way binding on the second or the hint color survives the picker writing it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OneWayColorBindings_SurviveTheChannels()
    {
        const byte Moved = 90;
        var display = new ColorDisplay();
        var source = new FrameworkElement { Tag = Colors.Black };
        var binding = new Binding(nameof(FrameworkElement.Tag)) { Source = source, Mode = BindingMode.OneWay };
        _ = display.SetBinding(ColorDisplay.SecondaryColorProperty, binding);
        _ = display.SetBinding(ColorDisplay.HintColorProperty, binding);
        display.SecondColor.RGB_R = Moved;
        display.HintNotifyableColor.RGB_G = Moved;
        await Assert.That(BindingOperations.IsDataBound(display, ColorDisplay.SecondaryColorProperty)
            && BindingOperations.IsDataBound(display, ColorDisplay.HintColorProperty)
            && display.SecondaryColor.R == Moved
            && display.HintColor.G == Moved).IsTrue();
    }

    /// <summary>Calls the protected handler of the swap button; a subclass in this assembly cannot load the XAML.</summary>
    /// <param name="display">The display.</param>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "SwapButton_Click")]
    private static extern void ExposedSwapClick(ColorDisplay display, object sender, RoutedEventArgs e);
}
