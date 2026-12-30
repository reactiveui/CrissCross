// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Configuration;
using CrissCross.Reactive.WinUI.UI.Controls;
using HostedWindow = CrissCross.Reactive.WinUI.UI.Tests.ApplicationHostServiceTests.HostWindow;
using Page = Microsoft.UI.Xaml.Controls.Page;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Configuration;
using CrissCross.WinUI.UI.Controls;
using HostedWindow = CrissCross.WinUI.UI.Tests.ApplicationHostServiceTests.HostWindow;
using Page = Microsoft.UI.Xaml.Controls.Page;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Configuration;
using CrissCross.Reactive.WPF.UI.Controls;
using HostedWindow = CrissCross.Reactive.WPF.UI.Tests.HostBuilderMixinsPropertyTests.HostedWindow;
using Page = System.Windows.Controls.Page;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Controls;
using HostedWindow = CrissCross.WPF.UI.Tests.HostBuilderMixinsPropertyTests.HostedWindow;
using Page = System.Windows.Controls.Page;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>PageNavigationServices</c> added more than once.</summary>
public sealed class PageNavigationServicesPropertyTests
{
    /// <summary>The number of hosts built.</summary>
    private const int Hosts = 10;

    /// <summary>Verifies every addition gives the builder back and registers the window that was named.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddTo_RegistersTheWindowOncePerCall() =>
        await Assert.That(static () => Gen.Int[1, 3].Sample(
            static calls =>
            {
                var builder = new HostBuilder();
                var same = true;
                for (var i = 0; i < calls; i++)
                {
                    same &= ReferenceEquals(PageNavigationServices.AddTo<HostedWindow, Page>(builder), builder);
                }

                var windows = 0;
                using var host = builder
                    .ConfigureServices(services =>
                    {
                        foreach (var service in services)
                        {
                            windows += service.ServiceType == typeof(INavigationWindow) && service.ImplementationType == typeof(HostedWindow) ? 1 : 0;
                        }
                    })
                    .Build();
                return same && windows == calls;
            },
            iter: Hosts)).ThrowsNothing();
}
