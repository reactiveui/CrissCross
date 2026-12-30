// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="EnumText"/>.</summary>
public sealed class EnumTextPropertyTests
{
    /// <summary>The number of the last day of the week.</summary>
    private const int LastDay = (int)DayOfWeek.Saturday;

    /// <summary>Checks a number is read only when the enum has a member for it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ParseDefined_GivesAMemberForEveryNumber() =>
        await Assert.That(static () => Gen.Int[-10, 20].Sample(static number =>
        {
            var expected = number is >= 0 and <= LastDay ? (DayOfWeek)number : DayOfWeek.Monday;
            return EnumText.ParseDefined(number.ToString(CultureInfo.InvariantCulture), DayOfWeek.Monday) == expected;
        })).ThrowsNothing();
}
