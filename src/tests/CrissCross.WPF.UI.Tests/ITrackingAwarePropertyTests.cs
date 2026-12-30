// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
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

/// <summary>Checks the contract of <c>ITrackingAware</c>.</summary>
public sealed class ITrackingAwarePropertyTests
{
    /// <summary>Verifies an object adds its own property to the configuration made for it, and not to its type's.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConfigureTracking_AddsToTheObjectsOwnCopy()
    {
        Gen.Int.Sample(
            static width =>
            {
                var tracker = new Tracker(new MemoryStore());
                var aware = new SelfConfiguringModel { Width = width };
                var own = tracker.Configure(aware);
                var typed = tracker.Configure(typeof(SelfConfiguringModel));
                if (!own.TrackedProperties.ContainsKey(SelfConfiguringModel.OwnName) || typed.TrackedProperties.Count != 0)
                {
                    return false;
                }

                aware.ConfigureTracking(typed);
                return typed.TrackedProperties.ContainsKey(SelfConfiguringModel.OwnName);
            },
            iter: 20,
            threads: 1);
        await Task.CompletedTask;
    }
}
