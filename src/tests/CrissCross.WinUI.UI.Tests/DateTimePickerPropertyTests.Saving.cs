// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.DateTimePicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.DateTimePicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks saving on <c>DateTimePicker</c>.</summary>
public sealed partial class DateTimePickerPropertyTests
{
    /// <summary>Saving before the lists exist keeps the selection; the window tests press the button of the template.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveTime_Click_WithoutLists_KeepsTheSelection() =>
        await Assert.That(await UiProperty.Sample(
            static () => new SaveProbe(),
            Gen.Select(Gen.Int[1, 3000], Gen.Bool, Drawn.Of),
            static (picker, input) =>
            {
                var (days, chosen) = input;
                picker.SelectedDate = chosen ? new DateTimeOffset(2020, 1, 1, 12, 0, 0, TimeSpan.Zero).AddDays(days) : null;
                var selected = picker.SelectedDate;
                picker.Save();
                return picker.SelectedDate == selected;
            })).IsTrue();

    /// <summary>Reaches the save button handler.</summary>
    private sealed class SaveProbe : Subject
    {
        /// <summary>Saves as the button does.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Save() => SaveTime_Click(this, new());
    }
}
