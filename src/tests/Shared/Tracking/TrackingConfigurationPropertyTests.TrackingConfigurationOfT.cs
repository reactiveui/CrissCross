// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Configuration;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Configuration;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Configuration;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Configuration;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>TrackingConfiguration</c>.</summary>
public sealed partial class TrackingConfigurationPropertyTests
{
    /// <summary>The longest generated name.</summary>
    private const int LongestNameForTrackingConfigurationOfT = 10;

    /// <summary>The storage name the tests use.</summary>
    private const string NamedForTrackingConfigurationOfT = "named";

    /// <summary>The callbacks that see the object when it is saved and restored.</summary>
    private const int CallbacksWhenSaved = 4;

    /// <summary>Generates names.</summary>
    private static readonly Gen<string> NamesForTrackingConfigurationOfT = Gen.String[Gen.Char.AlphaNumeric, 1, LongestNameForTrackingConfigurationOfT];

    /// <summary>Verifies every typed identifier overload builds the storage key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Id_BuildsTheStorageKeyForTrackingConfigurationOfT()
    {
        Gen.Select(NamesForTrackingConfigurationOfT, NamesForTrackingConfigurationOfT, Drawn.Of).Sample(static (id, space) =>
        {
            var typed = NewConfigurationForTrackingConfigurationOfT(out _, out _);
            var model = new TrackedModel { Title = id };
            var type = $"[{typeof(TrackedModel)}]";
            _ = typed.Id(static target => target.Title!);
            var plain = typed.GetStoreId(model) == type + id;
            _ = typed.Id(static target => target.Title!, space);
            var spaced = typed.GetStoreId(model) == $"{type}{space}.{id}";
            _ = typed.Id(static target => target.Title!, space, false);
            return plain && spaced && typed.GetStoreId(model) == $"{space}.{id}";
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the typed callbacks and condition receive the tracked object.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Callbacks_ReceiveTheTrackedObject()
    {
        Gen.Select(Gen.Int, Gen.Bool, Drawn.Of).Sample(static (width, allowed) =>
        {
            var typed = NewConfigurationForTrackingConfigurationOfT(out var tracker, out var store);
            var seen = 0;
            Func<object, bool> anything = static _ => true;
            _ = typed.CanPersist(anything);
            _ = typed.Property(NamedForTrackingConfigurationOfT, static model => model.Width, static (model, value) => model.Width = value)
                .CanPersist(model => allowed && model.Width == width)
                .WhenPersistingProperty((model, _) => seen += model.Width == width ? 1 : 0)
                .WhenPersisted(model => seen += model.Width == width ? 1 : 0)
                .WhenApplyingProperty((model, data) => seen += data.Property == NamedForTrackingConfigurationOfT && model is not null ? 1 : 0)
                .WhenAppliedState(model => seen += model is null ? 0 : 1);
            var target = new TrackedModel { Width = width };
            tracker.Persist(target);
            tracker.Apply(target);
            return store.Writes == (allowed ? 1 : 0) && seen == (allowed ? CallbacksWhenSaved : 1);
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies tracking through the typed configuration takes part in global saves until stopped.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Track_TakesPartInGlobalSaves()
    {
        Gen.Int.Sample(static width =>
        {
            var typed = NewConfigurationForTrackingConfigurationOfT(out var tracker, out var store);
            _ = typed.Property(NamedForTrackingConfigurationOfT, static model => model.Width, static (model, value) => model.Width = value);
            var model = new TrackedModel();
            typed.Track(model);
            model.Width = width;
            tracker.PersistAll();
            var saved = store.Writes == 1 && Equals(store.Saved[nameof(TrackedModel)][NamedForTrackingConfigurationOfT], width);
            tracker.StopTracking(model);
            tracker.PersistAll();
            return saved && store.Writes == 1;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the untyped contract names the entry and runs its callbacks like the typed members.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UntypedContract_NamesAndCallsBack() =>
        await Assert.That(static () => Gen.String[Gen.Char.AlphaNumeric, 1, 8].Sample(
            static name =>
            {
                var typed = NewConfigurationForTrackingConfigurationOfT(out var tracker, out _);
                ITrackingConfiguration configuration = typed;
                TrackedModel model = new() { Title = name };

                _ = configuration.Id(static target => ((TrackedModel)target).Title!);
                var full = configuration.GetStoreId(model).EndsWith(name, StringComparison.Ordinal);
                _ = configuration.Id(static target => ((TrackedModel)target).Title!, "space");
                var spaced = configuration.GetStoreId(model).Contains($"space.{name}", StringComparison.Ordinal);
                _ = configuration.Id(static target => ((TrackedModel)target).Title!, null, false);

                var calls = 0;
                _ = configuration.WhenAppliedState(_ => calls++);
                _ = configuration.WhenPersisted(_ => calls++);
                _ = configuration.WhenApplyingProperty(static (_, _) => { });
                _ = configuration.WhenPersistingProperty(static (_, _) => { });
                typed.StopTrackingTrigger = null;
                return full
                    && typed.StopTrackingTrigger is null
                    && spaced
                    && configuration.GetStoreId(model) == name
                    && ReferenceEquals(typed.Tracker, tracker)
                    && calls == 0;
            })).ThrowsNothing();

    /// <summary>Creates the typed configuration of the test model.</summary>
    /// <param name="tracker">Receives the tracker.</param>
    /// <param name="store">Receives the store.</param>
    /// <returns>The configuration.</returns>
    private static TrackingConfiguration<TrackedModel> NewConfigurationForTrackingConfigurationOfT(out Tracker tracker, out MemoryStore store)
    {
        store = new();
        tracker = new(store);
        return tracker.Configure(new TrackingRequest<TrackedModel>());
    }
}
