// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Checks the value that holds a navigation host name.</summary>
public sealed class NavigationHostNameStateTests
{
    /// <summary>Checks a new state has no name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Default_HasNoName()
    {
        NavigationHostNameState state = default;

        await Assert.That(state.Name).IsNull();
        await Assert.That(state.IsGenerated).IsFalse();
    }
}
