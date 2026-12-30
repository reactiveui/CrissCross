// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="ListContents"/>.</summary>
public sealed class ListContentsTests
{
    /// <summary>Checks a string is one item, not a sequence of characters.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Replace_AddsAStringAsOneItem()
    {
        var target = new ArrayList { "old" };

        ListContents.Replace(target, "new");

        await Assert.That(target.Count).IsEqualTo(1);
        await Assert.That(target[0]).IsEqualTo("new");
    }

    /// <summary>Checks nothing to show leaves the list empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Replace_WithNull_EmptiesTheList()
    {
        var target = new ArrayList { "old" };

        ListContents.Replace(target, null);

        await Assert.That(target.Count).IsEqualTo(0);
    }
}
