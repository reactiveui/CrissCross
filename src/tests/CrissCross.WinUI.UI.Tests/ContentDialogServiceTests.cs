// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using ContentDialog = CrissCross.Reactive.WinUI.UI.Controls.ContentDialog;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using ContentDialog = CrissCross.WinUI.UI.Controls.ContentDialog;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ContentDialogService</c>.</summary>
public sealed partial class ContentDialogServiceTests
{
    /// <summary>The dialog service gives its presenter to a dialog, and refuses one that has another.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ContentDialogService_ShowsInItsPresenter()
    {
        var seen = string.Empty;
        var presenter = new ContentPresenter();
        await TestWindow.Show(presenter, async () =>
        {
            var service = new ContentDialogService();
            var refused = 0;
            try
            {
                _ = service.GetContentPresenter();
            }
            catch (InvalidOperationException)
            {
                refused++;
            }

            service.SetContentPresenter(presenter);
            try
            {
                _ = await service.ShowAsync(new(new()), CancellationToken.None);
            }
            catch (InvalidOperationException)
            {
                refused++;
            }

            var dialog = new ContentDialog { CloseButtonText = "Close" };
            var shown = service.ShowAsync(dialog, CancellationToken.None);
            var same = ReferenceEquals(dialog.ContentPresenter, presenter) && ReferenceEquals(service.GetContentPresenter(), presenter);
            dialog.Hide();
            seen = $"{refused} {same} {await shown}";
        });

        await Assert.That(seen).IsEqualTo("2 True None");
    }
}
