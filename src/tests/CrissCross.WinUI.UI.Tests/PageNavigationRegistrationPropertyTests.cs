// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using NativePage = Microsoft.UI.Xaml.Controls.Page;
using PageNavigationRegistration = CrissCross.Reactive.WinUI.UI.PageNavigationRegistration<CrissCross.Reactive.WinUI.UI.Controls.FluentWindow, Microsoft.UI.Xaml.Controls.Page>;
using Window1 = CrissCross.Reactive.WinUI.UI.Controls.FluentWindow;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NativePage = Microsoft.UI.Xaml.Controls.Page;
using PageNavigationRegistration = CrissCross.WinUI.UI.PageNavigationRegistration<CrissCross.WinUI.UI.Controls.FluentWindow, Microsoft.UI.Xaml.Controls.Page>;
using Window1 = CrissCross.WinUI.UI.Controls.FluentWindow;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>PageNavigationRegistration</c>.</summary>
public sealed class PageNavigationRegistrationPropertyTests
{
    /// <summary>A registration names the window and the page of its type arguments.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowTypeAndPageType_AreTheTypeArguments() =>
        await Assert.That(static () => Gen.Int[1, 3].Sample(static _ =>
        {
            var registration = new PageNavigationRegistration();
            return registration.WindowType == typeof(Window1) && registration.PageType == typeof(NativePage);
        })).ThrowsNothing();
}
