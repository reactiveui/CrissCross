// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Configuration;
#else
using CrissCross.WPF.UI.Configuration;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>Tracker</c>.</summary>
public sealed class TrackerPropertyTests
{
    /// <summary>Listing an object drops the entries of collected objects.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Remember_DropsAnEntryWithoutATarget()
    {
        object kept = new();
        object added = new();
        List<WeakReference> tracked = [new(null), new(kept)];
        Tracker.Remember(tracked, added);
        await Assert.That(tracked.Count == 2 && ReferenceEquals(tracked[0].Target, kept) && ReferenceEquals(tracked[1].Target, added)).IsTrue();
    }
}
