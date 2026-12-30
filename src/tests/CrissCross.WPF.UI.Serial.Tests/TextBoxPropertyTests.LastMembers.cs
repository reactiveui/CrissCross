// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Button = CrissCross
#if REACTIVELIST_REACTIVE
    .Reactive
#endif
    .WPF.UI.Controls.Button;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Button = CrissCross
#if REACTIVELIST_REACTIVE
    .Reactive
#endif
    .WPF.UI.Controls.Button;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>TextBox</c>.</summary>
public sealed partial class TextBoxPropertyTests
{
    /// <summary>The most values used in one sample.</summary>
    internal const int Most = 6;

    /// <summary>Verifies a text box keeps its placeholder in step with its text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextBoxHooks_FollowTheText()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 0, Most], Gen.Bool, Drawn.Of).Sample(
                static (text, enabled) =>
                {
                    var box = new ProbeTextBoxForLastMembers { PlaceholderEnabled = enabled, Text = text };
                    box.Placeholder();
                    var shown = box.CurrentPlaceholderEnabled;
                    box.Focused();
                    box.Edited();
                    box.PressClear();
                    return box.Text.Length == 0 && (!enabled || text.Length > 0 || shown);
                },
                iter: 20,
                threads: 1);
            return true;
        }
    }

    /// <summary>A text box.</summary>
    [DebuggerDisplay("ProbeTextBox: {Text}")]
    private sealed class ProbeTextBoxForLastMembers : Controls.TextBox
    {
        /// <summary>Updates the placeholder.</summary>
        internal void Placeholder()
        {
            SetPlaceholderTextVisibility();
            OnPlaceholderEnabledChanged();
        }

        /// <summary>Reports keyboard focus.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Focused() => OnGotFocus(new(GotFocusEvent, this));

        /// <summary>Reports an edit.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Edited() => OnTextChanged(new(TextChangedEvent, UndoAction.None));

        /// <summary>Presses the clear button.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void PressClear() => OnClearButtonClick();
    }
}
