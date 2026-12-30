// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the registry of generated accessors.</summary>
public sealed class TrackedTypeRegistryPropertyTests
{
    /// <summary>The largest number of operations in a sequence.</summary>
    private const int MaximumSteps = 20;

    /// <summary>Checks the registry answers with the latest accessors for each exact type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TrackedTypes_KeepTheLatestAccessors()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 2], Gen.Bool, Drawn.Of).Array[0, MaximumSteps], static steps =>
        {
            Type[] types = [typeof(TrackedTypeRegistryPropertyTests), typeof(Uri), typeof(Version)];
            var model = new Dictionary<Type, TrackedTypeAccessors>();
            foreach (var type in types)
            {
                if (TrackedTypeRegistry.TryGet(type, out var existing))
                {
                    model[type] = existing;
                }
            }

            foreach (var (index, register) in steps)
            {
                var type = types[index];
                if (register)
                {
                    var accessors = new TrackedTypeAccessors(null, [], [], []);
                    TrackedTypeRegistry.Register(type, accessors);
                    model[type] = accessors;
                }

                var found = TrackedTypeRegistry.TryGet(type, out var actual);
                if (found != model.TryGetValue(type, out var expected) || !ReferenceEquals(actual, expected))
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the nearest lookup answers with the closest registered type below the one already covered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NearestLookup_TakesTheClosestRegisteredTypeBelowTheCoveredOne()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 2], Gen.Int[0, 3], Drawn.Of), static drawn =>
        {
            var (start, stop) = drawn;

            // Only the middle and the root of this chain are ever registered.
            Type[] chain = [typeof(FileNotFoundException), typeof(IOException), typeof(SystemException)];
            TrackedTypeAccessors?[] registered = [null, new(null, [], [], []), new(null, [], [], [])];
            for (var index = 1; index < chain.Length; index++)
            {
                TrackedTypeRegistry.Register(chain[index], registered[index]!);
            }

            var inheritedFrom = stop < chain.Length ? chain[stop] : null;
            TrackedTypeAccessors? expected = null;
            for (var index = start; index < chain.Length && index != stop && expected is null; index++)
            {
                expected = registered[index];
            }

            var found = TrackedTypeRegistry.TryGetNearest(chain[start], inheritedFrom, out var actual);
            return found == (expected is not null) && ReferenceEquals(actual, expected);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks registering and finding require a type, and registering requires accessors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullArguments_AreRejected()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.OptionalText, static id =>
        {
            var accessors = new TrackedTypeAccessors(_ => id, [], [], []);
            return Nulls.Rejected(() => TrackedTypeRegistry.Register(null!, accessors), Nulls.Type)
                && Nulls.Rejected(static () => TrackedTypeRegistry.Register(typeof(TrackedTypeRegistryPropertyTests), null!), Nulls.Accessors)
                && Nulls.Rejected(static () => _ = TrackedTypeRegistry.TryGet(null!, out _), Nulls.Type)
                && Nulls.Rejected(static () => _ = TrackedTypeRegistry.TryGetNearest(null!, null, out _), Nulls.Type);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
