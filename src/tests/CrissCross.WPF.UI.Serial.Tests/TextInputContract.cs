// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>What the text inputs with a placeholder and a clear button share. Each box's tests pass their members in.</summary>
internal static class TextInputContract
{
    /// <summary>The longest text drawn.</summary>
    private const int Longest = 12;

    /// <summary>Gets digit texts, which every input accepts, with whether the placeholder is wanted.</summary>
    internal static Gen<TextInputCase> Cases { get; } =
        Gen.Select(Gen.String[Gen.Char['1', '9'], 0, Longest], Gen.Bool, static (text, placeholder) => new TextInputCase(text, placeholder));

    /// <summary>Checks the placeholder, the clear button and the template command of one box.</summary>
    /// <param name="box">The box, seen as a text input.</param>
    /// <param name="members">The box's own members.</param>
    /// <param name="drawn">The text and the placeholder setting.</param>
    /// <returns>Whether every member did what it says.</returns>
    internal static bool Behaves(ITextInputHost box, TextInputMembers members, TextInputCase drawn)
    {
        var element = (System.Windows.Controls.TextBox)box;
        box.PlaceholderEnabled = drawn.PlaceholderEnabled;
        element.Text = drawn.Text;
        members.PlaceholderChanged();
        members.SetPlaceholderVisibility();
        var expected = drawn.PlaceholderEnabled && box.Text.Length == 0;
        var placeholder = box.CurrentPlaceholderEnabled == expected && element.GetValue(members.CurrentPlaceholderProperty).Equals(expected);

        // The box never has the keyboard here, so revealing changes nothing and hiding puts a shown button away.
        members.Reveal();
        members.GotFocus();
        var notRevealed = !box.ShowClearButton;
        element.SetCurrentValue(members.ShowClearButtonProperty, true);
        var shown = box.ShowClearButton;
        members.Hide();
        var hidden = !box.ShowClearButton;

        members.ClearClick();
        var cleared = element.Text.Length == 0;
        var command = element.GetValue(members.CommandProperty) is ICommand;
        return placeholder && notRevealed && shown && hidden && cleared && command;
    }

    /// <summary>One drawn case.</summary>
    /// <param name="Text">The text.</param>
    /// <param name="PlaceholderEnabled">Whether the placeholder is wanted.</param>
    internal readonly record struct TextInputCase(string Text, bool PlaceholderEnabled);

    /// <summary>The members one box declares.</summary>
    /// <param name="CurrentPlaceholderProperty">The property that says whether the placeholder shows.</param>
    /// <param name="ShowClearButtonProperty">The property that says whether the clear button shows.</param>
    /// <param name="CommandProperty">The template button command property.</param>
    /// <param name="PlaceholderChanged">Reports a change of the placeholder setting.</param>
    /// <param name="SetPlaceholderVisibility">Updates the placeholder.</param>
    /// <param name="Reveal">Asks for the clear button.</param>
    /// <param name="Hide">Puts the clear button away.</param>
    /// <param name="GotFocus">Raises the focus handling.</param>
    /// <param name="ClearClick">Presses the clear button.</param>
    internal sealed record TextInputMembers(
        DependencyProperty CurrentPlaceholderProperty,
        DependencyProperty ShowClearButtonProperty,
        DependencyProperty CommandProperty,
        Action PlaceholderChanged,
        Action SetPlaceholderVisibility,
        Action Reveal,
        Action Hide,
        Action GotFocus,
        Action ClearClick);
}
