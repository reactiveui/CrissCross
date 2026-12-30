// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Threading;
using CrissCross.WPF.WebView2.Test;

namespace CrissCross.WPF.Examples.Tests.WebViewExample;

/// <summary>Checks the main window of the WebView2 example, which has one view and navigates only to web pages.</summary>
public sealed class MainWindowTests
{
    /// <summary>The window opens with its content on screen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_OpensTheWindow()
    {
        MainWindow window = new();
        try
        {
            window.Show();
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);

            await Assert.That(window.IsLoaded && window.Content is System.Windows.UIElement { IsVisible: true }).IsTrue();
        }
        finally
        {
            window.Close();
        }
    }
}
