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

/// <summary>Checks <c>ViewModelNavigationRegistration</c>.</summary>
public sealed class ViewModelNavigationRegistrationTests
{
    /// <summary>The registration reports the types it was made with.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task EventDataAndRegistrations_ReportTheirParts()
    {
        var viewModel = new ViewModelNavigationRegistration<int, string>();

        await Assert.That(viewModel.WindowType == typeof(int) && viewModel.ViewModelType == typeof(string)).IsTrue();
    }
}
