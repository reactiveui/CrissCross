// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

namespace CrissCross.ControlRules;

/// <summary>Finds the definitions of the date range presets.</summary>
internal static class DateRangePresets
{
    /// <summary>Gets the time that a preset counts from.</summary>
    /// <param name="configured">The time set on the control. The default value means none.</param>
    /// <param name="timeProvider">The clock to read when none is set.</param>
    /// <returns>The configured time, or the local time now.</returns>
    internal static DateTimeOffset ReferenceTime(DateTimeOffset configured, TimeProvider timeProvider) =>
        configured == default ? timeProvider.GetLocalNow() : configured;

    /// <summary>Works out what choosing a preset gives.</summary>
    /// <param name="value">The preset, or its name. Anything else is the custom preset.</param>
    /// <param name="reference">The time the range counts from.</param>
    /// <returns>The preset, its name and its range.</returns>
    internal static DateRangeChoice Choose(object? value, DateTimeOffset reference)
    {
        var preset = EnumText.ParseDefined(value, DateTimeRangePreset.Custom);
        var definition = Resolve(preset);
        return new(preset, definition.DisplayName, definition.CreateRange(reference));
    }

    /// <summary>Finds the definition of a preset.</summary>
    /// <param name="preset">The preset.</param>
    /// <returns>The definition, or the custom definition for a value with no preset.</returns>
    internal static DateTimeRangePresetDefinition Resolve(DateTimeRangePreset preset) =>
        preset switch
        {
            DateTimeRangePreset.Today => DateTimeRangePresetDefinition.Today,
            DateTimeRangePreset.Yesterday => DateTimeRangePresetDefinition.Yesterday,
            DateTimeRangePreset.LastSevenDays => DateTimeRangePresetDefinition.LastSevenDays,
            DateTimeRangePreset.ThisMonth => DateTimeRangePresetDefinition.ThisMonth,
            _ => DateTimeRangePresetDefinition.Custom,
        };
}
