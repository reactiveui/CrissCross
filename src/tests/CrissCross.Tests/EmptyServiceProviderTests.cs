// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>EmptyServiceProvider</c>.</summary>
public sealed class EmptyServiceProviderTests
{
    /// <summary>Checks the empty provider resolves no service.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Instance_ResolvesNothing() =>
        await Assert.That(EmptyServiceProvider.Instance.GetService(typeof(string))).IsNull();
}
