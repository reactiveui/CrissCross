// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.IO;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using CsCheck;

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

/// <summary>Checks <c>Tracker</c>.</summary>
public sealed partial class TrackerPropertyTests
{
    /// <summary>The width restored when nothing is saved.</summary>
    private const int Fallback = 17;

    /// <summary>The name the width is saved under.</summary>
    private const string WidthName = "Width";

    /// <summary>The event that saves.</summary>
    private const string SaveEvent = "Changed";

    /// <summary>The event that stops tracking.</summary>
    private const string StopEvent = "Closed";

    /// <summary>The name the saved value is stored under.</summary>
    private const string KeyForTrackingAccessor = "place";

    /// <summary>Verifies tracked delegates save on the event, restore later and stop on the closing event.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Delegates_SaveRestoreAndStop()
    {
        Gen.Select(Gen.Int, Gen.String.Null(), Gen.Bool, Drawn.Of).Sample(static (width, title, typed) =>
        {
            var store = new MemoryStore();
            var tracker = new Tracker(store);
            Configure(tracker, typed);
            var model = new TrackedModel { Width = width + 1, Title = "before" };
            tracker.Track(model);
            var defaulted = model.Width == Fallback && model.Title == "before";
            model.Width = width;
            model.Title = title;
            model.RaiseChanged();
            var restored = new TrackedModel();
            tracker.Apply(restored);
            model.RaiseClosed();
            var released = model.ChangedSubscribers == 0;
            var writes = store.Writes;
            model.RaiseChanged();
            return defaulted && restored.Width == width && restored.Title == title && released && store.Writes == writes;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies missing delegates are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingDelegates_AreRefused()
    {
        var configuration = new Tracker(new MemoryStore()).Configure(new TrackingRequest<TrackedModel>());

        await Assert.That(() => configuration.Property(WidthName, null!, static (TrackedModel m, int v) => m.Width = v))
            .Throws<ArgumentNullException>();
        await Assert.That(() => configuration.Property(WidthName, static m => m.Width, null!, 0)).Throws<ArgumentNullException>();
        await Assert.That(() => configuration.PersistOn(SaveEvent, default(Func<TrackedModel, Action, IDisposable>)!)).Throws<ArgumentNullException>();
        await Assert.That(() => configuration.StopTrackingOn(StopEvent, default(Func<TrackedModel, Action, IDisposable>)!)).Throws<ArgumentNullException>();
        await Assert.That(() => configuration.Property(WidthName, static m => m.Width, static (m, v) => m.Width = v, default(JsonTypeInfo<int>)!))
            .Throws<ArgumentNullException>();
    }

    /// <summary>Verifies a property given type information is saved and restored with it, with no type allowed by hand.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedProperties_SaveAndRestoreWithTheirTypeInformation()
    {
        Gen.Select(Gen.Int, Gen.String, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (number, name, typed, withDefault) =>
            {
                var folder = Path.Combine(Path.GetTempPath(), $"crisscross{Guid.NewGuid():N}");
                try
                {
                    var place = new Place(number, name);
                    Place fallback = new(number + 1, "fallback");
                    var saving = new Tracker(new JsonFileStore(folder));
                    ConfigurePlace(saving, typed, withDefault, fallback);
                    var model = new PlaceHolder();
                    saving.Track(model);
                    var defaulted = model.Place == (withDefault ? fallback : null);
                    model.Place = place;
                    saving.Persist(model);
                    var loading = new Tracker(new JsonFileStore(folder));
                    ConfigurePlace(loading, typed, withDefault, fallback);
                    var restored = new PlaceHolder();
                    loading.Apply(restored);

                    // The camel case names show the type information wrote the value.
                    var written = Array.Exists(Directory.GetFiles(folder), static file => File.ReadAllText(file).Contains("\"number\"", StringComparison.Ordinal));
                    return defaulted && written && restored.Place == place;
                }
                finally
                {
                    Directory.Delete(folder, true);
                }
            },
            iter: 25);
        await Task.CompletedTask;
    }

    /// <summary>Tracks the place of a holder with its type information.</summary>
    /// <param name="tracker">The tracker.</param>
    /// <param name="typed">Whether to use the typed configuration.</param>
    /// <param name="withDefault">Whether to give a default.</param>
    /// <param name="fallback">The default.</param>
    private static void ConfigurePlace(Tracker tracker, bool typed, bool withDefault, Place fallback)
    {
        _ = tracker.Configure(new TrackingRequest<PlaceHolder>()).Id(static _ => "holder");
        if (typed)
        {
            var generic = tracker.Configure(new TrackingRequest<PlaceHolder>());
            _ = withDefault
                ? generic.Property(KeyForTrackingAccessor, static h => h.Place, static (h, v) => h.Place = v, fallback, PlaceContext.Default.Place!)
                : generic.Property(KeyForTrackingAccessor, static h => h.Place, static (h, v) => h.Place = v, PlaceContext.Default.Place!);
            return;
        }

        var untyped = tracker.Configure(typeof(PlaceHolder));
        _ = withDefault
            ? untyped.Property<PlaceHolder, Place?>(KeyForTrackingAccessor, static h => h.Place, static (h, v) => h.Place = v, fallback, PlaceContext.Default.Place!)
            : untyped.Property<PlaceHolder, Place?>(KeyForTrackingAccessor, static h => h.Place, static (h, v) => h.Place = v, PlaceContext.Default.Place!);
    }

    /// <summary>Tracks the width and title of the model, through either kind of configuration.</summary>
    /// <param name="tracker">The tracker.</param>
    /// <param name="typed">Whether to use the typed configuration.</param>
    private static void Configure(Tracker tracker, bool typed)
    {
        if (typed)
        {
            _ = tracker.Configure(new TrackingRequest<TrackedModel>())
                .Property(WidthName, static m => m.Width, static (m, v) => m.Width = v, Fallback)
                .Property("Title", static m => m.Title, static (m, v) => m.Title = v)
                .PersistOn(SaveEvent, OnChanged)
                .StopTrackingOn(StopEvent, OnClosed);
            return;
        }

        var configuration = tracker.Configure(typeof(TrackedModel));
        _ = configuration.Property<TrackedModel, int>(WidthName, static m => m.Width, static (m, v) => m.Width = v, Fallback);
        _ = configuration.Property<TrackedModel, string?>("Title", static m => m.Title, static (m, v) => m.Title = v);
        _ = configuration.PersistOn<TrackedModel>(SaveEvent, OnChanged);
        _ = configuration.StopTrackingOn<TrackedModel>(StopEvent, OnClosed);
    }

    /// <summary>Runs an action each time a model changes.</summary>
    /// <param name="model">The model.</param>
    /// <param name="action">The action.</param>
    /// <returns>What stops it.</returns>
    private static IDisposable OnChanged(TrackedModel model, Action action)
    {
        EventHandler handler = (_, _) => action();
        model.Changed += handler;
        return Scope.Create(new Subscription(model, handler), static state => state.Model.Changed -= state.Handler);
    }

    /// <summary>Runs an action when a model closes.</summary>
    /// <param name="model">The model.</param>
    /// <param name="action">The action.</param>
    /// <returns>What stops it.</returns>
    private static IDisposable OnClosed(TrackedModel model, Action action)
    {
        EventHandler handler = (_, _) => action();
        model.Closed += handler;
        return Scope.Create(new Subscription(model, handler), static state => state.Model.Closed -= state.Handler);
    }

    /// <summary>A handler attached to a model.</summary>
    /// <param name="Model">The model.</param>
    /// <param name="Handler">The handler.</param>
    private readonly record struct Subscription(TrackedModel Model, EventHandler Handler);

    /// <summary>The type information of <see cref="Place"/>.</summary>
    [JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
    [JsonSerializable(typeof(Place))]
    internal sealed partial class PlaceContext : JsonSerializerContext;

    /// <summary>Something with a place to save.</summary>
    internal sealed class PlaceHolder
    {
        /// <summary>Gets or sets the place.</summary>
        public Place? Place { get; set; }
    }

    /// <summary>A type of the application's own.</summary>
    /// <param name="Number">A number.</param>
    /// <param name="Name">A name.</param>
    [DebuggerDisplay("Place: {Name}")]
    internal sealed record Place(int Number, string Name);
}
