// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using CsCheck;
using Microsoft.Xaml.Behaviors;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Behaviors;
using CrissCross.Reactive.WPF.UI.Controls;
using LibraryTextBox = CrissCross.Reactive.WPF.UI.Controls.TextBox;
#else
using CrissCross.WPF.UI.Behaviors;
using CrissCross.WPF.UI.Controls;
using LibraryTextBox = CrissCross.WPF.UI.Controls.TextBox;
#endif
using SystemPanel = System.Windows.Controls.StackPanel;
using TextBox = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.TextBox;
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks what a text box does with focus, the mouse and Enter under the focus behavior.</summary>
public sealed class TextBoxFocusBehaviorPropertyTests
{
    /// <summary>The text in the box.</summary>
    private const string Text = "1234";

    /// <summary>Verifies SelectOnMouseClick keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectOnMouseClick_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TextBoxFocusBehavior(),
            TextBoxFocusBehavior.SelectOnMouseClickProperty,
            UiValues.Flag,
            static (owner, value) => owner.SelectOnMouseClick = value,
            static owner => owner.SelectOnMouseClick)).IsTrue();

    /// <summary>Verifies ConfirmOnEnter keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConfirmOnEnter_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TextBoxFocusBehavior(),
            TextBoxFocusBehavior.ConfirmOnEnterProperty,
            UiValues.Flag,
            static (owner, value) => owner.ConfirmOnEnter = value,
            static owner => owner.ConfirmOnEnter)).IsTrue();

    /// <summary>Verifies DeselectOnFocusLoss keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DeselectOnFocusLoss_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TextBoxFocusBehavior(),
            TextBoxFocusBehavior.DeselectOnFocusLossProperty,
            UiValues.Flag,
            static (owner, value) => owner.DeselectOnFocusLoss = value,
            static owner => owner.DeselectOnFocusLoss)).IsTrue();

    /// <summary>Verifies capture and keyboard focus select the text, and focus loss clears it, as the settings ask.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusAndCapture_SelectAsSet()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (select, deselect) =>
                {
                    var box = new LibraryTextBox { Text = Text };
                    Interaction.GetBehaviors(box).Add(new TextBoxFocusBehavior { SelectOnMouseClick = select, DeselectOnFocusLoss = deselect });

                    box.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.GotMouseCaptureEvent });
                    var captured = box.SelectionLength == (select ? Text.Length : 0);
                    box.Select(0, 0);
                    box.RaiseEvent(new KeyboardFocusChangedEventArgs(Keyboard.PrimaryDevice, 0, null, box) { RoutedEvent = Keyboard.GotKeyboardFocusEvent });
                    var focused = box.SelectionLength == (select || Keyboard.IsKeyDown(Key.Tab) ? Text.Length : 0);
                    box.SelectAll();
                    box.RaiseEvent(new(UIElement.LostFocusEvent));
                    return captured && focused && box.SelectionLength == (deselect ? 0 : Text.Length);
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the behavior selects on a click only while it is attached, through any run of attaching and detaching.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnAttachedAndOnDetaching_ListenOnlyWhileAttached()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int MostSteps = 8;
            const int Runs = 50;
            Gen.Bool.Array[1, MostSteps].Sample(
                static steps =>
                {
                    var box = new LibraryTextBox { Text = Text };
                    var behavior = new TextBoxFocusBehavior { SelectOnMouseClick = true };
                    var behaviors = Interaction.GetBehaviors(box);
                    var isAttached = false;
                    foreach (var attach in steps)
                    {
                        if (attach && !isAttached)
                        {
                            behaviors.Add(behavior);
                        }
                        else if (!attach && isAttached)
                        {
                            _ = behaviors.Remove(behavior);
                        }

                        isAttached = attach;
                        box.Select(0, 0);
                        box.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.GotMouseCaptureEvent });
                        if (box.SelectionLength != (isAttached ? Text.Length : 0))
                        {
                            return false;
                        }
                    }

                    return true;
                },
                threads: 1,
                iter: Runs);
            return true;
        }
    }

    /// <summary>Verifies the first click only focuses the box, when clicks select.</summary>
    /// <param name="select">Whether clicks select.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task FirstPress_IsTakenToFocus(bool select)
    {
        var box = new LibraryTextBox { Text = Text };
        Interaction.GetBehaviors(box).Add(new TextBoxFocusBehavior { SelectOnMouseClick = select });
        var press = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = UIElement.PreviewMouseLeftButtonDownEvent };
        box.RaiseEvent(press);
        await Assert.That(press.Handled == select).IsTrue();
    }

    /// <summary>Verifies Enter moves focus off the box only when it confirms, and nothing happens once detached.</summary>
    /// <param name="confirm">Whether Enter confirms.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Enter_LeavesTheBoxWhenItConfirms(bool confirm)
    {
        await Assert.That(Holds()).IsTrue();

        bool Holds()
        {
            var box = new LibraryTextBox { Text = Text };
            var panel = new SystemPanel();
            _ = panel.Children.Add(box);
            var behavior = new TextBoxFocusBehavior { ConfirmOnEnter = confirm };
            Interaction.GetBehaviors(box).Add(behavior);
            var window = new Window { Content = panel };
            window.Show();
            try
            {
                FocusManager.SetFocusedElement(window, box);
                KeyUp(box, Key.A);
                var kept = ReferenceEquals(FocusManager.GetFocusedElement(window), box);
                KeyUp(box, Key.Enter);
                var left = !ReferenceEquals(FocusManager.GetFocusedElement(window), box);
                _ = Interaction.GetBehaviors(box).Remove(behavior);

                // A box that kept focus still shows the selection that focus made.
                box.Select(0, 0);
                box.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.GotMouseCaptureEvent });
                return kept && left == confirm && box.SelectionLength == 0;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>A text box that already has the keyboard takes a click as usual.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Click_OnAFocusedTextBox_IsNotTaken()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var box = new TextBox { Text = "text" };
            Interaction.GetBehaviors(box).Add(new TextBoxFocusBehavior { SelectOnMouseClick = true });
            var window = new Window { Content = box };
            window.Show();
            try
            {
                _ = box.Focus();
                var press = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = UIElement.PreviewMouseLeftButtonDownEvent };
                box.RaiseEvent(press);
                return box.IsKeyboardFocusWithin && !press.Handled;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Releases a key over the box.</summary>
    /// <param name="box">The box.</param>
    /// <param name="key">The key.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void KeyUp(LibraryTextBox box, Key key) =>
        box.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(box)!, 0, key) { RoutedEvent = Keyboard.KeyUpEvent });
}
