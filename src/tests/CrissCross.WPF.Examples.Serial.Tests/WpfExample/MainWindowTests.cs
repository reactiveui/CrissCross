// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.WPF.Test;
using CrissCross.WPF.Test.Views;

namespace CrissCross.WPF.Examples.Tests.WpfExample;

/// <summary>Checks the main window of the <c>CrissCross.WPF</c> example.</summary>
public sealed class MainWindowTests
{
    /// <summary>The window opens on the browser view and navigates to the main view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_OpensTheFirstViewAndNavigates()
    {
        MainWindow window = new();
        try
        {
            window.Show();
            await Assert.That(await OnScreen.Shows<BrowserView>(window.NavigationFrame)).IsTrue();

            window.NavigateToView(new NavigationKeyRequest<MainViewModel>());
            await Assert.That(await OnScreen.Shows<MainView>(window.NavigationFrame)).IsTrue();
        }
        finally
        {
            window.Close();
        }
    }
}
