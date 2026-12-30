// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="DateTimeRangePresetDefinition"/>.</summary>
[System.Diagnostics.DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class DateTimeRangePresetDefinitionTests
{
    /// <summary>Provides the last seven days offset.</summary>
    private const int LastSevenDaysOffset = -7;

    /// <summary>Gets a debugger-safe representation of this test fixture.</summary>
    [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Verifies that the last-seven-days preset spans the seven days ending at the reference time.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DateTimeRangePresetDefinition_LastSevenDays_CreatesInclusiveRangeEndingAtReferenceTime()
    {
        var reference = new DateTimeOffset(2026, 5, 13, 9, 30, 0, TimeSpan.Zero);
        var preset = DateTimeRangePresetDefinition.LastSevenDays;
        var range = preset.CreateRange(reference);

        await Assert.That(range.Preset).IsEqualTo(DateTimeRangePreset.LastSevenDays);
        await Assert.That(range.Start).IsEqualTo(reference.AddDays(LastSevenDaysOffset));
        await Assert.That(range.End).IsEqualTo(reference);
        await Assert.That(range.IsValid).IsTrue();
        await Assert.That(range.DisplayText).IsEqualTo("Last 7 days: 2026-05-06 09:30 - 2026-05-13 09:30");
    }
}
