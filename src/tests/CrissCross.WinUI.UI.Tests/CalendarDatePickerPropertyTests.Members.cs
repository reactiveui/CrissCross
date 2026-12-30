// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using CalendarDatePicker = CrissCross.Reactive.WinUI.UI.Controls.CalendarDatePicker;
using NativeButton = Microsoft.UI.Xaml.Controls.Button;
using Popup = Microsoft.UI.Xaml.Controls.Primitives.Popup;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CalendarDatePicker = CrissCross.WinUI.UI.Controls.CalendarDatePicker;
using NativeButton = Microsoft.UI.Xaml.Controls.Button;
using Popup = Microsoft.UI.Xaml.Controls.Primitives.Popup;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>CalendarDatePicker</c>.</summary>
public sealed partial class CalendarDatePickerPropertyTests
{
    /// <summary>Choosing dates closes the calendar, and opening focuses the calendar only when the popup holds one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnSelectedDatesChangedAndOnPopupOpened_CloseAndFocusTheCalendar() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of),
            static (_, input) =>
            {
                var (open, withChild) = input;
                var picker = new ProbePicker { IsCalendarOpen = open };
                var popup = new Popup { Child = withChild ? new NativeButton() : null };
                picker.Opened(popup);
                var untouched = picker.IsCalendarOpen == open;
                picker.Chosen();
                return untouched && !picker.IsCalendarOpen;
            })).IsTrue();

    /// <summary>Exposes the protected handlers.</summary>
    private sealed class ProbePicker : CalendarDatePicker
    {
        /// <summary>Opens the popup.</summary>
        /// <param name="popup">The popup.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Opened(Popup popup) => OnPopupOpened(popup, popup);

        /// <summary>Chooses dates.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Chosen() => OnSelectedDatesChanged(this, null!);
    }
}
