// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The behaviour that the text inputs share.</summary>
internal static class TextInputs
{
    /// <summary>Shows the placeholder when it is used and the input is empty.</summary>
    /// <param name="input">The text input.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void UpdatePlaceholderText(ITextInputHost input) =>
        input.SetCurrentPlaceholderEnabled(TextBoxRules.ShowsPlaceholder(input.PlaceholderEnabled, input.Text.Length));

    /// <summary>Shows the clear button of a focused input that has text.</summary>
    /// <param name="input">The text input.</param>
    internal static void RevealClearButton(ITextInputHost input)
    {
        if (TextBoxRules.RevealClearButton(input.ClearButtonEnabled, input.HasFocus, input.Text.Length) is not { } shown)
        {
            return;
        }

        input.SetShowClearButton(shown);
    }

    /// <summary>Hides the clear button of an input that lost focus.</summary>
    /// <param name="input">The text input.</param>
    internal static void HideClearButton(ITextInputHost input)
    {
        if (!TextBoxRules.HidesClearButton(input.ClearButtonEnabled, input.HasFocus, input.ShowClearButton))
        {
            return;
        }

        input.SetShowClearButton(false);
    }

    /// <summary>Removes the text of an input.</summary>
    /// <param name="input">The text input.</param>
    internal static void Clear(ITextInputHost input)
    {
        if (input.Text.Length == 0)
        {
            return;
        }

        input.Text = string.Empty;
    }

    /// <summary>Puts the caret at the end of the text when the focus did not come from a pointer.</summary>
    /// <param name="box">The box that received focus.</param>
    internal static void MoveCaretOnFocus(Microsoft.UI.Xaml.Controls.TextBox box)
    {
        // A click already puts the caret at the pointer.
        if (box.FocusState == FocusState.Pointer)
        {
            return;
        }

        box.SelectionStart = box.Text.Length;
    }

    /// <summary>Gets a value indicating whether the clear button can be seen.</summary>
    /// <param name="requested">Whether the input asks for the button.</param>
    /// <param name="clearButtonEnabled">Whether the button is used.</param>
    /// <param name="isReadOnly">Whether the text is read only.</param>
    /// <param name="isEnabled">Whether the input is enabled.</param>
    /// <returns>True when the button can be seen.</returns>
    internal static bool IsClearButtonVisible(bool requested, bool clearButtonEnabled, bool isReadOnly, bool isEnabled) =>
        requested && clearButtonEnabled && !isReadOnly && isEnabled;

    /// <summary>Goes to the visual state of the clear button.</summary>
    /// <param name="control">The control whose state changes.</param>
    /// <param name="visible">Whether the button can be seen.</param>
    internal static void GoToClearButtonState(Control control, bool visible) => _ = VisualStateManager.GoToState(
        control,
        visible ? TextBox.ClearButtonVisibleState : TextBox.ClearButtonCollapsedState,
        false);

    /// <summary>Goes to the visual state of the placeholder.</summary>
    /// <param name="control">The control whose state changes.</param>
    /// <param name="visible">Whether the placeholder is shown.</param>
    internal static void GoToPlaceholderState(Control control, bool visible) => _ = VisualStateManager.GoToState(
        control,
        visible ? TextBox.PlaceholderVisibleState : TextBox.PlaceholderCollapsedState,
        false);
}
