// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how a <see cref="Tracker"/> treats a type derived from one with registered accessors.</summary>
public sealed class TrackerTests
{
    /// <summary>The identifier of the settings.</summary>
    private const string Id = "derived";

    /// <summary>The name of the saved value.</summary>
    private const string Count = "Count";

    /// <summary>The saved value.</summary>
    private const int SavedCount = 7;

    /// <summary>A derived type with nothing of its own is restored and saved as its base type is.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Track_DerivedTypeWithoutAccessors_UsesTheBaseAccessors()
    {
        Register();
        var store = new MemoryStore();
        store.SetData(Id, new Dictionary<string, object?> { [Count] = SavedCount });
        var settings = new DerivedSettings();

        new Tracker(store).Track(settings);
        var restored = settings.Total;
        settings.Total = 0;
        settings.Change();

        await Assert.That(restored).IsEqualTo(SavedCount);
        await Assert.That(store.Saved[Id][Count]).IsEqualTo(0);
    }

    /// <summary>A derived type of an already configured type keeps one save trigger for each event.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Configure_DerivedTypeOfAConfiguredType_DoesNotRepeatItsTriggers()
    {
        Register();
        var tracker = new Tracker(new MemoryStore());
        var basis = tracker.Configure(typeof(BaseSettings));

        var derived = tracker.Configure(typeof(DerivedSettings));

        await Assert.That(basis.PersistTriggers.Count).IsEqualTo(1);
        await Assert.That(derived.PersistTriggers.Count).IsEqualTo(1);
        await Assert.That(derived.TrackedProperties.Keys).Contains(Count);
    }

    /// <summary>Registers the accessors of the base type, as the source generator does.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Register() =>
        TrackedTypeRegistry.Register(
            typeof(BaseSettings),
            new(
                static _ => Id,
                [
                    new TrackedPropertyAccessor(
                        Count,
                        typeof(int),
                        static target => ((BaseSettings)target).Total,
                        static (target, value) => ((BaseSettings)target).Total = (int)value!,
                        false,
                        null),
                ],
                [
                    TrackedEventAccessor.Create<BaseSettings>(
                        "Changed",
                        static (target, action) =>
                        {
                            EventHandler handler = (_, _) => action();
                            target.Changed += handler;
                            return ReactiveUI.Primitives.Disposables.Scope.Create(new Subscription(target, handler), static state => state.Target.Changed -= state.Handler);
                        }),
                ],
                []));

    /// <summary>A handler attached to some settings.</summary>
    /// <param name="Target">The settings.</param>
    /// <param name="Handler">The handler.</param>
    private readonly record struct Subscription(BaseSettings Target, EventHandler Handler);

    /// <summary>Settings with registered accessors.</summary>
    private class BaseSettings
    {
        /// <summary>Raised to save the settings.</summary>
        internal event EventHandler? Changed;

        /// <summary>Gets or sets the saved value.</summary>
        internal int Total { get; set; }

        /// <summary>Raises <see cref="Changed"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Change() => Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Settings derived by a user, with no accessors of their own.</summary>
    private sealed class DerivedSettings : BaseSettings;
}
