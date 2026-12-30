// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using static CrissCross.Reactive.WPF.UI.Tests.NumberPadPropertyTests;
using SystemCanvas = System.Windows.Controls.Canvas;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using static CrissCross.WPF.UI.Tests.NumberPadPropertyTests;
using SystemCanvas = System.Windows.Controls.Canvas;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the keys, buttons and placement of the keypad window.</summary>
public sealed partial class NumberPadPropertyTests
{
    /// <summary>The longest a keypad may take to hand back its button.</summary>
    private const int ReleaseSeconds = 10;

    /// <summary>The width of the window the button sits in.</summary>
    private const double HostWidth = 1000D;

    /// <summary>The height of the window the button sits in.</summary>
    private const double HostHeight = 700D;

    /// <summary>A distance far outside any screen.</summary>
    private const double FarAway = 100_000D;

    /// <summary>Verifies the digit, sign and separator keys edit the number, except while the text box has focus.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PreviewKeys_EditTheNumber()
    {
        using var pad = new NumberPad(new KeypadButtonOwner());
        SendKey(pad, Key.D4);
        SendKey(pad, Key.NumPad2);
        const double Whole = 42D;
        const double Fraction = 42.5D;
        var typed = Is(pad, Whole);
        SendKey(pad, Key.OemPeriod);
        SendKey(pad, Key.D5);
        var fraction = Is(pad, Fraction);
        SendKey(pad, Key.OemMinus);
        var negative = Is(pad, -Fraction);
        SendKey(pad, Key.Decimal);
        SendKey(pad, Key.A);
        pad.Value.RaiseEvent(new(UIElement.GotFocusEvent));
        var before = pad.Value.Value;
        SendKey(pad, Key.D7);
        var ignored = Equals(before, pad.Value.Value);
        pad.Value.RaiseEvent(new(UIElement.LostFocusEvent));
        await Assert.That(typed && fraction && negative && ignored).IsTrue();
    }

    /// <summary>Verifies accepting hands the number to the button, to one value or both.</summary>
    /// <param name="key">The accepting key.</param>
    /// <param name="separate">Whether the button keeps a separate edited value.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(Key.Enter, false)]
    [Arguments(Key.Return, true)]
    public async Task Accept_GivesTheNumberToTheButton(Key key, bool separate)
    {
        const double Typed = 7D;
        var owner = new KeypadButtonOwner { UseSeperateEditValue = separate };
        using var pad = new NumberPad(owner);
        SendKey(pad, Key.D7);
        SendKey(pad, key);
        await Released(owner);
        await Assert.That(owner.UserChanged
            && DoubleComparison.AreClose(owner.EditedValue, Typed)
            && DoubleComparison.AreClose(owner.Value, separate ? 0D : Typed)
            && owner.Disposals == 1
            && pad.Visibility == Visibility.Collapsed).IsTrue();
    }

    /// <summary>Verifies a number outside the limits is not accepted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Accept_OutsideTheLimits_KeepsTheKeypadOpen()
    {
        var owner = new KeypadButtonOwner { Maximum = 1D };
        using var pad = new NumberPad(owner);
        SendKey(pad, Key.D9);
        Click(pad.Accept);
        await Assert.That(owner.Disposals == 0 && !owner.IsEnabled).IsTrue();
    }

    /// <summary>Verifies accepting with no number only closes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Accept_WithoutANumber_OnlyCloses()
    {
        var owner = new KeypadButtonOwner();
        using var pad = new NumberPad(owner);
        pad.Value.Value = null;
        SendKey(pad, Key.Enter);
        await Released(owner);
        await Assert.That(!owner.UserChanged && owner.Disposals == 0).IsTrue();
    }

    /// <summary>Verifies escape and the cancel button close without changing the button.</summary>
    /// <param name="byKey">Whether escape is used rather than the button.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Cancel_ClosesWithoutChanges(bool byKey)
    {
        var owner = new KeypadButtonOwner();
        using var pad = new NumberPad(owner);
        SendKey(pad, Key.D3);
        if (byKey)
        {
            SendKey(pad, Key.Escape);
        }
        else
        {
            Click(pad.CancelBtn);
        }

        await Released(owner);
        await Assert.That(!owner.UserChanged && DoubleComparison.AreClose(owner.Value, 0D) && owner.Disposals == 1).IsTrue();
    }

    /// <summary>Verifies the clear button empties the number.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Clear_EmptiesTheNumber()
    {
        using var pad = new NumberPad(new KeypadButtonOwner());
        SendKey(pad, Key.D3);
        Click(pad.ClearBtn);
        await Assert.That(pad.Value.Value is not { } value || double.IsNaN(value)).IsTrue();
    }

    /// <summary>Verifies a press inside the keys is ignored and one outside them closes the keypad.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressOutsideTheKeys_Closes()
    {
        var owner = new KeypadButtonOwner();
        using var pad = new NumberPad(owner);
        pad.WGrid.Margin = new(-FarAway, -FarAway, 0, 0);
        pad.WGrid.Width = FarAway + FarAway;
        pad.WGrid.Height = FarAway + FarAway;
        Press(pad);
        var stayed = owner.Disposals == 0 && !owner.IsEnabled;
        pad.WGrid.Margin = new(FarAway, FarAway, 0, 0);
        Press(pad);
        await Released(owner);
        await Assert.That(stayed && owner.Disposals == 1).IsTrue();
    }

    /// <summary>Verifies the keys are placed beside the button, and kept inside the window.</summary>
    /// <param name="left">Where the button sits in its window.</param>
    /// <param name="state">The state of that window.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(50D, WindowState.Normal)]
    [Arguments(900D, WindowState.Normal)]
    [Arguments(3000D, WindowState.Normal)]
    [Arguments(50D, WindowState.Maximized)]
    public async Task Placement_FollowsTheButton(double left, WindowState state)
    {
        await Assert.That(Holds()).IsTrue();

        bool Holds()
        {
            const double Top = 300D;
            const double ButtonWidth = 80D;
            const double Gap = 10D;
            var owner = new KeypadButtonOwner { Width = ButtonWidth };
            var canvas = new SystemCanvas();
            _ = canvas.Children.Add(owner);
            SystemCanvas.SetLeft(owner, left);
            SystemCanvas.SetTop(owner, Top);
            var host = new System.Windows.Window { Content = canvas, Width = HostWidth, Height = HostHeight, Left = 0, Top = 0 };
            host.Show();
            try
            {
                host.WindowState = state;
                host.UpdateLayout();
                using var pad = new NumberPad(owner);
                var buttonLeft = owner.TransformToAncestor(host).Transform(default).X;
                var right = buttonLeft + ButtonWidth + Gap;
                var expected = right + pad.WGrid.Width > host.ActualWidth - Gap ? buttonLeft - pad.WGrid.Width : right;
                expected = expected > host.ActualWidth - Gap ? host.ActualWidth - pad.WGrid.Width - Gap : expected;
                return pad.WindowStartupLocation == WindowStartupLocation.Manual
                    && DoubleComparison.AreClose(pad.Width, host.ActualWidth)
                    && DoubleComparison.AreClose(pad.WGrid.Margin.Left, expected);
            }
            finally
            {
                host.Close();
            }
        }
    }

    /// <summary>Verifies the keys clear a button that a view box draws larger than its size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Placement_OfAScaledButton_ClearsWhatIsDrawn()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const double ButtonWidth = 80D;
            const double ButtonHeight = 30D;
            const double Gap = 10D;
            const double Scale = 2D;
            var owner = new KeypadButtonOwner { Width = ButtonWidth, Height = ButtonHeight };
            var box = new System.Windows.Controls.Viewbox { Child = owner, Width = ButtonWidth * Scale, Height = ButtonHeight * Scale };
            var canvas = new SystemCanvas();
            _ = canvas.Children.Add(box);
            var host = new System.Windows.Window { Content = canvas, Width = HostWidth, Height = HostHeight, Left = 0, Top = 0 };
            host.Show();
            try
            {
                host.UpdateLayout();
                using var pad = new NumberPad(owner);
                var buttonLeft = owner.TransformToAncestor(host).Transform(default).X;
                return DoubleComparison.AreClose(pad.WGrid.Margin.Left, buttonLeft + (ButtonWidth * Scale) + Gap);
            }
            finally
            {
                host.Close();
            }
        }
    }

    /// <summary>Verifies an owner that is an element keeps its binding on <see cref="UIElement.IsEnabled"/>.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClosingAKeypad_LeavesABindingOfItsOwner()
    {
        Drawn<bool, bool, bool> seen = default;
        System.Windows.Controls.CheckBox source = new() { IsChecked = true };
        KeypadButtonOwner owner = new();
        _ = System.Windows.Data.BindingOperations.SetBinding(
            owner,
            UIElement.IsEnabledProperty,
            new System.Windows.Data.Binding(nameof(source.IsChecked)) { Source = source });
        NumberPad pad = new(owner);
        var held = !owner.IsEnabled;
        SendKey(pad, Key.Escape);
        await Released(owner);
        var bound = System.Windows.Data.BindingOperations.IsDataBound(owner, UIElement.IsEnabledProperty);
        source.IsChecked = false;
        seen = Drawn.Of(held, bound, !owner.IsEnabled);

        await Assert.That(seen).IsEqualTo(Drawn.Of(true, true, true));
    }

    /// <summary>Verifies an owner that is not an element is left as it was before the keypad opened.</summary>
    /// <param name="enabled">Whether the owner was enabled.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task ClosingAKeypad_GivesAPlainOwnerBackItsState(bool enabled)
    {
        Drawn<bool, bool> seen = default;
        KeypadOwner owner = new() { IsEnabled = enabled };
        NumberPad pad = new(owner);
        var held = !owner.IsEnabled;

        // The keypad gives the owner back after two short delays, by assigning what the owner had.
        var givenBack = owner.NextAssignment();
        SendKey(pad, Key.Escape);
        var arrived = await UiWait.Within(givenBack);
        seen = Drawn.Of(held, owner.IsEnabled);

        await Assert.That(arrived).IsTrue();
        await Assert.That(seen).IsEqualTo(Drawn.Of(true, enabled));
    }

    /// <summary>Verifies cancelling a keypad that was made for a number button gives the button back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CancellingAKeypad_ReleasesItsNumberButton()
    {
        Drawn<bool, bool> seen = default;
        NumericPushButton owner = new();
        TaskCompletionSource<bool> released = new(TaskCreationOptions.RunContinuationsAsynchronously);
        owner.IsEnabledChanged += (_, args) => _ = args.NewValue is true && released.TrySetResult(true);
        NumberPad pad = new(owner);
        var held = !owner.IsEnabled;
        SendKey(pad, Key.Escape);
        seen = Drawn.Of(held, await UiWait.Within(released.Task));
        owner.Dispose();

        await Assert.That(seen).IsEqualTo(Drawn.Of(true, true));
    }

    /// <summary>Sends a key to the keypad.</summary>
    /// <param name="pad">The keypad.</param>
    /// <param name="key">The key.</param>
    private static void SendKey(NumberPad pad, Key key)
    {
        // Key arguments need a source, and a keypad that is not shown has none of its own.
        using var source = new System.Windows.Interop.HwndSource(new System.Windows.Interop.HwndSourceParameters(nameof(SendKey)));
        pad.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, key) { RoutedEvent = Keyboard.PreviewKeyDownEvent });
    }

    /// <summary>Clicks a button of the keypad.</summary>
    /// <param name="button">The button.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Click(System.Windows.Controls.Button button) => button.RaiseEvent(new(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));

    /// <summary>Presses the left mouse button on the keypad.</summary>
    /// <param name="pad">The keypad.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Press(NumberPad pad) =>
        pad.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = UIElement.MouseLeftButtonDownEvent });

    /// <summary>Waits for the keypad to hand back its button.</summary>
    /// <param name="owner">The button.</param>
    /// <returns>A task that ends when it does.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Task Released(KeypadButtonOwner owner) => owner.Released.WaitAsync(TimeSpan.FromSeconds(ReleaseSeconds));
}
