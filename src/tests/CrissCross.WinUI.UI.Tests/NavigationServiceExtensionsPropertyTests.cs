// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Extensions;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewPaneDisplayMode = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewPaneDisplayMode;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Extensions;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewPaneDisplayMode = CrissCross.WinUI.UI.Controls.NavigationViewPaneDisplayMode;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the pane display mode that <see cref="NavigationServiceExtensions"/> passes on.</summary>
public sealed class NavigationServiceExtensionsPropertyTests
{
    /// <summary>Like every other request, setting the mode needs a navigation control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetPaneDisplayMode_WithoutAControl_Throws()
    {
        var service = new NavigationService(new TestPageProvider(null));

        await Assert.That(() => service.SetPaneDisplayMode(NavigationViewPaneDisplayMode.Top)).Throws<ArgumentNullException>();
    }

    /// <summary>Every mode reaches the control of the service, and the service is returned for chaining.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetPaneDisplayMode_PassesTheModeToTheControl()
    {
        var service = new NavigationService(new TestPageProvider(null));
        using var view = new NavigationView();
        service.SetNavigationControl(view);

        await Assert.That(await UiProperty.Sample(
            () => view,
            Gen.OneOf(
                Gen.Const(NavigationViewPaneDisplayMode.Left),
                Gen.Const(NavigationViewPaneDisplayMode.LeftMinimal),
                Gen.Const(NavigationViewPaneDisplayMode.Top)),
            (target, mode) =>
                ReferenceEquals(service.SetPaneDisplayMode(mode), service)
                && target.PaneDisplayMode == mode)).IsTrue();
    }
}
