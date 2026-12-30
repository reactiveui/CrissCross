// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="EnumText"/>.</summary>
public sealed class EnumTextTests
{
    /// <summary>Checks the values that are read and those that give the fallback.</summary>
    /// <param name="value">The value to read.</param>
    /// <param name="expected">The expected result.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Friday", DayOfWeek.Friday)]
    [Arguments("fRiDaY", DayOfWeek.Friday)]
    [Arguments("5", DayOfWeek.Friday)]
    [Arguments(DayOfWeek.Friday, DayOfWeek.Friday)]
    [Arguments("70", DayOfWeek.Monday)]
    [Arguments("someday", DayOfWeek.Monday)]
    [Arguments(null, DayOfWeek.Monday)]
    public async Task ParseDefined_ReadsDefinedValuesOnly(object? value, DayOfWeek expected) =>
        await Assert.That(EnumText.ParseDefined(value, DayOfWeek.Monday)).IsEqualTo(expected);
}
