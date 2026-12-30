// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="DateTimeRangePresetDefinition"/>.</summary>
public sealed partial class DateTimeRangePresetDefinitionTests
{
    /// <summary>Provides the number of ticks in the final instant of a day.</summary>
    private const long LastDayTickOffset = 9_999_999;

    /// <summary>Provides the trailing seven day offset.</summary>
    private const int LastSevenDayOffset = -7;

    /// <summary>Verifies each relative date range preset resolves using the supplied offset.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DateRangePresets_ResolveAllConcreteAndCustomRanges()
    {
        var reference = new DateTimeOffset(2026, 7, 26, 14, 30, 0, TimeSpan.FromHours(1));
        var today = DateTimeRangePresetDefinition.Today.CreateRange(reference);
        var yesterday = DateTimeRangePresetDefinition.Yesterday.CreateRange(reference);
        var lastSevenDays = DateTimeRangePresetDefinition.LastSevenDays.CreateRange(reference);
        var thisMonth = DateTimeRangePresetDefinition.ThisMonth.CreateRange(reference);
        var custom = DateTimeRangePresetDefinition.Custom.CreateRange(reference);

        await Assert.That(today.Start).IsEqualTo(new DateTimeOffset(2026, 7, 26, 0, 0, 0, TimeSpan.FromHours(1)));
        await Assert.That(today.End).IsEqualTo(reference);
        await Assert.That(yesterday.Start).IsEqualTo(new DateTimeOffset(2026, 7, 25, 0, 0, 0, TimeSpan.FromHours(1)));
        await Assert.That(yesterday.End).IsEqualTo(new DateTimeOffset(2026, 7, 25, 23, 59, 59, TimeSpan.FromHours(1)).AddTicks(LastDayTickOffset));
        await Assert.That(lastSevenDays.Start).IsEqualTo(reference.AddDays(LastSevenDayOffset));
        await Assert.That(lastSevenDays.End).IsEqualTo(reference);
        await Assert.That(thisMonth.Start).IsEqualTo(new DateTimeOffset(2026, 7, 1, 0, 0, 0, TimeSpan.FromHours(1)));
        await Assert.That(thisMonth.End).IsEqualTo(reference);
        await Assert.That(custom.Start).IsNull();
        await Assert.That(custom.End).IsNull();
        await Assert.That(custom.Label).IsEqualTo(nameof(DateTimeRangePreset.Custom));
    }
}
