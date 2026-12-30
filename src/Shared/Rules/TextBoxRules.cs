// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>When the text box controls show their placeholder and their clear button.</summary>
internal static class TextBoxRules
{
    /// <summary>Gets whether the placeholder shows.</summary>
    /// <param name="placeholderEnabled">Whether the control may show a placeholder.</param>
    /// <param name="textLength">The length of the text.</param>
    /// <returns><see langword="true"/> when the placeholder is allowed and there is no text.</returns>
    internal static bool ShowsPlaceholder(bool placeholderEnabled, int textLength) => placeholderEnabled && textLength == 0;

    /// <summary>Gets what the clear button becomes when the text or the focus asks for it to be shown.</summary>
    /// <param name="clearButtonEnabled">Whether the control has a clear button.</param>
    /// <param name="hasFocus">Whether the control has the focus.</param>
    /// <param name="textLength">The length of the text.</param>
    /// <returns>Whether the button shows, or null to leave it as it is.</returns>
    internal static bool? RevealClearButton(bool clearButtonEnabled, bool hasFocus, int textLength) =>
        clearButtonEnabled && hasFocus ? textLength > 0 : null;

    /// <summary>Gets whether losing the focus hides the clear button.</summary>
    /// <param name="clearButtonEnabled">Whether the control has a clear button.</param>
    /// <param name="hasFocus">Whether the control has the focus.</param>
    /// <param name="isShown">Whether the button is showing.</param>
    /// <returns><see langword="true"/> when a showing button must be hidden.</returns>
    internal static bool HidesClearButton(bool clearButtonEnabled, bool hasFocus, bool isShown) =>
        clearButtonEnabled && !hasFocus && isShown;

    /// <summary>Hides a text behind one asterisk for each of its characters.</summary>
    /// <param name="value">The value whose text is hidden.</param>
    /// <returns>The mask. It is empty without text.</returns>
    internal static string Mask(object? value) => new('*', $"{value}".Length);
}
