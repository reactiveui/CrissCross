// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using CsCheck;
using Microsoft.Extensions.Hosting;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>Page</c>.</summary>
public sealed class PagePropertyTests
{
    /// <summary>Verifies the registrations name their types.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Registrations_NameTheirTypes()
    {
        var page = new PageNavigationRegistration<Window, Page>();
        var model = new ViewModelNavigationRegistration<NavigationWindow, Model>();
        await Assert.That(page.WindowType).IsEqualTo(typeof(Window));
        await Assert.That(page.PageType).IsEqualTo(typeof(Page));
        await Assert.That(model.WindowType).IsEqualTo(typeof(NavigationWindow));
        await Assert.That(model.ViewModelType).IsEqualTo(typeof(Model));
        await Assert.That(new PageNavigationRequest<Page>().PageType).IsEqualTo(typeof(Page));
    }

    /// <summary>A view model.</summary>
    public sealed class Model : RxObject;
}
