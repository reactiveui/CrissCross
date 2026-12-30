// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.System;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a <see cref="NumberPad"/> that is open over a window.</summary>
public sealed class NumberPadTests
{
    /// <summary>The template name of the accept button.</summary>
    private const string AcceptPart = "PART_AcceptButton";

    /// <summary>A number that the pad accepts.</summary>
    private const double Typed = 42D;

    /// <summary>The number that the owner has before the pad opens.</summary>
    private const double Earlier = 3D;

    /// <summary>The largest number of the limited owner.</summary>
    private const double Limit = 10D;

    /// <summary>The key that enters <see cref="Typed"/> first.</summary>
    private const string Four = "4";

    /// <summary>The key that enters <see cref="Typed"/> last.</summary>
    private const string Two = "2";

    /// <summary>The unit of the owner.</summary>
    private const string Unit = "mm";

    /// <summary>The unit that the owner changes to.</summary>
    private const string OtherUnit = "kg";

    /// <summary>The width that the window changes to.</summary>
    private const double NarrowWidth = 700D;

    /// <summary>The parameter of the accept button.</summary>
    private const string AcceptKey = "accept";

    /// <summary>The parameter of the cancel button.</summary>
    private const string CancelKey = "cancel";

    /// <summary>The parameter of the clear button.</summary>
    private const string ClearKey = "clear";

    /// <summary>Gets the decimal separator of the culture the test runs under.</summary>
    private static string Separator => CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

    /// <summary>Opening the pad disables its owner and shows the number and the unit; disposing gives both back.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Open_DisablesTheOwnerUntilDisposed()
    {
        var seen = string.Empty;
        var owner = await Open(async (button, pad) =>
        {
            var value = TestWindow.Find<Microsoft.UI.Xaml.Controls.ContentPresenter>(pad, "PART_ValueHost");
            var unit = TestWindow.Find<Microsoft.UI.Xaml.Controls.ContentPresenter>(pad, "PART_UnitHost");
            seen = $"{button.IsEnabled} {ReferenceEquals(value?.Content, pad.Value)} {ReferenceEquals(unit?.Content, pad.Unit)} {pad.Unit.Content}";
            pad.Dispose();
            pad.Dispose();
            seen += $" {button.IsEnabled}";
            await Task.CompletedTask;
        });

        await Assert.That(seen).IsEqualTo($"False True True {Unit} True");
        await Assert.That(owner.UserChanged).IsFalse();
    }

    /// <summary>The buttons of the template edit the number, and an empty key changes nothing.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Cultures]
    public async Task TemplateButtonCommand_EditsTheNumber()
    {
        List<string> seen = [];
        _ = await Open((_, pad) =>
        {
            foreach (var key in (string?[])[Four, Two, ".", "5", "-", null, string.Empty, "-", ClearKey])
            {
                Press(pad, key);
                seen.Add(pad.Value.Text);
            }

            return Task.CompletedTask;
        });

        await Assert.That(string.Join(" ", seen)).IsEqualTo(
            $"4 42 42{Separator} 42{Separator}5 -42{Separator}5 -42{Separator}5 -42{Separator}5 42{Separator}5 ");
    }

    /// <summary>Accept gives the number to the value of the owner, or only to the edited value.</summary>
    /// <param name="separate">Whether the owner keeps a separate edited value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Accept_GivesTheNumberToTheOwner(bool separate)
    {
        var owner = await Open(
            (button, pad) =>
            {
                button.UseSeperateEditValue = separate;
                Press(pad, Four);
                Press(pad, Two);
                Press(pad, AcceptKey);
                return Task.CompletedTask;
            });

        await Assert.That(owner.UserChanged).IsTrue();
        await Assert.That(owner.EditedValue).IsEqualTo(Typed);
        await Assert.That(owner.Value).IsEqualTo(separate ? Earlier : Typed);
        await Assert.That(owner.IsEnabled).IsTrue();
    }

    /// <summary>A number outside the limits, or no number, leaves the pad open and the accept button off.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Accept_WithoutAnAcceptedNumber_KeepsThePadOpen()
    {
        var seen = string.Empty;
        _ = await Open((button, pad) =>
        {
            button.Maximum = Limit;
            var accept = TestWindow.Find<Microsoft.UI.Xaml.Controls.Control>(pad, AcceptPart)!;
            Press(pad, Four);
            Press(pad, Two);
            Press(pad, AcceptKey);
            seen = $"{accept.IsEnabled} {button.UserChanged} {button.IsEnabled}";
            Press(pad, ClearKey);
            Press(pad, AcceptKey);
            seen += $" {accept.IsEnabled} {button.UserChanged} {button.IsEnabled}";
            Press(pad, Two);
            seen += $" {accept.IsEnabled}";
            return Task.CompletedTask;
        });

        await Assert.That(seen).IsEqualTo("False False False False False False True");
    }

    /// <summary>Cancel closes the pad and leaves the owner as it was.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Cancel_ClosesWithoutAChange()
    {
        var owner = await Open(static (_, pad) =>
        {
            Press(pad, Four);
            Press(pad, CancelKey);
            return Task.CompletedTask;
        });

        await Assert.That(owner.UserChanged).IsFalse();
        await Assert.That(owner.Value).IsEqualTo(Earlier);
        await Assert.That(owner.IsEnabled).IsTrue();
    }

    /// <summary>Text typed in the input is the number that accept gives.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Value_TextTyped_IsTheNumber()
    {
        var owner = await Open(async (button, pad) =>
        {
            // The accept button is off without a number, so it turns on when the pad has read the typed text.
            var accept = TestWindow.Find<Microsoft.UI.Xaml.Controls.Control>(pad, AcceptPart)!;
            Press(pad, ClearKey);
            pad.Value.Text = Four + Two;
            _ = await TestWindow.WaitUntil(() => accept.IsEnabled);
            Press(pad, AcceptKey);
        });

        await Assert.That(owner.EditedValue).IsEqualTo(Typed);
    }

    /// <summary>The mask follows the setting, whether it is set before or after the pad shows.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task HideMask_HidesTheMask()
    {
        var seen = string.Empty;
        _ = await Open((_, pad) =>
        {
            var mask = TestWindow.Find<FrameworkElement>(pad, "PART_Mask")!;
            seen = $"{mask.Visibility}";
            pad.HideMask = true;
            seen += $" {mask.Visibility}";
            pad.HideMask = false;
            seen += $" {mask.Visibility}";
            pad.MaskColor = new SolidColorBrush(Microsoft.UI.Colors.Red);
            seen += $" {pad.MaskColor is SolidColorBrush}";
            return Task.CompletedTask;
        });

        await Assert.That(seen).IsEqualTo("Visible Collapsed Visible True");
    }

    /// <summary>A pad that its button opened reads a new unit from the button, and takes its mask settings.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ShowKeypad_ThePadFollowsItsButton()
    {
        var seen = string.Empty;
        var button = Button();
        await TestWindow.Show(
            button,
            async () =>
            {
                ((ICommand)button.ShowKeypad).Execute(null);
                var popups = VisualTreeHelper.GetOpenPopupsForXamlRoot(button.XamlRoot);
                var pad = (NumberPad)popups[0].Child;
                await TestWindow.WaitUntil(() => pad.IsLoaded);
                button.Units = OtherUnit;
                seen = $"{pad.Unit.Content} {button.IsEnabled}";
                button.DisposeKeypad();
                seen += $" {button.IsEnabled}";
            });

        await Assert.That(seen).IsEqualTo($"{OtherUnit} False True");
    }

    /// <summary>A pad that its button opened reads the limits of the button again when they change.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ShowKeypad_ThePadReadsNewLimits()
    {
        var seen = string.Empty;
        var button = Button();
        await TestWindow.Show(
            button,
            async () =>
            {
                ((ICommand)button.ShowKeypad).Execute(null);
                var pad = (NumberPad)VisualTreeHelper.GetOpenPopupsForXamlRoot(button.XamlRoot)[0].Child;
                _ = await TestWindow.WaitUntil(() => TestWindow.Find<Microsoft.UI.Xaml.Controls.Control>(pad, AcceptPart) is not null);
                var accept = TestWindow.Find<Microsoft.UI.Xaml.Controls.Control>(pad, AcceptPart)!;
                Press(pad, ClearKey);
                Press(pad, Four);
                Press(pad, Two);
                var before = accept.IsEnabled;
                button.Maximum = Limit;
                var limited = accept.IsEnabled;
                button.Maximum = null;
                seen = $"{before} {limited} {accept.IsEnabled}";
                button.DisposeKeypad();
            });

        await Assert.That(seen).IsEqualTo("True False True");
    }

    /// <summary>The pad covers a window again after the window changes its size.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Open_FollowsTheSizeOfTheWindow()
    {
        var followed = false;
        var themed = string.Empty;
        var button = Button();
        var window = OpenedWindows.Track(new Controls.Window { Content = button });
        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        button.Loaded += (_, _) => _ = loaded.TrySetResult();
        window.Activate();
        try
        {
            await loaded.Task;
            using var pad = new NumberPad(button);
            await TestWindow.WaitUntil(() => pad.IsLoaded);
            var before = pad.Width;
            window.Width = NarrowWidth;
            followed = await TestWindow.WaitUntil(() =>
                !DoubleComparison.AreClose(pad.Width, before) && DoubleComparison.AreClose(pad.Width, button.XamlRoot.Size.Width));
            List<bool?> set = [];
            foreach (var use in (bool?[])[true, false, null])
            {
                pad.UseCrissCrossThemeManager = use;
                set.Add(pad.UseCrissCrossThemeManager);
            }

            themed = string.Join(";", set);
        }
        finally
        {
            window.Close();
        }

        await Assert.That(followed).IsTrue();
        await Assert.That(themed).IsEqualTo("True;False;");
    }

    /// <summary>A button that no window shows gets a pad that opens nothing, and cancel still releases it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Constructor_OwnerOutsideAWindow_OpensNothing()
    {
        var seen = string.Empty;
        var button = Button();
        var pad = new NumberPad(button);
        pad.UseCrissCrossThemeManager = true;
        pad.HideMask = true;
        seen = $"{button.IsEnabled} {pad.XamlRoot is null}";
        Press(pad, CancelKey);
        seen += $" {button.IsEnabled}";
        _ = Task.CompletedTask;

        await Assert.That(seen).IsEqualTo("False True True");
    }

    /// <summary>A derived pad handles a tagged button, ignores another sender, and can dispose as a finalizer would.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Cultures]
    public async Task ProtectedMembers_HandleTaggedSenders()
    {
        var seen = string.Empty;
        var button = Button();
        var pad = new DerivedPad(button);
        pad.Press(new Microsoft.UI.Xaml.Controls.Button { Tag = Four });
        pad.Press(new Microsoft.UI.Xaml.Controls.Button());
        pad.Press(Two);
        seen = pad.Value.Text;
        pad.DisposeUnmanagedOnly();
        seen += $" {button.IsEnabled}";
        pad.Dispose();
        seen += $" {button.IsEnabled}";
        _ = Task.CompletedTask;

        await Assert.That(seen).IsEqualTo($"{Four} False False");
    }

    /// <summary>Enter accepts and escape cancels; the other keys enter text only while the input has no focus.</summary>
    /// <param name="key">The key.</param>
    /// <param name="focused">Whether the input has the focus.</param>
    /// <param name="expected">What the pad does.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(VirtualKey.Enter, true, AcceptKey)]
    [Arguments(VirtualKey.Enter, false, AcceptKey)]
    [Arguments(VirtualKey.Escape, true, CancelKey)]
    [Arguments(VirtualKey.Number7, false, "7")]
    [Arguments(VirtualKey.Number7, true, null)]
    [Arguments(VirtualKey.A, false, null)]
    public async Task GetKeyCommand_FollowsTheFocus(VirtualKey key, bool focused, string? expected) =>
        await Assert.That(NumberPad.GetKeyCommand(key, focused)).IsEqualTo(expected);

    /// <summary>A position is on the keys up to and including their edges.</summary>
    /// <param name="x">The horizontal position.</param>
    /// <param name="y">The vertical position.</param>
    /// <param name="expected">Whether the position is on the keys.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, 0D, true)]
    [Arguments(10D, 5D, true)]
    [Arguments(-1D, 1D, false)]
    [Arguments(11D, 1D, false)]
    [Arguments(1D, -1D, false)]
    [Arguments(1D, 6D, false)]
    public async Task IsWithin_IncludesTheEdges(double x, double y, bool expected)
    {
        const double Width = 10D;
        const double Height = 5D;

        await Assert.That(NumberPad.IsWithin(new(x, y), Width, Height)).IsEqualTo(expected);
    }

    /// <summary>The pad uses the keys it understands and a press on or beside its keys.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Cultures]
    public async Task KeysAndPresses_AreUsedByAShownPad()
    {
        var seen = string.Empty;
        _ = await Open((button, pad) =>
        {
            var letter = NumberPad.HandleKeyDown(pad, VirtualKey.A);
            var keys = TestWindow.Find<FrameworkElement>(pad, "PART_Pad")!;
            var inside = NumberPad.HandlePress(pad, static _ => new(1D, 1D));
            var open = !button.IsEnabled;
            var beside = NumberPad.HandlePress(pad, _ => new(-1D, keys.ActualHeight));
            var cancelled = button.IsEnabled;
            var escape = NumberPad.HandleKeyDown(pad, VirtualKey.Escape);
            seen = $"{letter} {inside} {open} {beside} {cancelled} {escape}";
            return Task.CompletedTask;
        });

        await Assert.That(seen).IsEqualTo("False True True True True True");
    }

    /// <summary>A pad without a template has no keys to press beside.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task HandlePress_WithoutKeys_IsNotUsed()
    {
        using var pad = new NumberPad(Button());
        var seen = NumberPad.HandlePress(pad, static _ => default);

        await Assert.That(seen).IsFalse();
    }

    /// <summary>Makes the button that owns a pad.</summary>
    /// <returns>The button.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static NumericPushButton Button() => new() { Value = Earlier, Units = Unit };

    /// <summary>Runs a button of the pad.</summary>
    /// <param name="pad">The pad.</param>
    /// <param name="key">The parameter of the button.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void Press(NumberPad pad, string? key) => ((ICommand)pad.TemplateButtonCommand).Execute(key);

    /// <summary>Shows a button, opens a pad over it and runs the steps of a test.</summary>
    /// <param name="steps">The steps.</param>
    /// <returns>The button, for checks after its window has closed.</returns>
    private static async Task<OwnerValues> Open(Func<NumericPushButton, NumberPad, Task> steps)
    {
        OwnerValues result = default;
        var button = Button();
        await TestWindow.Show(
            button,
            async () =>
            {
                using var pad = new NumberPad(button);
                await TestWindow.WaitUntil(() => pad.IsLoaded);

                // The button forgets that the user made a change once it has told its handlers.
                var told = false;
                button.ValueChanged += (_, args) => told |= args.UserChanged;
                await steps(button, pad);
                result = new(told || button.UserChanged, button.EditedValue, button.Value, button.IsEnabled);
            });
        return result;
    }

    /// <summary>What a button held before its window closed.</summary>
    /// <param name="UserChanged">Whether the user entered the value.</param>
    /// <param name="EditedValue">The number entered last.</param>
    /// <param name="Value">The value.</param>
    /// <param name="IsEnabled">Whether the button was enabled.</param>
    private readonly record struct OwnerValues(bool UserChanged, double EditedValue, double Value, bool IsEnabled);

    /// <summary>A pad that makes the protected members callable.</summary>
    private sealed class DerivedPad : NumberPad
    {
        /// <summary>Initializes a new instance of the <see cref="DerivedPad"/> class.</summary>
        /// <param name="owner">The button that owns the pad.</param>
        internal DerivedPad(INumberPadButton owner)
            : base(owner)
        {
        }

        /// <summary>Calls the handler of a pressed button.</summary>
        /// <param name="sender">The sender.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Press(object sender) => DigitPress(sender, new());

        /// <summary>Disposes as a finalizer would.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void DisposeUnmanagedOnly() => Dispose(false);
    }
}
