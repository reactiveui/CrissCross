// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="RxObjectState"/>.</summary>
public sealed class RxObjectStateTests
{
    /// <summary>Checks changing the name keeps the same resources and leaves the original alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task With_DisplayName_KeepsResources()
    {
        var state = RxObjectOperations.CreateState();

        var renamed = state with { DisplayName = "name" };

        await Assert.That(state.DisplayName).IsNull();
        await Assert.That(renamed.DisplayName).IsEqualTo("name");
        await Assert.That(ReferenceEquals(renamed.Disposables, state.Disposables)).IsTrue();
    }

    /// <summary>Checks two states with the same parts are equal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Equals_SameParts_IsTrue()
    {
        using var disposables = new CompositeDisposable();

        RxObjectState first = new(disposables, "a");

        await Assert.That(first).IsEqualTo(new(disposables, "a"));
        await Assert.That(first).IsNotEqualTo(new(disposables, "b"));
    }
}
