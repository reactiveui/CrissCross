// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using PasswordBox = CrissCross.Reactive.WPF.UI.Controls.PasswordBox;
#else
using PasswordBox = CrissCross.WPF.UI.Controls.PasswordBox;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Public member properties of <c>PasswordBox</c>.</summary>
public sealed partial class PasswordBoxPropertyTests
{
    /// <summary>The placeholder, the clear button and the command do what their names say, also after a text change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlaceholderAndClearButton_Behave()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            TextInputContract.Cases.Sample(
                static drawn =>
                {
                    Probed box = new();
                    var behaves = TextInputContract.Behaves(box, box.Members(), drawn);
                    box.Text = drawn.Text;
                    box.RaiseTextChanged();
                    return behaves && box.CurrentPlaceholderEnabled == (box.PlaceholderEnabled && box.Text.Length == 0);
                },
                threads: 1,
                iter: 30);
            return true;
        }
    }

    /// <summary>A box whose protected members the test can call.</summary>
    private sealed class Probed : PasswordBox
    {
        /// <summary>Gets the members of this box.</summary>
        /// <returns>The members.</returns>
        internal TextInputContract.TextInputMembers Members() => new(
            CurrentPlaceholderEnabledProperty,
            ShowClearButtonProperty,
            TemplateButtonCommandProperty,
            OnPlaceholderEnabledChanged,
            SetPlaceholderTextVisibility,
            RevealClearButton,
            HideClearButton,
            () => OnGotFocus(new(GotFocusEvent)),
            OnClearButtonClick);

        /// <summary>Raises the handling of a text change.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void RaiseTextChanged() => OnTextChanged(new(TextChangedEvent, UndoAction.None));
    }
}
