// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.WPF.Test;
using CrissCross.WPF.Test.Views;

namespace CrissCross.WPF.Examples.Tests.WpfExample;

/// <summary>Checks the second window of the <c>CrissCross.WPF</c> example.</summary>
public sealed class SecondWindowTests
{
    /// <summary>The window opens on the first view and navigates to the main view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_OpensTheFirstViewAndNavigates()
    {
        // The main window's view model registers the views both windows show.
        _ = new MainWindowViewModel();
        SecondWindow window = new();
        try
        {
            window.Show();
            await Assert.That(await OnScreen.Shows<FirstView>(window.NavigationFrame)).IsTrue();

            window.NavigateToView(new NavigationKeyRequest<MainViewModel>());
            await Assert.That(await OnScreen.Shows<MainView>(window.NavigationFrame)).IsTrue();
        }
        finally
        {
            window.Close();
        }
    }
}
