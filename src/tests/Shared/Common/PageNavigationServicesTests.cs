// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using HostedWindow = CrissCross.Reactive.WinUI.UI.Tests.ApplicationHostServiceTests.HostWindow;
using Page = Microsoft.UI.Xaml.Controls.Page;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using HostedWindow = CrissCross.WinUI.UI.Tests.ApplicationHostServiceTests.HostWindow;
using Page = Microsoft.UI.Xaml.Controls.Page;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using HostedWindow = CrissCross.Reactive.WPF.UI.Tests.HostBuilderMixinsPropertyTests.HostedWindow;
using Page = System.Windows.Controls.Page;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using HostedWindow = CrissCross.WPF.UI.Tests.HostBuilderMixinsPropertyTests.HostedWindow;
using Page = System.Windows.Controls.Page;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks what <c>PageNavigationServices</c> registers.</summary>
public sealed class PageNavigationServicesTests
{
    /// <summary>The builder is returned, and building the host registers the navigation services for the window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddTo_RegistersTheNavigationServices()
    {
        var builder = new HostBuilder();
        var registered = new Dictionary<Type, Type?>();

        var returned = PageNavigationServices.AddTo<HostedWindow, Page>(builder);
        using var host = returned
            .ConfigureServices(services =>
            {
                foreach (var service in services)
                {
                    registered[service.ServiceType] = service.ImplementationType;
                }
            })
            .Build();

        await Assert.That(ReferenceEquals(returned, builder)).IsTrue();
        await Assert.That(registered[typeof(IPageService)]).IsEqualTo(typeof(PageService));
        await Assert.That(registered[typeof(IThemeService)]).IsEqualTo(typeof(ThemeService));
        await Assert.That(registered[typeof(INavigationWindow)]).IsEqualTo(typeof(HostedWindow));
    }
}
