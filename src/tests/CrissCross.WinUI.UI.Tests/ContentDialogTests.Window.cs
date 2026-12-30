// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using ContentDialog = CrissCross.Reactive.WinUI.UI.Controls.ContentDialog;
using ContentDialogResult = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogResult;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ContentDialog = CrissCross.WinUI.UI.Controls.ContentDialog;
using ContentDialogResult = CrissCross.WinUI.UI.Controls.ContentDialogResult;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="ContentDialog"/> while a presenter shows it.</summary>
public sealed partial class ContentDialogTests
{
    /// <summary>Each button closes the dialog with its result and tells the handlers.</summary>
    /// <param name="part">The part of the button.</param>
    /// <param name="expected">What the dialog reports.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("PART_PrimaryButton", "Primary Primary Primary")]
    [Arguments("PART_SecondaryButton", "Secondary Secondary Secondary")]
    [Arguments("PART_CloseButton", "Close None None")]
    public async Task Buttons_CloseTheDialog(string part, string expected)
    {
        var seen = string.Empty;
        var presenter = new ContentPresenter();
        await TestWindow.Show(presenter, async () =>
        {
            var dialog = Make(presenter);
            var opened = false;
            ContentDialogButton? clicked = null;
            ContentDialogResult? closed = null;
            dialog.Opened += (_, _) => opened = true;
            dialog.ButtonClicked += (_, args) => clicked = args.Button;
            dialog.Closed += (_, args) => closed = args.Result;
            var shown = dialog.ShowAsync();
            _ = await TestWindow.WaitUntil(() => opened && TestWindow.Find<Microsoft.UI.Xaml.Controls.Button>(dialog, part) is not null);
            Click.Part(dialog, part);
            var result = await shown;
            seen = $"{clicked} {result} {closed}";
        });

        await Assert.That(seen).IsEqualTo(expected);
    }

    /// <summary>A handler can keep the dialog open, the token cancels it, and it opens only with a free presenter.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ShowAsync_CanBeKeptOpenAndCancelled()
    {
        var seen = string.Empty;
        var presenter = new ContentPresenter();
        await TestWindow.Show(presenter, async () =>
        {
            var refused = await Refused(new());
            var dialog = Make(presenter);
            dialog.IsFooterVisible = false;
            var keep = true;
            dialog.Closing += (_, args) => args.Cancel = keep;
            List<Controls.ContentDialogResult> reported = [];
            dialog.Closed += (_, args) => reported.Add(args.Result);
            using var source = new CancellationTokenSource();
            var shown = dialog.ShowAsync(source.Token);
            var second = await Refused(dialog);
            var sized = await TestWindow.WaitUntil(() => dialog.DialogWidth > 0 && dialog.DialogHeight > 0);
            dialog.Hide();
            var stayed = !shown.IsCompleted;
            await source.CancelAsync();
            var cancelled = false;
            try
            {
                _ = await shown;
            }
            catch (OperationCanceledException)
            {
                cancelled = true;
            }

            keep = false;
            var again = dialog.ShowAsync();
            _ = await TestWindow.WaitUntil(() => dialog.IsLoaded);
            dialog.Hide(ContentDialogResult.Primary);
            var answer = await again;
            seen = $"{refused} {second} {sized} {stayed} {cancelled} {answer} {presenter.Content is null} {string.Join(',', reported)}";
        });

        await Assert.That(seen).IsEqualTo("True True True True True Primary True None,Primary");
    }

    /// <summary>Makes a dialog with all three buttons.</summary>
    /// <param name="presenter">The presenter that shows it.</param>
    /// <returns>The dialog.</returns>
    private static ContentDialog Make(ContentPresenter presenter) => new(presenter)
    {
        Title = "Title",
        Content = "Content",
        PrimaryButtonText = "Yes",
        SecondaryButtonText = "No",
        CloseButtonText = "Cancel",
    };

    /// <summary>Gets whether a dialog refuses to open.</summary>
    /// <param name="dialog">The dialog.</param>
    /// <returns>True if it refused.</returns>
    private static async Task<bool> Refused(ContentDialog dialog)
    {
        try
        {
            _ = await dialog.ShowAsync();
        }
        catch (InvalidOperationException)
        {
            return true;
        }

        return false;
    }
}
