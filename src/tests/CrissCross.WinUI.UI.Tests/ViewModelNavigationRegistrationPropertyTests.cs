// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using Model = CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeViewModel;
using ViewModelNavigationRegistration =
    CrissCross.Reactive.WinUI.UI.ViewModelNavigationRegistration<CrissCross.Reactive.WinUI.UI.Controls.FluentWindow, CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeViewModel>;
using Window1 = CrissCross.Reactive.WinUI.UI.Controls.FluentWindow;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Model = CrissCross.WinUI.UI.Controls.ReactiveTreeViewModel;
using ViewModelNavigationRegistration = CrissCross.WinUI.UI.ViewModelNavigationRegistration<CrissCross.WinUI.UI.Controls.FluentWindow, CrissCross.WinUI.UI.Controls.ReactiveTreeViewModel>;
using Window1 = CrissCross.WinUI.UI.Controls.FluentWindow;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ViewModelNavigationRegistration</c>.</summary>
public sealed class ViewModelNavigationRegistrationPropertyTests
{
    /// <summary>A registration names the window and the view model of its type arguments.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowTypeAndViewModelType_AreTheTypeArguments() =>
        await Assert.That(static () => Gen.Int[1, 3].Sample(static _ =>
        {
            var registration = new ViewModelNavigationRegistration();
            return registration.WindowType == typeof(Window1) && registration.ViewModelType == typeof(Model);
        })).ThrowsNothing();
}
