// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Threading;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Test;
using CrissCross.WPF.UI.Test.Views;
using CrissCross.WPF.UI.Test.Views.Pages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CrissCross.WPF.Examples.Tests.PageNavigationExample;

/// <summary>Checks the main window of the page navigation example.</summary>
public sealed class MainWindowTests
{
    /// <summary>The host shows the window on the dashboard page, and the window navigates to the data page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_OpensTheFirstPageAndNavigates()
    {
        using var host = DemoHost.Create();
        await host.StartAsync();
        var window = (MainWindow)host.Services.GetRequiredService<INavigationWindow>();
        try
        {
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            await Assert.That(OnScreen.Find<DashboardPage>(window) is { IsVisible: true }).IsTrue();

            await Assert.That(window.Navigate(typeof(DataPage))).IsTrue();
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            await Assert.That(OnScreen.Find<DataPage>(window) is { IsVisible: true }).IsTrue();
        }
        finally
        {
            // Closing this window shuts the application down, which the executor does once the last test has run.
            window.Hide();
            await host.StopAsync();
        }
    }
}
