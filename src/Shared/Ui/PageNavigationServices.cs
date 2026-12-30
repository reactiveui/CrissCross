// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Page = Microsoft.UI.Xaml.Controls.Page;

namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
using Page = Microsoft.UI.Xaml.Controls.Page;

namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
using Page = System.Windows.Controls.Page;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI;
#else
using Page = System.Windows.Controls.Page;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI;
#endif

/// <summary>Registers the services that page navigation in a hosted application needs.</summary>
internal static class PageNavigationServices
{
    /// <summary>Sets the configuration folder and registers the host, page, theme, task bar, navigation and window services.</summary>
    /// <typeparam name="TWindow">The main window.</typeparam>
    /// <typeparam name="TPage">The first page.</typeparam>
    /// <param name="hostBuilder">The builder that receives the registrations.</param>
    /// <returns>The same builder.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IHostBuilder AddTo<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TWindow, TPage>(
        IHostBuilder hostBuilder)
        where TWindow : Window, INavigationWindow
        where TPage : Page =>
        hostBuilder
            .ConfigureAppConfiguration(static c => c.SetBasePath(Path.GetDirectoryName(AppContext.BaseDirectory)!))
            .ConfigureServices(static services =>
                services
                    .AddHostedService<ApplicationHostService<TWindow, TPage>>() // App Host
                    .AddSingleton<IPageService, PageService>() // Page resolver service
                    .AddSingleton<IThemeService, ThemeService>() // Theme manipulation
                    .AddSingleton<ITaskBarService, TaskBarService>() // TaskBar manipulation
                    .AddSingleton<INavigationService, NavigationService>() // Window-independent navigation
                    .AddSingleton<INavigationWindow, TWindow>());
}
