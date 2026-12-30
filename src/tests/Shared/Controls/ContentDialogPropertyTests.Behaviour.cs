// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;
using Border = Microsoft.UI.Xaml.Controls.Border;
using Button = CrissCross.Reactive.WinUI.UI.Controls.Button;
using ContentDialog = CrissCross.Reactive.WinUI.UI.Controls.ContentDialog;
using ContentDialogButtonClickEventArgs = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogButtonClickEventArgs;
using ContentDialogClosedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogClosedEventArgs;
using ContentDialogClosingEventArgs = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogClosingEventArgs;
using ContentDialogResult = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogResult;
using MissingPresenterException = System.InvalidOperationException;
using Size = Windows.Foundation.Size;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;
using Border = Microsoft.UI.Xaml.Controls.Border;
using Button = CrissCross.WinUI.UI.Controls.Button;
using ContentDialog = CrissCross.WinUI.UI.Controls.ContentDialog;
using ContentDialogButtonClickEventArgs = CrissCross.WinUI.UI.Controls.ContentDialogButtonClickEventArgs;
using ContentDialogClosedEventArgs = CrissCross.WinUI.UI.Controls.ContentDialogClosedEventArgs;
using ContentDialogClosingEventArgs = CrissCross.WinUI.UI.Controls.ContentDialogClosingEventArgs;
using ContentDialogResult = CrissCross.WinUI.UI.Controls.ContentDialogResult;
using MissingPresenterException = System.InvalidOperationException;
using Size = Windows.Foundation.Size;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using MissingPresenterException = System.InvalidOperationException;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using MissingPresenterException = System.InvalidOperationException;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks showing, closing and sizing of <c>ContentDialog</c>.</summary>
public sealed partial class ContentDialogPropertyTests
{
    /// <summary>Verifies each button maps to its result, reports the click and closes the dialog.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Buttons_CloseTheDialogWithTheirResult()
    {
        foreach (var button in Enum.GetValues<ContentDialogButton>())
        {
            await Assert.That(await ClosesWith(button)).IsTrue();
        }
    }

    /// <summary>Verifies every result given to <c>Hide</c> is returned, unless a handler cancels the closing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Hide_ReturnsTheResultUnlessCancelled()
    {
        foreach (var result in Enum.GetValues<ContentDialogResult>())
        {
            await Assert.That(await Hides(result)).IsTrue();
        }
    }

    /// <summary>Verifies showing needs a presenter, and cancelling the token ends the display.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAsync_EndsWhenCancelled()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var lonely = new ContentDialog();
            var refused = false;
            try
            {
                _ = await lonely.ShowAsync();
            }
            catch (InvalidOperationException)
            {
                refused = true;
            }

            var presenter = new ContentPresenter();
            var dialog = new ContentDialog(presenter);
            var closed = 0;
            dialog.Closed += (_, args) => closed += args.Result == ContentDialogResult.None ? 1 : 0;
            using var cancellation = new CancellationTokenSource();
            var showing = dialog.ShowAsync(cancellation.Token);
            var shown = ReferenceEquals(presenter.Content, dialog);
            await cancellation.CancelAsync();
            try
            {
                _ = await showing;
                return false;
            }
            catch (OperationCanceledException)
            {
                return refused && shown && closed == 1 && presenter.Content is null;
            }
        }
    }

    /// <summary>Verifies the service shows dialogs in the presenter it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContentDialogService_ShowsInItsPresenter()
    {
        var service = new ContentDialogService();
        var dialog = new ContentDialog();
        var refused = 0;
        try
        {
            _ = await service.ShowAsync(dialog, CancellationToken.None);
        }
        catch (MissingPresenterException)
        {
            refused++;
        }

        var presenter = new ContentPresenter();
        service.SetContentPresenter(presenter);
        var showing = service.ShowAsync(dialog, CancellationToken.None);
        var shown = ReferenceEquals(presenter.Content, dialog) && ReferenceEquals(service.GetContentPresenter(), presenter);
        dialog.Hide(ContentDialogResult.Secondary);
        var result = await showing;
        await Assert.That(refused == 1 && shown && result == ContentDialogResult.Secondary).IsTrue();
    }

    /// <summary>Shows a dialog and presses one of its buttons.</summary>
    /// <param name="button">The button.</param>
    /// <returns>True when the dialog closed with the button's result.</returns>
    private static async Task<bool> ClosesWith(ContentDialogButton button)
    {
        var dialog = new ContentDialog(new ContentPresenter());
        var clicked = false;
        dialog.ButtonClicked += (_, args) => clicked = args.Button == button;
        var showing = dialog.ShowAsync();
        ((ICommand)dialog.TemplateButtonCommand).Execute(button);
        var result = await showing;
        var expected = button switch
        {
            ContentDialogButton.Primary => ContentDialogResult.Primary,
            ContentDialogButton.Secondary => ContentDialogResult.Secondary,
            _ => ContentDialogResult.None,
        };
        return clicked && result == expected;
    }

    /// <summary>Shows a dialog, cancels one close and lets the next through.</summary>
    /// <param name="result">The result to close with.</param>
    /// <returns>True when only the second close finished the display.</returns>
    private static async Task<bool> Hides(ContentDialogResult result)
    {
        var dialog = new ExposedContentDialog(new ContentPresenter());
        var cancel = true;
        dialog.Closing += (_, args) => args.Cancel = cancel;
        var showing = dialog.ShowAsync();
        dialog.Hide(result);
        var held = !dialog.ExposedTcs!.Task.IsCompleted;
        cancel = false;
        dialog.Hide(result);
        return held && await showing == result;
    }
}
