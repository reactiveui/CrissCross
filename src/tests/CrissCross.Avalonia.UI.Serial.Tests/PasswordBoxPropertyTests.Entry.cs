// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Input;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Library = CrissCross.Reactive.Avalonia.UI.Controls.PasswordBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Library = CrissCross.Avalonia.UI.Controls.PasswordBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>PasswordBox</c>.</summary>
public sealed partial class PasswordBoxPropertyTests
{
    /// <summary>The longest text typed.</summary>
    private const int MostLetters = 4;

    /// <summary>Checks the placeholder and clear button follow the text and the focus, and the buttons empty the box.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnTextChangedAndOnGotFocusAndOnLostFocus_DriveThePlaceholderAndClearButton() =>
        await Assert.That(static () => Gen.Select(Gen.String[Gen.Char['a', 'f'], 0, MostLetters], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            EntryFollows,
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks each protected step directly.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task SetPlaceholderTextVisibilityAndRevealClearButtonAndHideClearButton_MatchTheState() =>
        await Assert.That(static () => Gen.Select(Gen.String[Gen.Char['a', 'f'], 0, MostLetters], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            EntrySteps,
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Types into a focused box, leaves it and presses its buttons.</summary>
    /// <param name="typed">The text.</param>
    /// <param name="placeholder">Whether a placeholder is wanted.</param>
    /// <param name="clear">Whether a clear button is wanted.</param>
    /// <returns><see langword="true"/> when the box follows.</returns>
    private static bool EntryFollows(string typed, bool placeholder, bool clear)
    {
        EntryBox box = new() { PlaceholderEnabled = placeholder, ClearButtonEnabled = clear };
        Button other = new();
        StackPanel panel = new();
        panel.Children.Add(box);
        panel.Children.Add(other);
        using ControlHost host = new(panel);
        box.Text = typed;
        var focused = box.Focus();
        var shown = Every.One(box.CurrentPlaceholderEnabled == (placeholder && typed.Length == 0), box.ShowClearButton == (clear && typed.Length > 0), box.Password == (box.Text ?? string.Empty));
        var left = other.Focus() && (!clear || !box.ShowClearButton);
        box.PressClear();
        var cleared = string.IsNullOrEmpty(box.Text);
        box.Text = typed;
        box.PressTemplate();
        return Every.One(focused, shown, left, cleared, string.IsNullOrEmpty(box.Text), placeholder || box.Placeholders > 0);
    }

    /// <summary>Calls the protected steps of a box which is not focused.</summary>
    /// <param name="typed">The text.</param>
    /// <param name="placeholder">Whether a placeholder is wanted.</param>
    /// <param name="clear">Whether a clear button is wanted.</param>
    /// <returns><see langword="true"/> when the steps agree with the state.</returns>
    private static bool EntrySteps(string typed, bool placeholder, bool clear)
    {
        EntryBox box = new() { Text = typed, PlaceholderEnabled = placeholder, ClearButtonEnabled = clear };
        box.Refresh();
        return box.CurrentPlaceholderEnabled == (placeholder && typed.Length == 0) && !box.ShowClearButton;
    }

    /// <summary>A box which shows its protected members.</summary>
    [System.Diagnostics.DebuggerDisplay("EntryBox: {Text}")]
    private sealed class EntryBox : Library
    {
        /// <summary>Gets how often the placeholder setting changed.</summary>
        internal int Placeholders { get; private set; }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(Library);

        /// <summary>Presses the clear button.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void PressClear() => OnClearButtonClick();

        /// <summary>Presses a button of the template.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void PressTemplate() => OnTemplateButtonClick(null);

        /// <summary>Runs each step that keeps the box up to date.</summary>
        internal void Refresh()
        {
            SetPlaceholderTextVisibility();
            RevealClearButton();
            HideClearButton();
        }

        /// <inheritdoc/>
        protected override void OnPlaceholderEnabledChanged()
        {
            Placeholders++;
            base.OnPlaceholderEnabledChanged();
        }
    }
}
