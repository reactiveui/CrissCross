// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="DateRangePresets"/>.</summary>
public sealed class DateRangePresetsPropertyTests
{
    /// <summary>Checks every preset resolves to the definition that names it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Resolve_GivesTheDefinitionOfThePreset() =>
        await Assert.That(static () => Gen.Enum<DateTimeRangePreset>().Sample(static preset =>
            DateRangePresets.Resolve(preset).Preset == preset)).ThrowsNothing();

    /// <summary>Choosing by value or by name gives the same preset.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task ChooseReadsNamesAndValuesAlike() =>
        await Assert.That(static () => Gen.OneOf(Enum.GetValues<DateTimeRangePreset>()).Sample(static preset =>
        {
            var reference = new DateTimeOffset(2026, 3, 10, 9, 0, 0, TimeSpan.Zero);
            return DateRangePresets.Choose(preset, reference).Preset == preset
                && DateRangePresets.Choose(preset.ToString(), reference).Preset == preset;
        })).ThrowsNothing();

    /// <summary>A configured time is kept.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task ReferenceTimeKeepsAConfiguredTime() =>
        await Assert.That(static () => CsCheck.Gen.Int[1, 100_000].Sample(static minutes =>
        {
            var configured = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero).AddMinutes(minutes);
            return DateRangePresets.ReferenceTime(configured, TimeProvider.System) == configured;
        })).ThrowsNothing();
}
