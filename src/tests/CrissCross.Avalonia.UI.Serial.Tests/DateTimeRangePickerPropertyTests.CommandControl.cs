// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.CommandControlPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DateTimeRangePicker</c>.</summary>
public sealed partial class DateTimeRangePickerPropertyTests
{
    /// <summary>Checks each preset covers its dates, counted back from the reference time or the clock.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RangePicker_AppliesItsPresets()
    {
        var time = Gen.Int[0, 4000].Select(Gen.Int[0, 86_399], static (day, second) => new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero).AddDays(day).AddSeconds(second));

        Gen.Select(time, Gen.Enum<DateTimeRangePreset>(), Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (now, preset, usesClock, asText) =>
            {
                List<object?> sent = [];
                var picker = new ExposedPicker { RangeChangedCommand = new Recording(sent), TimeProvider = new Clock(now) };
                picker.ReferenceTime = usesClock ? default : now;
                var day = new DateTimeOffset(now.Date, now.Offset);
                Drawn<DateTimeOffset?, DateTimeOffset?> expected = preset switch
                {
                    DateTimeRangePreset.Today => new(day, now),
                    DateTimeRangePreset.Yesterday => new(day.AddDays(-1), day.AddTicks(-1)),
                    DateTimeRangePreset.LastSevenDays => new(now.AddDays(Week), now),
                    DateTimeRangePreset.ThisMonth => new(day.AddDays(1 - day.Day), now),
                    _ => new(null, null),
                };
                var argument = asText ? (object)preset.ToString() : preset;
                var changes = 0;
                picker.ApplyPresetCommand.CanExecuteChanged += (_, _) => changes++;
                picker.ApplyRangeCommand.CanExecuteChanged += (_, _) => changes++;
                var canRun = picker.ApplyPresetCommand.CanExecute(argument) && picker.ApplyRangeCommand.CanExecute(null);
                picker.ApplyPresetCommand.Execute(argument);
                var applied = picker.CurrentRange;
                picker.ApplyRangeCommand.Execute(null);
                var isHeld = picker.Start == expected.First && picker.End == expected.Second && picker.SelectedPreset == preset;
                picker.ApplyRange();
                picker.ApplyPreset("no such preset");
                return Every.One(
                    canRun && changes == PickerCommands,
                    isHeld,
                    applied?.Start == expected.First && applied?.End == expected.Second,
                    picker.SelectedPreset == DateTimeRangePreset.Custom && picker.Start is null,
                    picker.CurrentRange?.Preset == picker.CreateRange().Preset,
                    sent.Count == 4,
                    picker.Changes > 0 == (preset != DateTimeRangePreset.Custom));
            },
            threads: 1);

        await Assert.That(new DateTimeRangePicker().TimeProvider).IsSameReferenceAs(TimeProvider.System);
    }
}
