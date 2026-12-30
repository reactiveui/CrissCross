// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using Mouse = System.Windows.Input.Mouse;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how <c>BezelRepeatButton</c> answers the pointer.</summary>
public sealed partial class BezelRepeatButtonPropertyTests
{
    /// <summary>The indicator shows while the pointer is over the button and goes when it leaves or focus is lost.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Indicator_FollowsThePointer() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Pointed(),
            UiValues.Margin,
            static (button, thickness) =>
            {
                var hint = ButtonHint.Attach(button);
                button.FocusBorderThickness = thickness;
                button.Enter(ButtonHint.Mouse(Mouse.MouseEnterEvent));
                var hovered = hint.BorderThickness == thickness;
                button.Leave(ButtonHint.Mouse(Mouse.MouseLeaveEvent));
                var left = hint.BorderThickness == new Thickness(0);
                button.Enter(ButtonHint.Mouse(Mouse.MouseEnterEvent));
                button.LoseFocus();
                return hovered && left && hint.BorderThickness == new Thickness(0);
            })).IsTrue();

    /// <summary>The style is never written out, and only a known button name finds one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Style_IsLeftToTheTheme()
    {
        Pointed button = new();
        button.CornerRadius1 = new(1);
        await Assert.That(!button.Serializes(FrameworkElement.StyleProperty)
            && button.Serializes(BezelRepeatButton.CornerRadius1Property)
            && Pointed.Find("Missing") is null
            && Pointed.Find(typeof(BezelButton).FullName!)?.TargetType == typeof(BezelButton)).IsTrue();
    }

    /// <summary>A button whose protected members the test can call.</summary>
    private sealed class Pointed : BezelRepeatButton
    {
        /// <summary>Finds the style of a button.</summary>
        /// <param name="name">The name of the button.</param>
        /// <returns>The style.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Style? Find(string name) => ControlStyle(name);

        /// <summary>Raises the pointer entering.</summary>
        /// <param name="args">The event data.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Enter(MouseEventArgs args) => OnMouseEnter(args);

        /// <summary>Raises the pointer leaving.</summary>
        /// <param name="args">The event data.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Leave(MouseEventArgs args) => OnMouseLeave(args);

        /// <summary>Raises the loss of focus.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void LoseFocus() => OnLostFocus(new(UIElement.LostFocusEvent));

        /// <summary>Gets whether a property is written out.</summary>
        /// <param name="property">The property.</param>
        /// <returns><see langword="true"/> when it is.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool Serializes(DependencyProperty property) => ShouldSerializeProperty(property);
    }
}
