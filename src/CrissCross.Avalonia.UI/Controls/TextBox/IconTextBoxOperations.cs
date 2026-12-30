// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The placeholder and clear button behaviour shared by the icon text boxes.</summary>
internal static class IconTextBoxOperations
{
    /// <summary>Shows or hides the placeholder to match the text.</summary>
    /// <param name="box">The text box.</param>
    internal static void SetPlaceholderVisibility(global::Avalonia.Controls.TextBox box) =>
        _ = box.SetValue(
            TextBox.CurrentPlaceholderEnabledProperty,
            TextBoxRules.ShowsPlaceholder(box.GetValue(TextBox.PlaceholderEnabledProperty), Length(box)));

    /// <summary>Shows the clear button of a focused box that has text.</summary>
    /// <param name="box">The text box.</param>
    internal static void RevealClearButton(global::Avalonia.Controls.TextBox box)
    {
        if (TextBoxRules.RevealClearButton(
                box.GetValue(TextBox.ClearButtonEnabledProperty),
                box.IsFocused,
                Length(box)) is not { } shown)
        {
            return;
        }

        _ = box.SetValue(TextBox.ShowClearButtonProperty, shown);
    }

    /// <summary>Hides the clear button of a box that lost the focus.</summary>
    /// <param name="box">The text box.</param>
    internal static void HideClearButton(global::Avalonia.Controls.TextBox box)
    {
        if (!TextBoxRules.HidesClearButton(
                box.GetValue(TextBox.ClearButtonEnabledProperty),
                box.IsFocused,
                box.GetValue(TextBox.ShowClearButtonProperty)))
        {
            return;
        }

        _ = box.SetValue(TextBox.ShowClearButtonProperty, false);
    }

    /// <summary>Empties the box.</summary>
    /// <param name="box">The text box.</param>
    internal static void Clear(global::Avalonia.Controls.TextBox box)
    {
        if (Length(box) == 0)
        {
            return;
        }

        box.Text = string.Empty;
    }

    /// <summary>Puts the caret after the text of a box that got the focus, and reveals its clear button.</summary>
    /// <param name="box">The text box.</param>
    internal static void MoveCaretToEnd(global::Avalonia.Controls.TextBox box) => box.CaretIndex = Length(box);

    /// <summary>Gets the length of the text of a box.</summary>
    /// <param name="box">The text box.</param>
    /// <returns>The length, or zero when there is no text.</returns>
    private static int Length(global::Avalonia.Controls.TextBox box) => box.Text?.Length ?? 0;
}
