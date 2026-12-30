// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using NavigationWindow = CrissCross.Reactive.WinUI.NavigationWindow;
using Page = Microsoft.UI.Xaml.Controls.Page;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using NavigationWindow = CrissCross.WinUI.NavigationWindow;
using Page = Microsoft.UI.Xaml.Controls.Page;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the registrations of <c>HostBuilderMixins</c>.</summary>
public sealed class HostBuilderMixinsPropertyTests
{
    /// <summary>Each kind of navigation registers its own host, once for every time it is configured.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConfigureCrissCrossForPageNavigationAndConfigureCrissCrossForViewModelNavigation_RegisterTheirHosts() =>
        await Assert.That(static () => Gen.Bool.Array[1, 5].Sample(
            static pages =>
            {
                IHostBuilder builder = new HostBuilder();
                foreach (var page in pages)
                {
                    builder = page
                        ? builder.ConfigureCrissCrossForPageNavigation(new PageNavigationRegistration<ApplicationHostServiceTests.HostWindow, Page>())
                        : builder.ConfigureCrissCrossForViewModelNavigation(new ViewModelNavigationRegistration<NavigationWindow, HostViewModel>());
                }

                var windows = 0;
                var hosts = 0;
                _ = builder.ConfigureServices((_, services) =>
                {
                    foreach (var service in services)
                    {
                        windows += service.ServiceType == typeof(INavigationWindow) ? 1 : 0;
                        hosts += service.ServiceType == typeof(INavigationHostWindow) ? 1 : 0;
                    }
                });
                using var host = builder.Build();
                var pageCalls = Array.FindAll(pages, static page => page).Length;
                return windows == pageCalls && hosts == pages.Length - pageCalls;
            },
            iter: 25)).ThrowsNothing();

    /// <summary>A view model of a host.</summary>
    private sealed class HostViewModel : RxObject;
}
