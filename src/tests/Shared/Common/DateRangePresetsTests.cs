// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="DateRangePresets"/>.</summary>
public sealed class DateRangePresetsTests
{
    /// <summary>A number that names no preset.</summary>
    private const int UnknownPreset = 99;

    /// <summary>Checks a value with no preset gives the custom definition.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Resolve_WithAnUnknownValue_GivesTheCustomDefinition() =>
        await Assert.That(DateRangePresets.Resolve((DateTimeRangePreset)UnknownPreset)).IsSameReferenceAs(DateTimeRangePresetDefinition.Custom);

    /// <summary>Checks the configured time is used when set, and the clock otherwise.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReferenceTime_PrefersTheConfiguredTime()
    {
        var configured = new DateTimeOffset(2026, 3, 10, 9, 0, 0, TimeSpan.Zero);
        var before = TimeProvider.System.GetLocalNow();

        await Assert.That(DateRangePresets.ReferenceTime(configured, TimeProvider.System)).IsEqualTo(configured);
        await Assert.That(DateRangePresets.ReferenceTime(default, TimeProvider.System)).IsGreaterThanOrEqualTo(before);
    }

    /// <summary>Checks a preset name gives the preset, its name and its range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Choose_ReadsThePresetByName()
    {
        var reference = new DateTimeOffset(2026, 3, 10, 9, 0, 0, TimeSpan.Zero);
        var choice = DateRangePresets.Choose("today", reference);

        await Assert.That(choice.Preset).IsEqualTo(DateTimeRangePreset.Today);
        await Assert.That(choice.DisplayName).IsEqualTo(DateTimeRangePresetDefinition.Today.DisplayName);
        await Assert.That(choice.Range.Start).IsEqualTo(DateTimeRangePresetDefinition.Today.CreateRange(reference).Start);
    }

    /// <summary>Checks an unknown value gives the custom preset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Choose_TreatsAnUnknownValueAsCustom() =>
        await Assert.That(DateRangePresets.Choose("nonsense", default).Preset).IsEqualTo(DateTimeRangePreset.Custom);
}
