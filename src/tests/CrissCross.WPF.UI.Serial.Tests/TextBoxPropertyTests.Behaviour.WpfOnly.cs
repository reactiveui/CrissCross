// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

#if REACTIVE_SHIM
using CsCheck;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBox = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.TextBox;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CsCheck;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBox = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.TextBox;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the placeholder and clear button of <c>TextBox</c>.</summary>
public sealed partial class TextBoxPropertyTests
{
    /// <summary>Verifies the placeholder shows only for empty text while it is enabled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Placeholder_ShowsForEmptyText() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeTextBox(),
            Gen.Select(Gen.Bool, Gen.String[Gen.Char.AlphaNumeric, 0, 3], Drawn.Of).Array[1, 5],
            static (box, steps) =>
            {
                foreach (var (enabled, text) in steps)
                {
                    box.PlaceholderEnabled = enabled;
                    box.Text = text;
                    if (box.CurrentPlaceholderEnabled != (enabled && text.Length == 0))
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>Verifies the clear button command empties the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearButton_EmptiesTheText() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeTextBox(),
            Gen.String[Gen.Char.AlphaNumeric, 0, 5],
            static (box, text) =>
            {
                box.Text = text;
                box.Press("clear");
                return box.Text.Length == 0;
            })).IsTrue();

    /// <summary>Verifies the clear button appears only while the focused box has text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearButton_FollowsFocusAndText()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var box = new ProbeTextBox();
            var other = new System.Windows.Controls.TextBox();
            var panel = new StackPanel();
            _ = panel.Children.Add(box);
            _ = panel.Children.Add(other);
            var window = new Window { Content = panel };
            try
            {
                window.Show();
                _ = window.Activate();
                box.Text = "abc";
                _ = Keyboard.Focus(box);
                var shown = !box.IsKeyboardFocusWithin || (box.ShowClearButton && box.CaretIndex == box.Text.Length);
                box.Hide();
                box.Reveal();
                var stillShown = box.ShowClearButton == box.IsKeyboardFocusWithin;
                _ = Keyboard.Focus(other);
                box.RaiseEvent(new(UIElement.LostFocusEvent));
                box.Hide();
                var hidden = !box.ShowClearButton;
                box.ClearButtonEnabled = false;
                box.Reveal();
                return shown && stillShown && hidden && !box.ShowClearButton;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>A text box that lets the tests reach its protected members.</summary>
    [DebuggerDisplay("ProbeTextBox: {Text}")]
    private sealed class ProbeTextBox : TextBox
    {
        /// <summary>Presses a template button.</summary>
        /// <param name="parameter">The button.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Press(string parameter) => OnTemplateButtonClick(parameter);

        /// <summary>Shows the clear button if it is due.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Reveal() => RevealClearButton();

        /// <summary>Hides the clear button if it is due.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Hide() => HideClearButton();
    }
}
