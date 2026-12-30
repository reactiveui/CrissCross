// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.WPF.UI.CC_Nav.Test;
using CrissCross.WPF.UI.CC_Nav.Test.Views;

namespace CrissCross.WPF.Examples.Tests.CcNavExample;

/// <summary>Checks the main window of the breadcrumb navigation example.</summary>
public sealed class MainWindowTests
{
    /// <summary>The window opens on the main view and navigates to the first view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_OpensTheFirstViewAndNavigates()
    {
        MainWindow window = new();
        try
        {
            window.Show();
            await Assert.That(await OnScreen.Shows<MainView>(window.NavigationFrame)).IsTrue();

            MainWindow.Navigation!.NavigateTo(new NavigationKeyRequest<FirstViewModel>(), "First View");
            await Assert.That(await OnScreen.Shows<FirstView>(window.NavigationFrame)).IsTrue();
        }
        finally
        {
            window.Close();
        }
    }
}
