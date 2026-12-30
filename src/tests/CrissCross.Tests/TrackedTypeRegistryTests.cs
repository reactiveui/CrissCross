// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Checks which types the settings registry answers for.</summary>
public sealed class TrackedTypeRegistryTests
{
    /// <summary>Checks a derived type with no marked member finds its base type's accessors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryGetNearest_UnmarkedDerivedType_FindsItsBaseAccessors()
    {
        _ = TrackedTypeRegistry.TryGet(typeof(TrackedShape), out var expected);

        var found = TrackedTypeRegistry.TryGetNearest(new UnmarkedShape().GetType(), null, out var accessors);
        var covered = TrackedTypeRegistry.TryGetNearest(typeof(UnmarkedShape), typeof(TrackedShape), out var none);

        await Assert.That(found).IsTrue();
        await Assert.That(accessors).IsSameReferenceAs(expected);
        await Assert.That(covered).IsFalse();
        await Assert.That(none).IsNull();
    }

    /// <summary>Checks the exact lookup does not answer for a derived type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryGet_MatchesTheExactType()
    {
        await Assert.That(TrackedTypeRegistry.TryGet(typeof(TrackedShape), out _)).IsTrue();
        await Assert.That(TrackedTypeRegistry.TryGet(new UnmarkedShape().GetType(), out var accessors)).IsFalse();
        await Assert.That(accessors).IsNull();
    }

    /// <summary>A derived type with no attributes of its own.</summary>
    private sealed class UnmarkedShape : TrackedShape;
}
