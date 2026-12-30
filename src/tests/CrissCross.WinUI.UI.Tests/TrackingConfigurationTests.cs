// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Configuration;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Configuration;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the options of a <see cref="Configuration.TrackingConfiguration{T}"/>.</summary>
public sealed partial class TrackingConfigurationTests
{
    /// <summary>The store name of the settings.</summary>
    private const string Id = "plain";

    /// <summary>The name of the width.</summary>
    private const string Width = nameof(TestPlainSettings.Width);

    /// <summary>The name of the count.</summary>
    private const string Count = nameof(TestPlainSettings.Count);

    /// <summary>The width before a change.</summary>
    private const double FirstWidth = 10D;

    /// <summary>The width after a change.</summary>
    private const double SecondWidth = 20D;

    /// <summary>A default for the width.</summary>
    private const double DefaultWidth = 5D;

    /// <summary>The store name can include the type and a namespace.</summary>
    /// <param name="name">The namespace.</param>
    /// <param name="includeType">Whether to include the type.</param>
    /// <param name="expected">The expected name, where an asterisk stands for the type.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(null, false, "plain")]
    [Arguments("page", false, "page.plain")]
    [Arguments(null, true, "[*]plain")]
    [Arguments("page", true, "[*]page.plain")]
    public async Task Id_CombinesTheParts(string? name, bool includeType, string expected)
    {
        var configuration = Create(new()).Id(static _ => Id, name, includeType);

        await Assert.That(configuration.GetStoreId(new TestPlainSettings()))
            .IsEqualTo(expected.Replace("*", typeof(TestPlainSettings).FullName, StringComparison.Ordinal));
    }

    /// <summary>Events that are chosen by name save the settings and end the tracking.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task PersistOn_SavesUntilTheStopEvent()
    {
        var store = new TestStore();
        var settings = new TestPlainSettings();
        Create(store)
            .PersistOn(nameof(TestPlainSettings.Changed), TestPlainSettings.SubscribeChanged)
            .StopTrackingOn(nameof(TestPlainSettings.Closed), TestPlainSettings.SubscribeClosed)
            .Track(settings);

        settings.Width = FirstWidth;
        settings.Change();
        settings.Close();
        settings.Width = SecondWidth;
        settings.Change();

        await Assert.That(store.Read(Id, Width)).IsEqualTo(FirstWidth);
    }

    /// <summary>Another object can save the settings.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task PersistOn_ListensToAnotherObject()
    {
        var store = new TestStore();
        var settings = new TestPlainSettings { Width = FirstWidth };
        var source = new TestPlainSettings();
        Create(store).PersistOn(nameof(TestPlainSettings.Changed), (_, save) => TestPlainSettings.SubscribeChanged(source, save)).Track(settings);

        settings.Change();
        await Assert.That(store.ListIds()).IsEmpty();

        source.Change();
        await Assert.That(store.Read(Id, Width)).IsEqualTo(FirstWidth);
    }

    /// <summary>Nothing is saved while the object does not allow it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CanPersist_DecidesWhetherToSave()
    {
        var store = new TestStore();
        var configuration = Create(store).CanPersist(static settings => settings.Count > 0);

        configuration.Tracker!.Persist(new TestPlainSettings());
        await Assert.That(store.ListIds()).IsEmpty();

        configuration.Tracker.Persist(new TestPlainSettings { Count = 1 });
        await Assert.That(store.Read(Id, Count)).IsEqualTo(1);
    }

    /// <summary>A cancelled value is not restored. The other values are.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task WhenApplyingProperty_CanCancelAValue()
    {
        var store = new TestStore();
        store.SetData(Id, new Dictionary<string, object?> { [Width] = SecondWidth, [Count] = 1 });
        var applied = 0;
        var settings = new TestPlainSettings { Width = FirstWidth };

        Create(store)
            .WhenApplyingProperty(static (_, operation) => CancelWidth(operation))
            .WhenAppliedState(_ => applied++)
            .Track(settings);

        await Assert.That(settings.Width).IsEqualTo(FirstWidth);
        await Assert.That(settings.Count).IsEqualTo(1);
        await Assert.That(applied).IsEqualTo(1);
    }

    /// <summary>A cancelled value keeps what was saved before.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task WhenPersistingProperty_CanCancelAValue()
    {
        var store = new TestStore();
        store.SetData(Id, new Dictionary<string, object?> { [Width] = FirstWidth, [Count] = 0 });
        var saved = 0;
        var configuration = Create(store)
            .WhenPersistingProperty(static (_, operation) => CancelWidth(operation))
            .WhenPersisted(_ => saved++);

        configuration.Tracker!.Persist(new TestPlainSettings { Width = SecondWidth, Count = 1 });

        await Assert.That(store.Read(Id, Width)).IsEqualTo(FirstWidth);
        await Assert.That(store.Read(Id, Count)).IsEqualTo(1);
        await Assert.That(saved).IsEqualTo(1);
    }

    /// <summary>A single setting can have its own name and a default.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Property_UsesTheNameAndTheDefault()
    {
        const string name = "Saved width";
        var store = new TestStore();
        var tracker = new Tracker(store);
        var configuration = tracker
            .Configure(new TrackingRequest<TestPlainSettings>())
            .Id(static _ => Id, null, false)
            .Property(name, static settings => settings.Width, static (settings, value) => settings.Width = value, DefaultWidth);
        var target = new TestPlainSettings();

        configuration.Track(target);
        await Assert.That(target.Width).IsEqualTo(DefaultWidth);

        target.Width = SecondWidth;
        tracker.Persist(target);
        await Assert.That(store.Read(Id, name)).IsEqualTo(SecondWidth);
    }

    /// <summary>A callback can save another value than the property has.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task WhenPersistingProperty_CanReplaceAValue()
    {
        var store = new TestStore();
        var configuration = Create(store)
            .WhenPersistingProperty(static (_, operation) =>
            {
                if (operation.Property == Width)
                {
                    operation.ReplaceValue(DefaultWidth);
                }
                else
                {
                    operation.CancelOperation();
                }
            });

        configuration.Tracker!.Persist(new TestPlainSettings { Width = SecondWidth, Count = 1 });

        await Assert.That(store.Read(Id, Width)).IsEqualTo(DefaultWidth);
        await Assert.That(store.GetData(Id).ContainsKey(Count)).IsFalse();
    }

    /// <summary>A saved value is converted to the type of the property.</summary>
    /// <param name="value">The saved value.</param>
    /// <param name="type">The type of the property.</param>
    /// <param name="expected">The expected value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(5L, typeof(int?), 5)]
    [Arguments(null, typeof(int?), null)]
    [Arguments(5L, typeof(DayOfWeek?), DayOfWeek.Friday)]
    [Arguments(5L, typeof(DayOfWeek), DayOfWeek.Friday)]
    [Arguments(5L, null, 5L)]
    public async Task Convert_ReadsNullableAndEnumValues(object? value, Type? type, object? expected) =>
        await Assert.That(Equals(Configuration.TrackingConfiguration.Convert(value, Count, type), expected)).IsTrue();

    /// <summary>A typed view and the shorter overloads configure the same tracking.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task UntypedConfiguration_HasTheSameOptions()
    {
        var tracker = new Tracker(new TestStore());
        var untyped = tracker.Configure(typeof(TestPlainSettings));
        var typed = untyped.AsGeneric(new TrackingRequest<TestPlainSettings>());
        var settings = new TestPlainSettings { Width = FirstWidth };
        _ = untyped.Id(static _ => Id, "page");

        await Assert.That(typed.Tracker).IsSameReferenceAs(tracker);
        await Assert.That(untyped.GetStoreId(settings)).IsEqualTo($"[{typeof(TestPlainSettings)}]page.{Id}");
    }

    /// <summary>Another object can end the tracking.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task StopTrackingOn_ListensToAnotherObject()
    {
        var store = new TestStore();
        var settings = new TestPlainSettings { Width = FirstWidth };
        var source = new TestPlainSettings();
        var configuration = new Tracker(store).Configure(typeof(TestPlainSettings));
        _ = configuration.Id(static _ => Id, null, false);
        _ = configuration.Property<TestPlainSettings, double>(Width, static target => target.Width, static (target, value) => target.Width = value);
        _ = configuration.PersistOn<TestPlainSettings>(nameof(TestPlainSettings.Changed), TestPlainSettings.SubscribeChanged);
        _ = configuration.StopTrackingOn<TestPlainSettings>(
            nameof(TestPlainSettings.Closed),
            (_, stop) => TestPlainSettings.SubscribeClosed(source, stop));
        configuration.Tracker!.Track(settings);
        source.Close();
        settings.Change();

        await Assert.That(store.ListIds()).IsEmpty();
    }

    /// <summary>Without tracked properties nothing is read, and a configuration without a store file still saves.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Apply_WithoutProperties_ReadsNothing()
    {
        var store = new TestStore();
        var configuration = new Tracker(store).Configure(new TrackingRequest<TestPlainSettings>()).Id(static _ => Id, null, false);
        var settings = new TestPlainSettings { Width = FirstWidth };
        store.SetData(Id, new Dictionary<string, object?> { [Width] = SecondWidth });

        configuration.Tracker!.Apply(settings);
        configuration.Tracker.ApplyDefaults(settings);

        await Assert.That(settings.Width).IsEqualTo(FirstWidth);
    }

    /// <summary>A failing write after an event is logged, not thrown at the object that raised it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task PersistOn_WithAFailingStore_DoesNotThrow()
    {
        var store = new TestStore { WriteFailure = new("full") };
        var settings = new TestPlainSettings { Width = FirstWidth };
        Create(store).PersistOn(nameof(TestPlainSettings.Changed), TestPlainSettings.SubscribeChanged).Track(settings);

        settings.Change();

        await Assert.That(store.ListIds()).IsEmpty();
    }

    /// <summary>A property that cannot be read is left out, also while the types of a settings file are allowed.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Apply_WithAPropertyThatCannotBeRead_RestoresTheOthers()
    {
        var folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("n"));
        try
        {
            var tracker = new Tracker(new Storage.JsonFileStore(folder));
            var configuration = tracker.Configure(new TrackingRequest<Unreadable>()).Id(static _ => Id, null, false);
            _ = configuration
                .Property(nameof(Unreadable.Total), static item => item.Total, static (item, value) => item.Total = value)
                .Property(nameof(Unreadable.Broken), static item => item.Broken, static (item, value) => item.Broken = value);
            var settings = new Unreadable { Total = 1 };
            tracker.Persist(settings);
            var restored = new Unreadable();
            tracker.Apply(restored);

            await Assert.That(restored.Total).IsEqualTo(1);
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    /// <summary>Cancels the operation on the width.</summary>
    /// <param name="operation">The operation.</param>
    private static void CancelWidth(PropertyOperationData operation)
    {
        if (operation.Property != Width)
        {
            return;
        }

        operation.CancelOperation();
    }

    /// <summary>Creates a configuration that saves the width and the count.</summary>
    /// <param name="store">The store.</param>
    /// <returns>The configuration.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static TrackingConfiguration<TestPlainSettings> Create(TestStore store) =>
        new Tracker(store)
            .Configure(new TrackingRequest<TestPlainSettings>())
            .Id(static _ => Id, null, false)
            .Property(Width, static settings => settings.Width, static (settings, value) => settings.Width = value)
            .Property(Count, static settings => settings.Count, static (settings, value) => settings.Count = value);

    /// <summary>Settings with a property that throws when it is read.</summary>
    private sealed class Unreadable
    {
        /// <summary>Gets or sets a count.</summary>
        public int Total { get; set; }

        /// <summary>Gets or sets a property that cannot be read.</summary>
        /// <exception cref="InvalidOperationException">Always, on reading.</exception>
        public int Broken
        {
            get => throw new InvalidOperationException("broken");
            set => Total = value;
        }
    }
}
