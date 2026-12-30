// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Configuration;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Configuration;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <content>Types the source generator cannot read, which are not read by reflection either.</content>
public sealed partial class TrackerPropertyTests
{
    /// <summary>A type with two identities gets no accessors, so nothing of it is tracked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Configure_ATypeWithTwoIdentities_TracksNothing()
    {
        var configuration = new Tracker(new MemoryStore()).Configure(typeof(TwoIdentitiesModel));

        await Assert.That(configuration.TrackedProperties).IsEmpty();
        await Assert.That(configuration.PersistTriggers).IsEmpty();
    }
}
