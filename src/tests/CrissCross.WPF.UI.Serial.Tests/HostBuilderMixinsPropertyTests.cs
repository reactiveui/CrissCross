// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.Extensions.Hosting;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif
using Page = System.Windows.Controls.Page;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>HostBuilderMixins</c>.</summary>
public sealed partial class HostBuilderMixinsPropertyTests
{
    /// <summary>The hosts built, as each is a slow one.</summary>
    private const int Iterations = 6;

    /// <summary>Verifies both registrations return the builder given, and add the services of their style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConfigureCrissCross_AddsTheServicesOfItsStyle()
    {
        Gen.Bool.Sample(
            static byPage =>
            {
                var builder = Host.CreateDefaultBuilder();
                var configured = byPage
                    ? builder.ConfigureCrissCrossForPageNavigation(new PageNavigationRegistration<HostedWindow, Page>())
                    : builder.ConfigureCrissCrossForViewModelNavigation(new ViewModelNavigationRegistration<NavigationWindow, Model>());
                using var host = builder.Build();
                return ReferenceEquals(configured, builder)
                    && host.Services.GetService(typeof(IThemeService)) is ThemeService
                    && host.Services.GetService(typeof(INavigationService)) is NavigationService == byPage;
            },
            iter: Iterations,
            threads: 1);
        await Task.CompletedTask;
    }

    /// <summary>A view model.</summary>
    private sealed class Model : RxObject;
}
