// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>BusyOperation</c>.</summary>
public sealed partial class BusyOperationTests
{
    /// <summary>Checks out of range progress is indeterminate and a blank title is inactive.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OutOfRangeProgressAndBlankTitle_AreNotShown()
    {
        var belowRange = new BusyOperation("Load", progress: -0.1D);
        var aboveRange = new BusyOperation("Load", progress: 1.1D);
        var emptyTitle = new BusyOperation(" ");

        await Assert.That(belowRange.IsDeterminate).IsFalse();
        await Assert.That(aboveRange.IsDeterminate).IsFalse();
        await Assert.That(emptyTitle.IsActive).IsFalse();
    }
}
