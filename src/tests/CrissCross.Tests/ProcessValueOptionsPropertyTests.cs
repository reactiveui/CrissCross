// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the process value options.</summary>
public sealed class ProcessValueOptionsPropertyTests
{
    /// <summary>Checks the options keep what they are given and start with good quality and no limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Options_KeepTheirValues()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Double.Nullable(), Gen.Double.Nullable(), Gen.Bool, Drawn.Of), static input =>
        {
            var (low, high, good) = input;
            var options = new ProcessValueOptions { LowAlarmLimit = low, HighAlarmLimit = high, IsGoodQuality = good };
            return Nullable.Equals(options.LowAlarmLimit, low)
                && Nullable.Equals(options.HighAlarmLimit, high)
                && options.IsGoodQuality == good
                && new ProcessValueOptions() is { LowAlarmLimit: null, HighAlarmLimit: null, IsGoodQuality: true };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
