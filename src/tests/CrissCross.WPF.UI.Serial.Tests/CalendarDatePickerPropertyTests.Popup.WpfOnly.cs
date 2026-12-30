// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks opening and closing the calendar.</summary>
public sealed partial class CalendarDatePickerPropertyTests
{
    /// <summary>Verifies clicks open and close the same calendar, and choosing a day closes an open one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Clicks_ToggleTheCalendar()
    {
        var picker = new OpenPicker();
        SelectionChangedEventArgs chosen = new(System.Windows.Controls.Primitives.Selector.SelectionChangedEvent, Array.Empty<object>(), Array.Empty<object>());
        picker.Choose(chosen);
        var closed = !picker.IsCalendarOpen;
        picker.Press();
        var opened = picker.IsCalendarOpen;
        picker.Press();
        picker.Press();
        picker.Choose(chosen);
        var shut = !picker.IsCalendarOpen;
        picker.Open(picker);
        picker.Open(new Popup());
        picker.Open(new Popup { Child = new Border() });
        await Assert.That(closed && opened && shut).IsTrue();
    }

    /// <summary>A picker whose protected members can be called.</summary>
    [DebuggerDisplay("OpenPicker")]
    private sealed class OpenPicker : CalendarDatePicker
    {
        /// <summary>Clicks the picker.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Press() => OnClick();

        /// <summary>Reports that a day was chosen.</summary>
        /// <param name="e">The change.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Choose(SelectionChangedEventArgs e) => OnSelectedDatesChanged(this, e);

        /// <summary>Reports that something opened.</summary>
        /// <param name="sender">What opened.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Open(object sender) => OnPopupOpened(sender, EventArgs.Empty);
    }
}
