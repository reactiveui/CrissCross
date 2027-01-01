// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>StoredTypes</c>.</summary>
public sealed class StoredTypesTests
{
    /// <summary>A type added again, or as its nullable form, is still found by name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_KeepsOneNameForAType()
    {
        var types = new StoredTypes();

        types.Add(typeof(int?));
        types.Add(typeof(int));

        await Assert.That(types.Find(typeof(int).AssemblyQualifiedName!)).IsEqualTo(typeof(int));
    }
}
