// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>ChipGroupState</c>.</summary>
public sealed partial class ChipGroupStateTests
{
    /// <summary>Checks a group of no chips is empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NoChips_GivesAnEmptyGroup()
    {
        var chipGroup = new ChipGroupState([]);

        await Assert.That(chipGroup.Chips).IsEmpty();
    }
}
