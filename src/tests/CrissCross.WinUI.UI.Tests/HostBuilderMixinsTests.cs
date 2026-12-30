// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Checks <c>HostBuilderMixins</c>.</summary>
public sealed class HostBuilderMixinsTests
{
    /// <summary>Both styles of navigation add their services to the host.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ConfigureCrissCross_AddsTheServices()
    {
        var pages = Registered(static builder => builder.ConfigureCrissCrossForPageNavigation(
            new PageNavigationRegistration<ApplicationHostServiceTests.HostWindow, Page>()));
        var models = Registered(static builder => builder.ConfigureCrissCrossForViewModelNavigation(
            new ViewModelNavigationRegistration<NavigationWindow, HostViewModel>()));

        await Assert.That(pages).Contains(typeof(INavigationWindow));
        await Assert.That(pages).Contains(typeof(IPageService));
        await Assert.That(pages).Contains(typeof(IThemeService));
        await Assert.That(models).Contains(typeof(INavigationHostWindow));
        await Assert.That(models).Contains(typeof(ITaskBarService));
        await Assert.That(models).DoesNotContain(typeof(INavigationService));
    }

    /// <summary>Builds a host and lists the services that were registered.</summary>
    /// <param name="configure">Adds the services under test.</param>
    /// <returns>The service types.</returns>
    private static List<Type> Registered(Func<IHostBuilder, IHostBuilder> configure)
    {
        var services = new List<Type>();
        var builder = configure(new HostBuilder()).ConfigureServices((_, collection) =>
        {
            foreach (var service in collection)
            {
                services.Add(service.ServiceType);
            }
        });
        using var host = builder.Build();
        return services;
    }

    /// <summary>The view model the service would open.</summary>
    private sealed class HostViewModel : RxObject;
}
