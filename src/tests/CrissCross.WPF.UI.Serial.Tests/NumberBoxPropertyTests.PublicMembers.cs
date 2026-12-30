// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using NumberBox = CrissCross.Reactive.WPF.UI.Controls.NumberBox;
#else
using NumberBox = CrissCross.WPF.UI.Controls.NumberBox;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Public member properties of the number box's text input.</summary>
public sealed partial class NumberBoxPropertyTests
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
                    ProbedInput box = new();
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

    /// <summary>A new template reads typed text into an empty value, and a value outside the range is brought in.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task TemplateAndValueChanges_KeepTextAndValueTogether()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[1, 1000].Sample(
                static number =>
                {
                    ProbedInput box = new();
                    box.Initialise();
                    box.Text = number.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    box.RaiseTemplateChanged();
                    var read = box.Value is { } value && value.CompareTo((double)number) == 0;
                    box.Maximum = number;
                    box.RaiseValueChanged();
                    return read && box.Value <= number;
                },
                threads: 1,
                iter: 30);
            return true;
        }
    }

    /// <summary>A box whose protected members the test can call.</summary>
    private sealed class ProbedInput : NumberBox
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

        /// <summary>Raises the initialisation.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Initialise() => OnInitialized(EventArgs.Empty);

        /// <summary>Raises the handling of a text change.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void RaiseTextChanged() => OnTextChanged(new(TextChangedEvent, UndoAction.None));

        /// <summary>Raises the handling of a template change.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void RaiseTemplateChanged() => OnTemplateChanged(Template, Template);

        /// <summary>Raises the handling of a value change.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void RaiseValueChanged() => OnValueChanged(this, null);
    }
}
