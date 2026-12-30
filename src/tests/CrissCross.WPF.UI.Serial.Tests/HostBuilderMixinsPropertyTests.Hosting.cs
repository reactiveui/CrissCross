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

/// <summary>Checks <c>HostBuilderMixins</c>.</summary>
public sealed partial class HostBuilderMixinsPropertyTests
{
    /// <summary>Verifies the host builder gains the hosting services for either style of navigation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostBuilder_RegistersTheServices()
    {
        var pages = Host.CreateDefaultBuilder();
        var models = Host.CreateDefaultBuilder();
        await Assert.That(pages.ConfigureCrissCrossForPageNavigation(new PageNavigationRegistration<HostedWindow, Page>()))
            .IsSameReferenceAs(pages);
        await Assert.That(models.ConfigureCrissCrossForViewModelNavigation(
                new ViewModelNavigationRegistration<NavigationWindow, ModelForHosting>()))
            .IsSameReferenceAs(models);

        // The services are only added once the host is built.
        using var pageHost = pages.Build();
        using var modelHost = models.Build();
        await Assert.That(pageHost.Services.GetService(typeof(IThemeService))).IsTypeOf<ThemeService>();
        await Assert.That(pageHost.Services.GetService(typeof(INavigationService))).IsTypeOf<NavigationService>();
        await Assert.That(modelHost.Services.GetService(typeof(ITaskBarService))).IsTypeOf<TaskBarService>();
        await Assert.That(modelHost.Services.GetService(typeof(INavigationService))).IsNull();
    }

    /// <summary>A window the host looks for.</summary>
    [DebuggerDisplay("HostedWindow")]
    public sealed class HostedWindow : Window, INavigationWindow
    {
        /// <inheritdoc/>
        public Controls.INavigationView GetNavigation() => null!;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Navigate(Type pageType) => false;

        /// <inheritdoc/>
        public void SetServiceProvider(IServiceProvider serviceProvider)
        {
        }

        /// <inheritdoc/>
        public void SetPageService(IPageService pageService)
        {
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ShowWindow() => Show();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void CloseWindow() => Close();
    }

    /// <summary>A view model.</summary>
    private sealed class ModelForHosting : RxObject;
}
