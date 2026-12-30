// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Documents;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
using ContentDialog = CrissCross.Reactive.WinUI.UI.Controls.ContentDialog;
using FontIcon = CrissCross.Reactive.WinUI.UI.Controls.FontIcon;
using MissingPresenterException = System.InvalidOperationException;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;
using TextBlock = CrissCross.Reactive.WinUI.UI.Controls.TextBlock;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Documents;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
using ContentDialog = CrissCross.WinUI.UI.Controls.ContentDialog;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;
using MissingPresenterException = System.InvalidOperationException;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;
using TextBlock = CrissCross.WinUI.UI.Controls.TextBlock;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Documents;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using MissingPresenterException = System.InvalidOperationException;
using StackPanel = System.Windows.Controls.StackPanel;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Documents;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using MissingPresenterException = System.InvalidOperationException;
using StackPanel = System.Windows.Controls.StackPanel;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ContentDialogService</c>.</summary>
public sealed class ContentDialogServicePropertyTests
{
    /// <summary>A dialog service refuses to work without a presenter, or with a dialog of another presenter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContentDialogService_NeedsItsOwnPresenter()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var service = new ContentDialogService();
            var missing = false;
            try
            {
                _ = service.GetContentPresenter();
            }
            catch (MissingPresenterException)
            {
                missing = true;
            }

            service.SetContentPresenter(new());
            var dialog = new ContentDialog { ContentPresenter = new() };
            try
            {
                _ = service.ShowAsync(dialog, CancellationToken.None);
                return false;
            }
            catch (InvalidOperationException)
            {
                return missing;
            }
        }
    }
}
