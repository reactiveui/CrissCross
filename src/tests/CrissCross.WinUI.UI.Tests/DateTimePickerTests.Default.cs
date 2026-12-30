// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using DateTimePicker = CrissCross.Reactive.WinUI.UI.DateTimePicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using DateTimePicker = CrissCross.WinUI.UI.DateTimePicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that a new picker has no selection.</summary>
public sealed partial class DateTimePickerTests
{
    /// <summary>Nothing is selected until a date is set, and setting null clears the selection.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SelectedDate_IsNullByDefault()
    {
        var shown = string.Empty;
        var picker = new DateTimePicker();
        var first = picker.SelectedDate is null;
        picker.SelectedDate = DateTimeOffset.UnixEpoch;
        picker.SelectedDate = null;
        shown = $"{first} {picker.SelectedDate is null}";

        await Assert.That(shown).IsEqualTo("True True");
    }
}
