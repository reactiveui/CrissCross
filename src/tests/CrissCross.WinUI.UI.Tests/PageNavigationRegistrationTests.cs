// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>PageNavigationRegistration</c>.</summary>
public sealed class PageNavigationRegistrationTests
{
    /// <summary>The registration reports the types it was made with.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task EventDataAndRegistrations_ReportTheirParts()
    {
        var page = new PageNavigationRegistration<string, int>();

        await Assert.That(page.WindowType == typeof(string) && page.PageType == typeof(int)).IsTrue();
    }
}
