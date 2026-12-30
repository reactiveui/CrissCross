// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Checks the step statuses.</summary>
public sealed class StepStatusPropertyTests
{
    /// <summary>Checks every value keeps its name and number.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Values_KeepTheirNumbers() =>
        await Assert.That(EnumContract.Holds<StepStatus>("Pending Active Completed Skipped Warning Error")).IsGreaterThan(0);
}
