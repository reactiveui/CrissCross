// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="RxObjectMixins"/>.</summary>
public sealed class RxObjectMixinsTests
{
    /// <summary>Checks an empty list of streams reports no match, and a later list with a match reports one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyMatch_FollowsTheLatestList()
    {
        using var lists = new Signal<IEnumerable<IObservable<int>>>();
        using var silent = new Signal<int>();
        using var one = new StateSignal<int>(1);
        var results = new List<bool>();
        using var subscription = lists.AnyMatch(static value => value == 1).Subscribe(results.Add);

        lists.OnNext([]);
        lists.OnNext([silent]);
        lists.OnNext([one]);

        await Assert.That(results.SequenceEqual([false, true])).IsTrue();
    }
}
