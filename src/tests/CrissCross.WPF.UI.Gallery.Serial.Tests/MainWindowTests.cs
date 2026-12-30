// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Threading;
using CrissCross.WPF.UI.Gallery;
using CrissCross.WPF.UI.Gallery.ViewModels;
using CrissCross.WPF.UI.Gallery.Views;

namespace CrissCross.WPF.UI.Gallery.Tests;

/// <summary>Checks the main window of the gallery.</summary>
public sealed class MainWindowTests
{
    /// <summary>The window opens on the main view and navigates to the buttons page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_OpensTheFirstViewAndNavigates()
    {
        MainWindow window = new();
        try
        {
            window.Show();
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            await Assert.That(window.NavigationFrame.Content is MainView { IsVisible: true }).IsTrue();

            MainWindow.Navigation!.NavigateTo(new NavigationKeyRequest<ButtonsViewModel>(), "Buttons");
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            await Assert.That(window.NavigationFrame.Content is ButtonsView { IsVisible: true }).IsTrue();
        }
        finally
        {
            window.Close();
        }
    }
}
