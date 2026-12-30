// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Extensions;
using Microsoft.UI.Xaml.Controls;
using ContentDialog = CrissCross.Reactive.WinUI.UI.Controls.ContentDialog;
using ContentDialogResult = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogResult;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Extensions;
using Microsoft.UI.Xaml.Controls;
using ContentDialog = CrissCross.WinUI.UI.Controls.ContentDialog;
using ContentDialogResult = CrissCross.WinUI.UI.Controls.ContentDialogResult;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Controls;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Controls;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>SimpleContentDialogCreateOptions</c> and the dialog shown from it.</summary>
public sealed class SimpleContentDialogCreateOptionsPropertyTests
{
    /// <summary>Verifies the values, copies and value equality.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Record_KeepsAndComparesItsValues()
    {
        Gen.Select(Gen.String, Gen.String, Gen.String, Gen.String, Gen.String, Drawn.Of).Sample(static (title, content, close, primary, secondary) =>
        {
            var options = new SimpleContentDialogCreateOptions(title, content, close) { PrimaryButtonText = primary, SecondaryButtonText = secondary };
            var copy = options with { };
            var changed = options with { Title = $"{title}x" };
            var (first, second, third) = options;
            object boxed = copy;
            return options.Title == title && Equals(options.Content, content) && options.CloseButtonText == close
                && options.PrimaryButtonText == primary && options.SecondaryButtonText == secondary
                && first == title && ReferenceEquals(second, content) && third == close
                && options == copy && options.Equals(copy) && options.Equals(boxed)
                && options.GetHashCode() == copy.GetHashCode()
                && options != changed
                && options.ToString().Contains(nameof(SimpleContentDialogCreateOptions.CloseButtonText), StringComparison.Ordinal);
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the simple dialog takes its texts from the options and returns its result.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowSimpleDialogAsync_BuildsTheDialog()
    {
        foreach (var useToken in new[] { false, true })
        {
            await Assert.That(await Shows(useToken)).IsTrue();
        }
    }

    /// <summary>Shows a dialog through the service and closes it.</summary>
    /// <param name="useToken">True to use the overload with a token.</param>
    /// <returns>True when the dialog carried the options and its result came back.</returns>
    private static async Task<bool> Shows(bool useToken)
    {
        var presenter = new ContentPresenter();
        var service = new ContentDialogService();
        service.SetContentPresenter(presenter);
        var options = new SimpleContentDialogCreateOptions("Title", "Content", "Close") { PrimaryButtonText = "Yes", SecondaryButtonText = "No" };
        var showing = useToken
            ? service.ShowSimpleDialogAsync(options, CancellationToken.None)
            : service.ShowSimpleDialogAsync(options);
        var dialog = (ContentDialog)presenter.Content;
        var built = Equals(dialog.Title, options.Title) && Equals(dialog.Content, options.Content)
            && dialog.CloseButtonText == options.CloseButtonText
            && dialog.PrimaryButtonText == options.PrimaryButtonText
            && dialog.SecondaryButtonText == options.SecondaryButtonText;
        dialog.Hide(ContentDialogResult.Primary);
        return built && await showing == ContentDialogResult.Primary;
    }
}
