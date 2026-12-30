// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.WPF.Plot.Test;
using CrissCross.WPF.Plot.Test.ViewModels;
using CrissCross.WPF.Plot.Test.Views;

namespace CrissCross.WPF.Examples.Tests.PlotExample;

/// <summary>Checks the main window of the chart example.</summary>
public sealed class MainWindowTests
{
    /// <summary>The window opens on the chart view and navigates to it again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_OpensTheFirstViewAndNavigates()
    {
        using MainWindow window = new();
        try
        {
            window.Show();
            await Assert.That(await OnScreen.Shows<MainView>(window.NavigationFrame)).IsTrue();

            MainWindow.Navigation!.NavigateTo(new NavigationKeyRequest<MainViewModel>(), "Again");
            await Assert.That(await OnScreen.Shows<MainView>(window.NavigationFrame)).IsTrue();
        }
        finally
        {
            window.Close();
        }
    }
}
