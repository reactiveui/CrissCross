// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Globalization;
using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Represents a platform-neutral date/time range for filtering, reporting, and dashboard controls.</summary>
[System.Diagnostics.DebuggerDisplay("DateTimeRange: {Start}")]
public sealed class DateTimeRange
{
    /// <inheritdoc />
    [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
    public DateTimeRange(DateTimeOffset? start, DateTimeOffset? end)
        : this(start, end, DateTimeRangePreset.Custom, null, true, null) { }

    /// <inheritdoc />
    public DateTimeRange(DateTimeOffset? start, DateTimeOffset? end, DateTimeRangePreset preset)
        : this(start, end, preset, null, true, null) { }

    /// <inheritdoc />
    public DateTimeRange(DateTimeOffset? start, DateTimeOffset? end, DateTimeRangePreset preset, string? label)
        : this(start, end, preset, label, true, null) { }

    /// <inheritdoc />
    public DateTimeRange(
        DateTimeOffset? start,
        DateTimeOffset? end,
        DateTimeRangePreset preset,
        string? label,
        bool isEndInclusive)
        : this(start, end, preset, label, isEndInclusive, null) { }

    /// <summary>Initializes a new instance of the <see cref="DateTimeRange"/> class.</summary>
    /// <param name="start">The inclusive range start.</param>
    /// <param name="end">The inclusive or exclusive range end.</param>
    /// <param name="preset">The preset that produced the range.</param>
    /// <param name="label">Optional user-facing label used by range picker controls.</param>
    /// <param name="isEndInclusive">A value indicating whether the end instant is inclusive.</param>
    /// <param name="maximumDuration">Optional maximum allowed duration.</param>
    public DateTimeRange(
        DateTimeOffset? start,
        DateTimeOffset? end,
        DateTimeRangePreset preset,
        string? label,
        bool isEndInclusive,
        TimeSpan? maximumDuration)
    {
        Start = start;
        End = end;
        Preset = preset;
        Label = ResolveLabel(label, preset);
        IsEndInclusive = isEndInclusive;
        MaximumDuration = maximumDuration;
        IsReversed = Start.HasValue && End.HasValue && Start.Value > End.Value;
        ExceedsMaximumDuration = HasValue && !IsReversed && MaximumDuration.HasValue && Duration > MaximumDuration.Value;
    }

#if NET
    /// <summary>Initializes a new instance of the <see cref="DateTimeRange"/> class that covers whole days, with no offset.</summary>
    /// <param name="start">The first day of the range.</param>
    /// <param name="end">The last day of the range, which is covered to its last moment.</param>
    public DateTimeRange(DateOnly start, DateOnly end)
        : this(start, end, TimeSpan.Zero) { }

    /// <summary>Initializes a new instance of the <see cref="DateTimeRange"/> class that covers whole days of one clock.</summary>
    /// <param name="start">The first day of the range.</param>
    /// <param name="end">The last day of the range, which is covered to its last moment.</param>
    /// <param name="offset">The offset from Coordinated Universal Time of the clock that the days are read on.</param>
    public DateTimeRange(DateOnly start, DateOnly end, TimeSpan offset)
        : this(
            new DateTimeOffset(start.ToDateTime(TimeOnly.MinValue), offset),
            new DateTimeOffset(end.ToDateTime(TimeOnly.MaxValue), offset),
            DateTimeRangePreset.Custom,
            null,
            true,
            null) { }
#endif

    /// <summary>Gets the inclusive range start.</summary>
    public DateTimeOffset? Start { get; }

    /// <summary>Gets the inclusive or exclusive range end.</summary>
    public DateTimeOffset? End { get; }

#if NET
    /// <summary>Gets the day the range starts on, by its clock time, or null when the range has no start.</summary>
    public DateOnly? StartDate => Start is { } start ? DateOnly.FromDateTime(start.DateTime) : null;

    /// <summary>Gets the day the range ends on, by its clock time, or null when the range has no end.</summary>
    public DateOnly? EndDate => End is { } end ? DateOnly.FromDateTime(end.DateTime) : null;

    /// <summary>Gets the time of day the range starts at, by its clock time, or null when the range has no start.</summary>
    public TimeOnly? StartTime => Start is { } start ? TimeOnly.FromDateTime(start.DateTime) : null;

    /// <summary>Gets the time of day the range ends at, by its clock time, or null when the range has no end.</summary>
    public TimeOnly? EndTime => End is { } end ? TimeOnly.FromDateTime(end.DateTime) : null;
#endif

    /// <summary>Gets the preset that produced the range.</summary>
    public DateTimeRangePreset Preset { get; }

    /// <summary>Gets the user-facing label used by range picker controls.</summary>
    public string Label { get; }

    /// <summary>Gets a value indicating whether the end instant is inclusive.</summary>
    public bool IsEndInclusive { get; }

    /// <summary>Gets the optional maximum allowed duration.</summary>
    public TimeSpan? MaximumDuration { get; }

    /// <summary>Gets a value indicating whether both range endpoints are present.</summary>
    public bool HasValue => Start.HasValue && End.HasValue;

    /// <summary>Gets a value indicating whether the start instant is after the end instant.</summary>
    public bool IsReversed { get; }

    /// <summary>Gets a value indicating whether the configured maximum duration is exceeded.</summary>
    public bool ExceedsMaximumDuration { get; }

    /// <summary>Gets the valid duration, or zero when the range is incomplete or invalid.</summary>
    public TimeSpan Duration => HasValue && !IsReversed ? End!.Value - Start!.Value : TimeSpan.Zero;

    /// <summary>Gets a value indicating whether the range is complete and satisfies validation constraints.</summary>
    public bool IsValid => HasValue && !IsReversed && !ExceedsMaximumDuration;

    /// <summary>Gets validation text for invalid or incomplete ranges.</summary>
    public string? ValidationMessage
    {
        get
        {
            if (!HasValue)
            {
                return "Start and end are required.";
            }

            if (IsReversed)
            {
                return "Start must be before or equal to end.";
            }

            return ExceedsMaximumDuration ? "Range exceeds the maximum allowed duration." : null;
        }
    }

    /// <summary>Gets compact user-facing range text.</summary>
    public string DisplayText =>
        IsValid
            ? string.Create(CultureInfo.InvariantCulture, $"{Label}: {Start!.Value:yyyy-MM-dd HH:mm} - {End!.Value:yyyy-MM-dd HH:mm}")
            : $"{Label}: invalid range";

    /// <summary>Determines whether the supplied value falls inside this range.</summary>
    /// <param name="value">The value to test.</param>
    /// <returns><c>true</c> when the value is contained by the range; otherwise, <c>false</c>.</returns>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
    public bool Contains(DateTimeOffset value)
    {
        if (!IsValid)
        {
            return false;
        }

        return value >= Start!.Value && (IsEndInclusive ? value <= End!.Value : value < End!.Value);
    }

#if NET
    /// <summary>Determines whether a day starts inside this range, by the clock of the range's start.</summary>
    /// <param name="day">The day to test.</param>
    /// <returns><c>true</c> when the first moment of the day is contained by the range; otherwise, <c>false</c>.</returns>
    public bool Contains(DateOnly day) => IsValid && Contains(new(day.ToDateTime(TimeOnly.MinValue), Start!.Value.Offset));
#endif

    /// <summary>Resolves the display label for a range.</summary>
    /// <param name="label">The optional explicit label.</param>
    /// <param name="preset">The range preset.</param>
    /// <returns>The resolved label.</returns>
    private static string ResolveLabel(string? label, DateTimeRangePreset preset) =>
        string.IsNullOrWhiteSpace(label) ? ResolvePresetLabel(preset) : label!;

    /// <summary>Resolves the default display label for a preset.</summary>
    /// <param name="preset">The range preset.</param>
    /// <returns>The preset label.</returns>
    private static string ResolvePresetLabel(DateTimeRangePreset preset) =>
        preset switch
        {
            DateTimeRangePreset.Today => "Today",
            DateTimeRangePreset.Yesterday => "Yesterday",
            DateTimeRangePreset.LastSevenDays => "Last 7 days",
            DateTimeRangePreset.ThisMonth => "This month",
            _ => "Custom",
        };
}
