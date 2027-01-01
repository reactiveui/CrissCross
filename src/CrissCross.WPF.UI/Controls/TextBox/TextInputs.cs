// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using CrissCross.ControlRules;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The behavior the text boxes share.</summary>
internal static class TextInputs
{
    /// <summary>The metadata of the icon.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata IconMetadata() => new(null, null, IconElements.Coerce);

    /// <summary>The metadata of the placeholder switch.</summary>
    /// <returns>New metadata.</returns>
    internal static PropertyMetadata PlaceholderEnabledMetadata() => new(true, OnPlaceholderEnabledChanged);

    /// <summary>Shows the placeholder while the box is empty.</summary>
    /// <param name="box">The box.</param>
    internal static void UpdatePlaceholder(ITextInputHost box)
    {
        var shows = TextBoxRules.ShowsPlaceholder(box.PlaceholderEnabled, box.Text.Length);
        if (shows == box.CurrentPlaceholderEnabled)
        {
            return;
        }

        box.SetCurrentValue(TextBox.CurrentPlaceholderEnabledProperty, shows);
    }

    /// <summary>Shows the clear button while the box has the keyboard and some text.</summary>
    /// <param name="box">The box.</param>
    internal static void RevealClearButton(ITextInputHost box)
    {
        if (TextBoxRules.RevealClearButton(box.ClearButtonEnabled, box.IsKeyboardFocusWithin, box.Text.Length) is not { } shows)
        {
            return;
        }

        box.SetCurrentValue(TextBox.ShowClearButtonProperty, shows);
    }

    /// <summary>Hides the clear button once the box loses the keyboard.</summary>
    /// <param name="box">The box.</param>
    internal static void HideClearButton(ITextInputHost box)
    {
        if (!TextBoxRules.HidesClearButton(box.ClearButtonEnabled, box.IsKeyboardFocusWithin, box.ShowClearButton))
        {
            return;
        }

        box.SetCurrentValue(TextBox.ShowClearButtonProperty, BooleanBoxes.Of(false));
    }

    /// <summary>Empties a box that holds text.</summary>
    /// <param name="box">The box.</param>
    internal static void Clear(ITextInputHost box)
    {
        if (box.Text.Length == 0)
        {
            return;
        }

        box.SetCurrentValue(System.Windows.Controls.TextBox.TextProperty, string.Empty);
    }

    /// <summary>Passes a change of the placeholder switch to the box.</summary>
    /// <param name="d">The box.</param>
    /// <param name="args">The change.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void OnPlaceholderEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs args) =>
        ((ITextInputHost)d).PlaceholderEnabledChanged();
}
