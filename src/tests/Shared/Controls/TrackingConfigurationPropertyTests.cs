// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Linq.Expressions;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Configuration;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Configuration;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Configuration;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Configuration;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the configuration of a tracked type.</summary>
public sealed partial class TrackingConfigurationPropertyTests
{
    /// <summary>The longest generated name.</summary>
    private const int LongestName = 10;

    /// <summary>The storage name the tests use.</summary>
    private const string Named = "named";

    /// <summary>The number of times each state callback runs.</summary>
    private const int Twice = 2;

    /// <summary>Generates names.</summary>
    private static readonly Gen<string> Names = Gen.String[Gen.Char.AlphaNumeric, 1, LongestName];

    /// <summary>Verifies the storage key is built from the type, the namespace and the identifier.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Id_BuildsTheStorageKey()
    {
        Gen.Select(Names, Names, Drawn.Of).Sample(static (id, space) =>
        {
            var model = new TrackedModel { Title = id };
            var configuration = NewConfiguration(out _);
            var defaultKey = configuration.GetStoreId(model) == nameof(TrackedModel);
            var type = $"[{typeof(TrackedModel)}]";
            _ = configuration.Id(static target => ((TrackedModel)target).Title!);
            var typed = configuration.GetStoreId(model) == type + id;
            _ = configuration.Id(static target => ((TrackedModel)target).Title!, space);
            var spaced = configuration.GetStoreId(model) == $"{type}{space}.{id}";
            _ = configuration.Id(static target => ((TrackedModel)target).Title!, null, false);
            return defaultKey && typed && spaced && configuration.GetStoreId(model) == id;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies an object without an identifier has an empty key when nothing else is part of it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Id_WithoutAnIdentifier_IsEmpty()
    {
        var configuration = NewConfiguration(out _).Id(static target => ((TrackedModel)target).Title!, null, false);

        await Assert.That(configuration.GetStoreId(new TrackedModel())).IsEqualTo(string.Empty);
    }

    /// <summary>Verifies the save condition decides whether anything is written.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CanPersist_DecidesWhetherToSave()
    {
        Gen.Bool.Sample(static allowed =>
        {
            var configuration = NewConfiguration(out var store);
            _ = configuration.CanPersist(_ => allowed);
            configuration.Persist(new TrackedModel());
            return store.Writes == (allowed ? 1 : 0);
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the property callbacks can change or cancel values and the state callbacks run.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Callbacks_ChangeAndCancelValues()
    {
        Gen.Select(Gen.Int, Gen.Int, Gen.Bool, Drawn.Of).Sample(static (stored, replacement, cancel) =>
        {
            var configuration = NewConfiguration(out var store);
            _ = configuration.Property<TrackedModel, int>(Named, static model => model.Width, static (model, value) => model.Width = value);
            var persisted = 0;
            var applied = 0;
            _ = configuration.WhenPersisted(_ => persisted++);
            _ = configuration.WhenAppliedState(_ => applied++);
            var model = new TrackedModel { Width = stored };
            configuration.Persist(model);
            _ = configuration.WhenPersistingProperty((_, data) =>
            {
                if (!cancel)
                {
                    return;
                }

                data.CancelOperation();
            });
            model.Width = replacement;
            configuration.Persist(model);
            var kept = Equals(store.Saved[nameof(TrackedModel)][Named], cancel ? stored : replacement);

            _ = configuration.WhenApplyingProperty((_, data) => data.ReplaceValue(stored));
            var changed = new TrackedModel();
            configuration.Apply(changed);
            _ = configuration.WhenApplyingProperty(static (_, data) => data.CancelOperation());
            var untouched = new TrackedModel { Width = replacement };
            configuration.Apply(untouched);
            return kept && changed.Width == stored && untouched.Width == replacement && persisted == Twice && applied == Twice;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies cancelling the save of a value that was never saved leaves it out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Persist_CancelledWithoutASavedValue_LeavesItOut()
    {
        var configuration = NewConfiguration(out var store);
        _ = configuration.Property<TrackedModel, int>(Named, static model => model.Width, static (model, value) => model.Width = value)
            .WhenPersistingProperty(static (_, data) => data.CancelOperation());
        configuration.Persist(new TrackedModel());

        await Assert.That(store.Saved[nameof(TrackedModel)].Count).IsEqualTo(0);
    }

    /// <summary>Verifies a property that fails does not stop the others being saved or restored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Persist_AndApply_ContinuePastAFailingProperty()
    {
        var configuration = NewConfiguration(out var store);
        configuration.TrackedProperties["broken"] = new(
            static _ => throw new NotSupportedException(),
            static (_, _) => throw new NotSupportedException(),
            false,
            null);
        _ = configuration.Property<TrackedModel, int>(Named, static model => model.Width, static (model, value) => model.Width = value);
        var model = new TrackedModel { Width = 1 };
        configuration.Persist(model);
        store.Saved[nameof(TrackedModel)]["broken"] = 1;
        var restored = new TrackedModel();
        configuration.Apply(restored);

        await Assert.That(restored.Width).IsEqualTo(1);
    }

    /// <summary>Verifies saved values are converted to the type of the property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_ChangesValuesToThePropertyType()
    {
        Gen.Int.Sample(static number =>
            Equals(TrackingConfiguration.Convert((long)number, Named, typeof(int)), number)
            && Equals(TrackingConfiguration.Convert((long)number, Named, typeof(int?)), number)
            && Equals(TrackingConfiguration.Convert(number, Named, typeof(int?)), number)
            && Equals(TrackingConfiguration.Convert(number.ToString(System.Globalization.CultureInfo.InvariantCulture), Named, typeof(int)), number)
            && Equals(TrackingConfiguration.Convert((long)(number & 1), Named, typeof(DayOfWeek)), (DayOfWeek)(number & 1))
            && Equals(TrackingConfiguration.Convert((long)(number & 1), Named, typeof(DayOfWeek?)), (DayOfWeek)(number & 1))
            && Equals(TrackingConfiguration.Convert(number, Named, typeof(object)), number)
            && Equals(TrackingConfiguration.Convert(number, Named, null), number));
        await Task.CompletedTask;
    }

    /// <summary>Verifies stored text is read with a decimal point, whatever the culture of the machine.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Convert_ReadsStoredTextTheSameInEveryCulture()
    {
        const double Stored = 1234.5D;
        await Assert.That(TrackingConfiguration.Convert("1234.5", Named, typeof(double))).IsEqualTo(Stored);
    }

    /// <summary>Verifies null is allowed only where the property can hold it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_AllowsNullOnlyWhereItFits()
    {
        await Assert.That(TrackingConfiguration.Convert(null, Named, typeof(int?))).IsNull();
        await Assert.That(TrackingConfiguration.Convert(null, Named, typeof(string))).IsNull();
        await Assert.That(TrackingConfiguration.Convert(null, Named, null)).IsNull();
        await Assert.That(static () => TrackingConfiguration.Convert(null, Named, typeof(int))).Throws<ArgumentException>();
    }

    /// <summary>Verifies the attributes on a type choose its key, properties, defaults and events.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Attributes_ConfigureTheType()
    {
        Gen.Select(Gen.Int, Gen.Int, Drawn.Of).Sample(static (height, depth) =>
        {
            var store = new MemoryStore();
            var tracker = new Tracker(store);
            var model = new AttributedModel();
            tracker.Track(model);
            var defaulted = model.Height == AttributedModel.DefaultHeight;
            model.Height = height;
            model.Depth = depth;
            model.RaiseSaved();
            var saved = store.Saved[model.Key];
            var written = Equals(saved[nameof(AttributedModel.Height)], height) && Equals(saved[nameof(AttributedModel.Depth)], depth);
            model.RaiseRetired();
            var writes = store.Writes;
            model.RaiseSaved();
            var restored = new AttributedModel();
            tracker.Apply(restored);
            return defaulted && written && store.Writes == writes && restored.Height == height && restored.Depth == depth;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the configuration reports its tracker and type and can be viewed as a typed one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AsGeneric_SharesTheSettings()
    {
        var tracker = new Tracker(new MemoryStore());
        var configuration = tracker.Configure(typeof(TrackedModel));
        var typed = configuration.AsGeneric(new TrackingRequest<TrackedModel>());

        await Assert.That(ReferenceEquals(configuration.Tracker, tracker)).IsTrue();
        await Assert.That(configuration.TargetType).IsEqualTo(typeof(TrackedModel));
        await Assert.That(ReferenceEquals(typed.TrackedProperties, configuration.TrackedProperties)).IsTrue();
    }

    /// <summary>Creates the configuration of the test model.</summary>
    /// <param name="store">Receives the store.</param>
    /// <returns>The configuration.</returns>
    private static TrackingConfiguration NewConfiguration(out MemoryStore store)
    {
        store = new();
        return new Tracker(store).Configure(typeof(TrackedModel));
    }
}
