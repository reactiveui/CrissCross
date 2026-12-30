// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.WPF.UI.Test.Models;
using CrissCross.WPF.UI.Test.ViewModels;
using CrissCross.WPF.UI.Test.Views;
using CrissCross.WPF.UI.Test.Views.Pages;

namespace CrissCross.WPF.UI.Test;

/// <summary>The host of the demo.</summary>
public static class DemoHost
{
    /// <summary>Builds the host with the window, the pages and their view models registered.</summary>
    /// <returns>The host, not started.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IHost Create() => Host.CreateDefaultBuilder()
        .ConfigureCrissCrossForPageNavigation(new PageNavigationRegistration<MainWindow, DashboardPage>())
        .ConfigureServices(
            static (context, services) =>
            {
                _ = services.AddSingleton<Tracker>();

                // Register Main window View Model.
                _ = services.AddSingleton<MainWindowViewModel>();

                // Views and ViewModels
                _ = services.AddSingleton<DashboardPage>().AddSingleton<DashboardViewModel>();
                _ = services.AddSingleton<DataPage>().AddSingleton<DataViewModel>();
                _ = services.AddSingleton<SettingsPage>().AddSingleton<SettingsViewModel>();
                _ = services.AddSingleton<LoginPage>().AddSingleton<LoginViewModel>();

                // Configuration
                _ = services.Configure<AppConfig>(context.Configuration.GetSection(nameof(AppConfig)));
            })
        .Build();
}
