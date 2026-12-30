// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Configuration;
using CrissCross.Reactive.WinUI.UI.Storage;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Configuration;
using CrissCross.WinUI.UI.Storage;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that settings configured with delegates are saved, restored and released.</summary>
public sealed partial class TrackingConfigurationPropertyTests
{
    /// <summary>The number of generated cases, each of which writes files.</summary>
    private const int Cases = 50;

    /// <summary>The subscriptions that stay while tracking goes on: one that saves and one that ends it.</summary>
    private const int Subscriptions = 2;

    /// <summary>The identifier of every subject.</summary>
    private const string Id = "subject";

    /// <summary>The store name of the number.</summary>
    private const string CountName = "Count";

    /// <summary>The store name of the text.</summary>
    private const string TitleName = "Title";

    /// <summary>The store name of the application's own value.</summary>
    private const string LayoutName = "Layout";

    /// <summary>The name of the event that saves.</summary>
    private const string ChangedName = "Changed";

    /// <summary>The name of the event that ends tracking.</summary>
    private const string ClosedName = "Closed";

    /// <summary>Generates texts that a settings file can hold.</summary>
    private static readonly Gen<string> Texts = Gen.Char[' ', '~'].Array[0, 20].Select(static characters => new string(characters));

    /// <summary>A saved number and text come back equal through both configurations, and the default stands in for none.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Property_RestoresWhatWasSaved() =>
        await Assert.That(static () => Gen.Select(Gen.Int, Texts, Gen.Int, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (count, title, fallback, save, typed) =>
            {
                using var folder = new TemporaryFolder();
                var first = new SettingsSubject { Count = count, Title = title };
                if (save)
                {
                    Configure(new(new JsonFileStore(folder.Path)), first, fallback, typed).Persist(first);
                }

                var second = new SettingsSubject();
                Configure(new(new JsonFileStore(folder.Path)), second, fallback, typed).Apply(second);
                return second.Count == (save ? count : fallback)
                    && second.Title == (save ? title : null);
            },
            iter: Cases,
            threads: 1)).ThrowsNothing();

    /// <summary>A value of the application's own type comes back equal when the property is given its type information.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Property_WithTypeInformation_RestoresWhatWasSaved() =>
        await Assert.That(static () => Gen.Select(Gen.Int, Texts, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (width, title, typed, withDefault) =>
            {
                using var folder = new TemporaryFolder();
                var layout = new SubjectLayout(width, title);
                var first = new SettingsSubject { Layout = layout };
                ConfigureLayout(new(new JsonFileStore(folder.Path)), first, typed, withDefault).Persist(first);
                var second = new SettingsSubject();
                ConfigureLayout(new(new JsonFileStore(folder.Path)), second, typed, withDefault).Apply(second);
                return second.Layout == layout;
            },
            iter: Cases,
            threads: 1)).ThrowsNothing();

    /// <summary>Each change event saves until the end event fires; after that nothing is saved and nothing stays subscribed.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task PersistOn_SavesUntilTrackingStops() =>
        await Assert.That(static () => Gen.Select(Gen.Int.Array[1, 6], Gen.Int[0, 6], Gen.Bool, Drawn.Of).Sample(
            static (values, closeAfter, typed) =>
            {
                using var folder = new TemporaryFolder();
                var store = new JsonFileStore(folder.Path);
                var tracker = new Tracker(store);
                var subject = new SettingsSubject();
                _ = ConfigureEvents(tracker, typed).Property<SettingsSubject, int>(CountName, static s => s.Count, static (s, v) => s.Count = v);
                tracker.Track(subject);
                int? expected = null;
                for (var index = 0; index < values.Length; index++)
                {
                    if (index == closeAfter)
                    {
                        subject.Close();
                    }

                    subject.Count = values[index];
                    subject.Change();
                    expected = index < closeAfter ? values[index] : expected;
                }

                var saved = store.GetData(tracker.Configure(subject).GetStoreId(subject));
                var kept = saved.TryGetValue(CountName, out var count) ? (int?)count : null;
                return kept == expected
                    && subject.HandlerCount == (closeAfter < values.Length ? 0 : Subscriptions);
            },
            iter: Cases,
            threads: 1)).ThrowsNothing();

    /// <summary>Disposing a subscription ends it, so the event no longer saves.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SubscribeDisposable_Disposed_NoLongerSaves()
    {
        using var folder = new TemporaryFolder();
        var tracker = new Tracker(new JsonFileStore(folder.Path));
        var subject = new SettingsSubject();
        var configuration = tracker.Configure(subject);
        _ = configuration.PersistOn<SettingsSubject>(ChangedName, SettingsSubject.SubscribeChanged);
        var runs = 0;

        var subscription = configuration.PersistTriggers[0].SubscribeDisposable(subject, () => runs++);
        subject.Change();
        subscription.Dispose();
        subscription.Dispose();
        subject.Change();

        await Assert.That(runs).IsEqualTo(1);
        await Assert.That(subject.HandlerCount).IsEqualTo(0);
    }

    /// <summary>Configures the number and the text of a subject.</summary>
    /// <param name="tracker">The tracker.</param>
    /// <param name="subject">The subject.</param>
    /// <param name="fallback">The default number.</param>
    /// <param name="typed">True to use the typed configuration.</param>
    /// <returns>The configuration.</returns>
    private static TrackingConfiguration Configure(Tracker tracker, SettingsSubject subject, int fallback, bool typed)
    {
        var configuration = tracker.Configure(subject);
        _ = configuration.Id(static _ => Id);
        if (typed)
        {
            _ = tracker.Configure(new TrackingRequest<SettingsSubject>())
                .Property(CountName, static s => s.Count, static (s, v) => s.Count = v, fallback)
                .Property(TitleName, static s => s.Title, static (s, v) => s.Title = v);
        }

        // The typed configuration belongs to the type, so the configuration of the subject copies it or is it.
        _ = configuration.Property<SettingsSubject, int>(CountName, static s => s.Count, static (s, v) => s.Count = v, fallback);
        _ = configuration.Property<SettingsSubject, string?>(TitleName, static s => s.Title, static (s, v) => s.Title = v);
        return configuration;
    }

    /// <summary>Configures the layout of a subject with its type information.</summary>
    /// <param name="tracker">The tracker.</param>
    /// <param name="subject">The subject.</param>
    /// <param name="typed">True to use the typed configuration.</param>
    /// <param name="withDefault">True to give a default.</param>
    /// <returns>The configuration.</returns>
    private static TrackingConfiguration ConfigureLayout(Tracker tracker, SettingsSubject subject, bool typed, bool withDefault)
    {
        var typeInfo = SubjectJsonContext.Default.SubjectLayout;
        if (typed)
        {
            var wrapper = tracker.Configure(new TrackingRequest<SettingsSubject>()).Id(static _ => Id);
            _ = withDefault
                ? wrapper.Property(LayoutName, static s => s.Layout, static (s, v) => s.Layout = v, new(0, string.Empty), typeInfo!)
                : wrapper.Property(LayoutName, static s => s.Layout, static (s, v) => s.Layout = v, typeInfo!);
            return tracker.Configure(subject);
        }

        var configuration = tracker.Configure(subject);
        _ = configuration.Id(static _ => Id);
        _ = withDefault
            ? configuration.Property<SettingsSubject, SubjectLayout?>(LayoutName, static s => s.Layout, static (s, v) => s.Layout = v, new(0, string.Empty), typeInfo!)
            : configuration.Property<SettingsSubject, SubjectLayout?>(LayoutName, static s => s.Layout, static (s, v) => s.Layout = v, typeInfo!);
        return configuration;
    }

    /// <summary>Configures the events that save and that end tracking.</summary>
    /// <param name="tracker">The tracker.</param>
    /// <param name="typed">True to use the typed configuration.</param>
    /// <returns>The configuration of the type.</returns>
    private static TrackingConfiguration ConfigureEvents(Tracker tracker, bool typed)
    {
        var configuration = tracker.Configure(typeof(SettingsSubject));
        _ = configuration.Id(static _ => Id);
        if (typed)
        {
            _ = tracker.Configure(new TrackingRequest<SettingsSubject>())
                .PersistOn(ChangedName, SettingsSubject.SubscribeChanged)
                .StopTrackingOn(ClosedName, SettingsSubject.SubscribeClosed);
            return configuration;
        }

        _ = configuration
            .PersistOn<SettingsSubject>(ChangedName, SettingsSubject.SubscribeChanged);
        _ = configuration.StopTrackingOn<SettingsSubject>(ClosedName, SettingsSubject.SubscribeClosed);
        return configuration;
    }
}
