// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks date range preset definitions.</summary>
public sealed class DateTimeRangePresetDefinitionPropertyTests
{
    /// <summary>The hours in a day.</summary>
    private const int HoursInDay = 24;

    /// <summary>The days that the last seven days preset covers.</summary>
    private const int DaysInWeek = 7;

    /// <summary>The furthest offset, in hours, that a time zone can have.</summary>
    private const int MaximumOffsetHours = 14;

    /// <summary>The names of the date range presets, in the order of the enum values.</summary>
    private static readonly string[] PresetNames = ["Custom", "Today", "Yesterday", "Last 7 days", "This month"];

    /// <summary>Reference times with varied offsets, often close to midnight or a month's start.</summary>
    private static readonly Gen<DateTimeOffset> Reference = Gen.Select(
        Gen.DateTime[new(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc), new(2200, 1, 1, 0, 0, 0, DateTimeKind.Utc)],
        Gen.Int[-MaximumOffsetHours, MaximumOffsetHours],
        Gen.Int[0, 3],
        static (time, hours, edge) =>
        {
            var local = edge switch
            {
                0 => DateOnly.FromDateTime(time).ToDateTime(TimeOnly.MinValue),
                1 => new DateTime(time.Year, time.Month, 1, 0, 0, 0, DateTimeKind.Unspecified),
                _ => time,
            };
            return new DateTimeOffset(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), TimeSpan.FromHours(hours));
        });

    /// <summary>Checks each preset creates the range it names, in the reference time's offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Preset_CreatesTheNamedRange()
    {
        DateTimeRangePresetDefinition[] definitions =
        [
            DateTimeRangePresetDefinition.Custom,
            DateTimeRangePresetDefinition.Today,
            DateTimeRangePresetDefinition.Yesterday,
            DateTimeRangePresetDefinition.LastSevenDays,
            DateTimeRangePresetDefinition.ThisMonth,
        ];
        var inputs = Gen.Select(Gen.Enum<DateTimeRangePreset>(), Reference, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, input =>
        {
            var (preset, now) = input;
            var definition = definitions[(int)preset];
            var range = definition.CreateRange(now);
            var midnight = new DateTimeOffset(DateOnly.FromDateTime(now.DateTime).ToDateTime(TimeOnly.MinValue), now.Offset);
            DateTimeOffset? start = preset switch
            {
                DateTimeRangePreset.Today => midnight,
                DateTimeRangePreset.Yesterday => midnight.AddHours(-HoursInDay),
                DateTimeRangePreset.LastSevenDays => now.AddHours(-HoursInDay * DaysInWeek),
                DateTimeRangePreset.ThisMonth => midnight.AddDays(1 - now.Day),
                _ => null,
            };
            DateTimeOffset? end = preset switch
            {
                DateTimeRangePreset.Yesterday => midnight.AddTicks(-1),
                DateTimeRangePreset.Custom => null,
                _ => now,
            };
            return definition.Preset == preset
                && definition.DisplayName == PresetNames[(int)preset]
                && range.Preset == preset
                && range.Label == definition.DisplayName
                && range.Start == start
                && range.End == end
                && (range.Start?.Offset ?? now.Offset) == now.Offset
                && range.IsValid == (preset != DateTimeRangePreset.Custom);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a definition made by a caller keeps its name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Preset_KeepsACallersName()
    {
        var inputs = Gen.Select(Gen.Enum<DateTimeRangePreset>(), Generators.RequiredText, Reference, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (preset, name, now) = input;
            var definition = new DateTimeRangePresetDefinition(preset, name);
            return definition.Preset == preset
                && definition.DisplayName == name
                && definition.CreateRange(now).Label == name;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a missing display name is kept and the preset still makes its range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullDisplayName_IsKept()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Enum<DateTimeRangePreset>(), static preset =>
        {
            var definition = new DateTimeRangePresetDefinition(preset, null!);
            return definition.DisplayName is null
                && definition.CreateRange(new(2026, 3, 4, 5, 6, 7, TimeSpan.Zero)).Preset == preset;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
