// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the presets of <see cref="DateTimeRangePicker"/>.</summary>
public sealed class DateTimeRangePickerTests
{
    /// <summary>A preset fills the inputs from the reference time and publishes the same range.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ApplyPreset_FillsTheInputs()
    {
        var midnight = new DateTimeOffset(DateTime.SpecifyKind(DateTime.UnixEpoch.AddDays(1), DateTimeKind.Unspecified));
        var reference = midnight.AddHours(1);
        var picker = new DateTimeRangePicker { ReferenceTime = reference };
        picker.ApplyPreset(nameof(DateTimeRangePreset.Today));
        var (start, end, preset, current) = new PresetInputs(picker.Start, picker.End, picker.SelectedPreset, picker.CurrentRange!);

        await Assert.That(start).IsEqualTo(midnight);
        await Assert.That(end).IsEqualTo(reference);
        await Assert.That(preset).IsEqualTo(DateTimeRangePreset.Today);
        await Assert.That(current!.Start).IsEqualTo(start);
        await Assert.That(current.End).IsEqualTo(end);
    }
}
