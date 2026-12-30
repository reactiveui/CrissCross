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

/// <summary>Checks <c>CalendarDatePicker</c>.</summary>
public sealed partial class CalendarDatePickerPropertyTests
{
    /// <summary>The most values used in one sample.</summary>
    internal const int Most = 6;

    /// <summary>Verifies the initialization and click hooks of the controls can be run again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ControlHooks_CanRunAgain()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[0, Most].Sample(
                static value =>
                {
                    var date = new ProbeDatePicker();
                    date.Activate();
                    date.Opened();
                    date.IsCalendarOpen = true;
                    date.DatesChanged();
                    var closed = !date.IsCalendarOpen;
                    new ProbeGrid().Initialize();
                    new ProbeLink().Activate();
                    var number = new ProbeNumberBox { Value = value };
                    number.Initialize();
                    number.Templated();
                    number.Changed(value);
                    new ProbeNumericPush().Initialize();
                    var password = new ProbePassword { Password = "secret" };
                    password.Initialize();
                    password.Edited();
                    var indicator = new ProbeIndicator();
                    indicator.Change(null);
                    var ring = new ProbeRing { Progress = value };
                    ring.Update();
                    var rating = new ProbeRating { Value = value };
                    rating.Changed(value);
                    return closed && DoubleComparison.AreClose(number.Value ?? -1, value);
                },
                iter: 5,
                threads: 1);
            return true;
        }
    }

    /// <summary>A date picker button.</summary>
    [DebuggerDisplay("ProbeDatePicker")]
    private sealed class ProbeDatePicker : CalendarDatePicker
    {
        /// <summary>Presses the button.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Activate() => OnClick();

        /// <summary>Reports the popup opened.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Opened() => OnPopupOpened(this, EventArgs.Empty);

        /// <summary>Reports a date choice.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void DatesChanged() =>
            OnSelectedDatesChanged(this, new(System.Windows.Controls.Calendar.SelectedDatesChangedEvent, Array.Empty<object>(), Array.Empty<object>()));
    }

    /// <summary>A data grid.</summary>
    [DebuggerDisplay("ProbeGrid")]
    private sealed class ProbeGrid : Controls.DataGrid
    {
        /// <summary>Reports initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Initialize() => OnInitialized(EventArgs.Empty);
    }

    /// <summary>A link button.</summary>
    [DebuggerDisplay("ProbeLink")]
    private sealed class ProbeLink : HyperlinkButton
    {
        /// <summary>Presses the button.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Activate() => OnClick();
    }

    /// <summary>A number box.</summary>
    [DebuggerDisplay("ProbeNumberBox: {Value}")]
    private sealed class ProbeNumberBox : NumberBox
    {
        /// <summary>Reports initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Initialize() => OnInitialized(EventArgs.Empty);

        /// <summary>Reports a template change.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Templated() => OnTemplateChanged(Template, Template);

        /// <summary>Reports a value change.</summary>
        /// <param name="old">The old value.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Changed(double old) => OnValueChanged(this, old);
    }

    /// <summary>A numeric push button.</summary>
    [DebuggerDisplay("ProbeNumericPush")]
    private sealed class ProbeNumericPush : NumericPushButton
    {
        /// <summary>Reports initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Initialize() => OnInitialized(EventArgs.Empty);
    }

    /// <summary>A password box.</summary>
    [DebuggerDisplay("ProbePassword")]
    private sealed class ProbePassword : Controls.PasswordBox
    {
        /// <summary>Reports initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Initialize() => OnInitialized(EventArgs.Empty);

        /// <summary>Reports an edit.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Edited() => OnTextChanged(new(TextChangedEvent, UndoAction.None));
    }

    /// <summary>A process indicator.</summary>
    [DebuggerDisplay("ProbeIndicator")]
    private sealed class ProbeIndicator : ProcessValueIndicator
    {
        /// <summary>Reports a state.</summary>
        /// <param name="state">The state.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Change(ProcessValueState? state) => OnStateChanged(state);
    }

    /// <summary>A progress ring.</summary>
    [DebuggerDisplay("ProbeRing: {Progress}")]
    private sealed class ProbeRing : ProgressRing
    {
        /// <summary>Updates the angle directly and through the change callback.</summary>
        internal void Update()
        {
            UpdateProgressAngle();
            PropertyChangedCallback(this, default);

            // A derived control can register the callback on a property of an element that is not a ring.
            PropertyChangedCallback(new System.Windows.Controls.Border(), default);
        }
    }

    /// <summary>A rating control.</summary>
    [DebuggerDisplay("ProbeRating: {Value}")]
    private sealed class ProbeRating : RatingControl
    {
        /// <summary>Reports a value change.</summary>
        /// <param name="old">The old value.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Changed(double old) => OnValueChanged(old);
    }
}
