// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>DateTimeRangePicker</c>.</summary>
public sealed partial class DateTimeRangePickerPropertyTests
{
    /// <summary>Verifies a preset sets the range from the reference time and reports it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateTimeRangePicker_AppliesPresets() =>
        await Assert.That(await UiProperty.Sample(
            static () => new DateTimeRangePicker(),
            Gen.Select(Gen.Enum<DateTimeRangePreset>(), Gen.Int[0, 4000], Gen.Int[0, 2], Drawn.Of),
            static (picker, input) =>
            {
                var (preset, days, form) = input;
                var now = new DateTimeOffset(2020, 1, 1, 12, 0, 0, TimeSpan.Zero).AddDays(days);
                var changed = new RecordingCommand(true);
                picker.TimeProvider = TimeProvider.System;
                picker.ReferenceTime = now;
                picker.RangeChangedCommand = changed;
                object? argument = form switch
                {
                    0 => preset,
                    1 => preset.ToString().ToUpperInvariant(),
                    _ => "not a preset",
                };
                var applied = form == 1 + 1 ? DateTimeRangePreset.Custom : preset;
                picker.ApplyPresetCommand.Execute(argument);
                var definition = applied switch
                {
                    DateTimeRangePreset.Today => DateTimeRangePresetDefinition.Today,
                    DateTimeRangePreset.Yesterday => DateTimeRangePresetDefinition.Yesterday,
                    DateTimeRangePreset.LastSevenDays => DateTimeRangePresetDefinition.LastSevenDays,
                    DateTimeRangePreset.ThisMonth => DateTimeRangePresetDefinition.ThisMonth,
                    _ => DateTimeRangePresetDefinition.Custom,
                };
                var expected = definition.CreateRange(now);
                var matches = picker.SelectedPreset == applied && picker.RangeLabel == definition.DisplayName
                    && picker.Start == expected.Start && picker.End == expected.End
                    && changed.Sent.Count == 1;
                picker.ApplyRangeCommand.Execute(null);
                var current = picker.CreateRange();
                return matches && changed.Sent.Count == 1 + 1 && picker.CurrentRange?.Start == current.Start
                    && picker.CurrentRange?.Preset == applied
                    && picker.ApplyRangeCommand.CanExecute(null) && picker.ApplyPresetCommand.CanExecute(null);
            })).IsTrue();
}
