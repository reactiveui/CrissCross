// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Configuration;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Configuration;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>TrackingConfiguration</c>.</summary>
public sealed partial class TrackingConfigurationPropertyTests
{
    /// <summary>Verifies the interface members add triggers the typed configuration shares.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Triggers_AreSharedWithTheUnderlyingConfiguration()
    {
        Gen.Int[0, 4].Sample(static raises =>
        {
            var typed = NewTriggerConfiguration(out var tracker, out var store);
            ITrackingConfiguration untyped = typed;
            _ = untyped.PersistOn<TrackedModel>(nameof(TrackedModel.Changed), TrackedModel.OnChanged);
            _ = untyped.StopTrackingOn<TrackedModel>(nameof(TrackedModel.Closed), TrackedModel.OnClosed);
            var model = new TrackedModel();
            typed.Track(model);
            for (var i = 0; i < raises; i++)
            {
                model.RaiseChanged();
            }

            model.RaiseClosed();
            model.RaiseChanged();
            return store.Writes == raises
                && typed.PersistTriggers.Count == 1
                && typed.StopTrackingTrigger!.EventName == nameof(TrackedModel.Closed)
                && ReferenceEquals(tracker.Configure(typeof(TrackedModel)).PersistTriggers, typed.PersistTriggers);
        });
        await Task.CompletedTask;
    }

    /// <summary>Creates the typed configuration of the test model.</summary>
    /// <param name="tracker">Receives the tracker.</param>
    /// <param name="store">Receives the store.</param>
    /// <returns>The configuration.</returns>
    private static TrackingConfiguration<TrackedModel> NewTriggerConfiguration(out Tracker tracker, out MemoryStore store)
    {
        store = new();
        tracker = new(store);
        return tracker.Configure(new TrackingRequest<TrackedModel>());
    }
}
