// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>NavigationKeyRequest</c>.</summary>
public sealed class NavigationKeyRequestTests
{
    /// <summary>Checks a key request names its type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Key_IsTheTypeArgument()
    {
        var key = new NavigationKeyRequest<TestNavigationViewModel>();

        await Assert.That(key.Key).IsEqualTo(typeof(TestNavigationViewModel));
    }
}
