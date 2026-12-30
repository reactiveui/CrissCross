// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Reactive.Tests;

/// <summary>Tests <see cref="ViewModelNavigatingEventArgs"/>.</summary>
public sealed class ViewModelNavigatingEventArgsTests
{
    /// <summary>Verifies mutable navigation event members retain assigned values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigatingEvent_CanCancelAndUpdateHost()
    {
        var navigation = new ViewModelNavigatingEventArgs(null, null, NavigationType.Refresh, null, "before");
        navigation.Cancel = true;
        navigation.HostName = "after";

        await Assert.That(navigation.Cancel).IsTrue();
        await Assert.That(navigation.HostName).IsEqualTo("after");
        await Assert.That(navigation.NavigationType).IsEqualTo(NavigationType.Refresh);
    }
}
