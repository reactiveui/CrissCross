// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.Extensions.Logging.Abstractions;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Configuration;
using CrissCross.Reactive.WinUI.UI.Storage;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Configuration;
using CrissCross.WinUI.UI.Storage;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Configuration;
using CrissCross.Reactive.WPF.UI.Storage;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Storage;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the settings tracker.</summary>
public sealed partial class TrackerPropertyTests
{
    /// <summary>The longest generated title.</summary>
    private const int LongestTitle = 12;

    /// <summary>Generates titles.</summary>
    private static readonly Gen<string> Titles = Gen.String[Gen.Char.AlphaNumeric, 0, LongestTitle];

    /// <summary>Verifies the constructors keep the store and the replaceable properties keep their values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_KeepsTheStoreAndLogger()
    {
        var store = new MemoryStore();
        var tracker = new Tracker(store);
        var kept = ReferenceEquals(tracker.Store, store) && ReferenceEquals(tracker.Logger, NullLogger.Instance);
        IStore replacement = new MemoryStore();
        tracker.Store = replacement;
        tracker.Logger = NullLogger.Instance;

        await Assert.That(kept && ReferenceEquals(tracker.Store, replacement)).IsTrue();
        await Assert.That(new Tracker().Store is JsonFileStore).IsTrue();
        await Assert.That(new JsonFileStore().FolderPath.Length).IsGreaterThan(0);
    }

    /// <summary>Verifies saved values come back for a new object with the same key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Persist_ThenApply_RestoresTheValues()
    {
        Gen.Select(Gen.Int, Titles, Drawn.Of).Sample(static (width, title) =>
        {
            var tracker = CreateTracker(out _);
            var saved = new TrackedModel { Width = width, Title = title };
            tracker.Persist(saved);
            var restored = new TrackedModel();
            tracker.Apply(restored);
            return restored.Width == width && restored.Title == title;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies a tracked object saves on its event and on every global save until tracking stops.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Track_SavesOnEventsUntilStopped()
    {
        Gen.Select(Gen.Int, Gen.Int, Drawn.Of).Sample(static (first, second) =>
        {
            var tracker = CreateTracker(out var store);
            var model = new TrackedModel();
            tracker.Track(model);
            model.Width = first;
            model.RaiseChanged();
            var onEvent = Equals(store.Saved[nameof(TrackedModel)][nameof(TrackedModel.Width)], first);
            model.Width = second;
            tracker.PersistAll();
            var onAll = Equals(store.Saved[nameof(TrackedModel)][nameof(TrackedModel.Width)], second);
            tracker.StopTracking(model);
            var writes = store.Writes;
            model.RaiseChanged();
            tracker.PersistAll();
            tracker.StopTracking(model);
            return onEvent && onAll && store.Writes == writes && model.ChangedSubscribers == 0;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies a file another process holds does not break the event that saves, while a direct save reports it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Track_WhenTheStoreCannotWrite_KeepsTheEventAlive()
    {
        var tracker = CreateTracker(out var store);
        var model = new TrackedModel();
        tracker.Track(model);
        store.Failure = new IOException("The file is in use.");

        await Assert.That(model.RaiseChanged).ThrowsNothing();
        await Assert.That(tracker.PersistAll).Throws<IOException>();
    }

    /// <summary>Verifies a fault in the store that is not about its file reaches the code that raised the event.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Track_WhenTheStoreFailsForAnotherReason_ReportsIt()
    {
        var tracker = CreateTracker(out var store);
        var model = new TrackedModel();
        tracker.Track(model);
        store.Failure = new InvalidOperationException("The store is broken.");

        await Assert.That(model.RaiseChanged).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies the close event ends tracking.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Track_StopsOnTheStopEvent()
    {
        var tracker = CreateTracker(out var store);
        var model = new TrackedModel();
        tracker.Track(model);
        model.RaiseClosed();
        var writes = store.Writes;
        model.RaiseChanged();
        tracker.PersistAll();

        await Assert.That(store.Writes).IsEqualTo(writes);
    }

    /// <summary>Verifies a derived type starts from the configuration of its base type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Configure_DerivedType_CopiesTheBaseConfiguration()
    {
        Gen.Int.Sample(static width =>
        {
            var tracker = CreateTracker(out var store);
            var derived = tracker.Configure(typeof(DerivedTrackedModel));
            var model = new DerivedTrackedModel { Width = width };
            tracker.Track(model);
            model.RaiseChanged();
            model.RaiseClosed();
            var writes = store.Writes;
            model.RaiseChanged();
            return derived.TargetType == typeof(DerivedTrackedModel)
                && derived.TrackedProperties.ContainsKey(nameof(TrackedModel.Width))
                && writes == 1
                && store.Writes == writes;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies a type and an object each keep one configuration.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Configure_ReturnsTheSameConfiguration()
    {
        var tracker = CreateTracker(out _);
        var model = new TrackedModel();
        var byType = tracker.Configure(typeof(TrackedModel));

        await Assert.That(ReferenceEquals(tracker.Configure(typeof(TrackedModel)), byType)).IsTrue();
        await Assert.That(ReferenceEquals(tracker.Configure(model), byType)).IsTrue();
        await Assert.That(ReferenceEquals(tracker.Configure(model), byType)).IsTrue();
        await Assert.That(tracker.Configure(new TrackingRequest<TrackedModel>()).TargetType).IsEqualTo(typeof(TrackedModel));
        await Assert.That(tracker.Configure(new object()).TrackedProperties.Count).IsEqualTo(0);
    }

    /// <summary>Verifies an object that configures itself does not change the configuration of its type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Configure_SelfConfiguringObject_GetsItsOwnCopy()
    {
        var tracker = new Tracker(new MemoryStore());
        ITrackingAware aware = new SelfConfiguringModel();
        var configuration = tracker.Configure(aware);

        await Assert.That(configuration.TrackedProperties.ContainsKey(SelfConfiguringModel.OwnName)).IsTrue();
        await Assert.That(tracker.Configure(typeof(SelfConfiguringModel)).TrackedProperties.Count).IsEqualTo(0);
    }

    /// <summary>Verifies forgetting removes one saved object or all of them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Forget_RemovesSavedValues()
    {
        var tracker = CreateTracker(out var store);
        var model = new TrackedModel();
        tracker.Persist(model);
        tracker.Forget(model);
        var removedByObject = store.Saved.Count == 0;
        tracker.Persist(model);
        tracker.Forget(nameof(TrackedModel));
        var removedById = store.Saved.Count == 0;
        tracker.Persist(model);
        tracker.ForgetAll();

        await Assert.That(removedByObject && removedById && store.Saved.Count == 0).IsTrue();
    }

    /// <summary>Verifies restoring the defaults ignores the saved values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyDefaults_WritesTheDefaults()
    {
        Gen.Select(Gen.Int, Gen.Int, Drawn.Of).Sample(static (standard, current) =>
        {
            var tracker = new Tracker(new MemoryStore());
            _ = tracker.Configure(typeof(TrackedModel)).Property<TrackedModel, int>(nameof(TrackedModel.Width), static model => model.Width, static (model, value) => model.Width = value, standard);
            var model = new TrackedModel { Width = current };
            tracker.Persist(model);
            tracker.ApplyDefaults(model);
            return model.Width == standard;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies an object tracked many times is saved once by a save of everything.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PersistAll_SavesEachTrackedObjectOnce()
    {
        const int Times = 5;
        var tracker = CreateTracker(out _);
        var kept = new TrackedModel();
        var saves = 0;
        _ = tracker.Configure((object)kept).WhenPersisted(_ => saves++);
        for (var i = 0; i < Times; i++)
        {
            tracker.Track(kept);
        }

        tracker.PersistAll();

        await Assert.That(saves).IsEqualTo(1);
    }

    /// <summary>
    /// Verifies a new store, as after a restart, reads tracked properties back as their types, because the tracker says
    /// which types they are.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_AfterARestart_RestoresTrackedTypes()
    {
        Gen.Enum<DayOfWeek>().Sample(
            static day =>
            {
                var folder = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
                try
                {
                    CreateDayTracker(folder).Persist(new DayModel { Day = day });
                    var restored = new DayModel();
                    CreateDayTracker(folder).Apply(restored);
                    return restored.Day == day;
                }
                finally
                {
                    Directory.Delete(folder, true);
                }
            },
            iter: 20,
            threads: 1);
        await Task.CompletedTask;
    }

    /// <summary>Creates a tracker over a folder that saves a model's day.</summary>
    /// <param name="folder">The folder.</param>
    /// <returns>The tracker.</returns>
    private static Tracker CreateDayTracker(string folder)
    {
        var tracker = new Tracker(new JsonFileStore(folder));
        _ = tracker.Configure(typeof(DayModel)).Property<DayModel, DayOfWeek?>(nameof(DayModel.Day), static model => model.Day, static (model, value) => model.Day = value);
        return tracker;
    }

    /// <summary>Creates a tracker that saves the model's width and title on its events.</summary>
    /// <param name="store">Receives the store.</param>
    /// <returns>The tracker.</returns>
    private static Tracker CreateTracker(out MemoryStore store)
    {
        store = new();
        var tracker = new Tracker(store);
        var configuration = tracker.Configure(typeof(TrackedModel));
        _ = configuration.Property<TrackedModel, int>(nameof(TrackedModel.Width), static model => model.Width, static (model, value) => model.Width = value);
        _ = configuration.Property<TrackedModel, string?>(nameof(TrackedModel.Title), static model => model.Title, static (model, value) => model.Title = value);
        _ = configuration.PersistOn<TrackedModel>(nameof(TrackedModel.Changed), TrackedModel.OnChanged)
            .StopTrackingOn<TrackedModel>(nameof(TrackedModel.Closed), TrackedModel.OnClosed);
        return tracker;
    }
}
