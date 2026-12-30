// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using TextBox = CrissCross.Reactive.WinUI.UI.Controls.TextBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using TextBox = CrissCross.WinUI.UI.Controls.TextBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>TextBox</c>.</summary>
public sealed partial class TextBoxPropertyTests
{
    /// <summary>The boxes shown and focused.</summary>
    private const int FocusedBoxes = 3;

    /// <summary>The placeholder shows only for an empty box that enables it, and the clear button empties the box.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetPlaceholderTextVisibilityAndOnTextChangedAndOnPlaceholderEnabledChangedAndOnTemplateButtonClickAndOnClearButtonClick_FollowTheText() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeText(),
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 0, 4], Gen.Bool, Drawn.Of),
            static (box, input) =>
            {
                var (text, enabled) = input;
                box.PlaceholderEnabled = enabled;
                box.Text = text;
                box.Place();
                var shown = box.CurrentPlaceholderEnabled == (enabled && text.Length == 0);
                box.Press();
                return shown && box.Text.Length == 0;
            })).IsTrue();

    /// <summary>The clear button shows only while the box has the focus and holds text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RevealClearButtonAndHideClearButton_FollowTheFocus() =>
        await Assert.That(await UiProperty.EachAsync(
            Gen.String[Gen.Char.AlphaNumeric, 0, 4],
            FocusedBoxes,
            static async text =>
            {
                var box = new ProbeText { Text = text };
                var other = new Microsoft.UI.Xaml.Controls.Button();
                var panel = new Microsoft.UI.Xaml.Controls.StackPanel();
                panel.Children.Add(box);
                panel.Children.Add(other);
                var revealed = false;
                var hidden = false;
                await TestWindow.Show(panel, async () =>
                {
                    _ = box.Focus(Microsoft.UI.Xaml.FocusState.Programmatic);
                    _ = await TestWindow.WaitUntil(() => box.FocusState != Microsoft.UI.Xaml.FocusState.Unfocused);
                    box.Reveal();
                    revealed = box.ShowClearButton == text.Length > 0;
                    _ = other.Focus(Microsoft.UI.Xaml.FocusState.Programmatic);
                    _ = await TestWindow.WaitUntil(() => box.FocusState == Microsoft.UI.Xaml.FocusState.Unfocused);
                    box.Hide();
                    hidden = !box.ShowClearButton;
                });
                return revealed && hidden;
            })).IsTrue();

    /// <summary>Exposes the protected members.</summary>
    private sealed class ProbeText : TextBox
    {
        /// <summary>Updates the placeholder.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Place() => SetPlaceholderTextVisibility();

        /// <summary>Presses a template button.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Press() => OnTemplateButtonClick("clear");

        /// <summary>Reveals the clear button.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Reveal() => RevealClearButton();

        /// <summary>Hides the clear button.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Hide() => HideClearButton();
    }
}
