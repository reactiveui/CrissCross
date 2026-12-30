// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Extensions;
using CrissCross.Reactive.WinUI.UI.Hardware;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;
using AutoSuggestBoxQuerySubmittedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBoxQuerySubmittedEventArgs;
using AutoSuggestBoxSuggestionChosenEventArgs = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBoxSuggestionChosenEventArgs;
using AutoSuggestBoxTextChangedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBoxTextChangedEventArgs;
using AutoSuggestionBoxTextChangeReason = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestionBoxTextChangeReason;
using Border = CrissCross.Reactive.WinUI.UI.Controls.Border;
using ContentDialog = CrissCross.Reactive.WinUI.UI.Controls.ContentDialog;
using ContentDialogResult = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogResult;
using Frame = Microsoft.UI.Xaml.Controls.Frame;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Extensions;
using CrissCross.WinUI.UI.Hardware;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;
using AutoSuggestBoxQuerySubmittedEventArgs = CrissCross.WinUI.UI.Controls.AutoSuggestBoxQuerySubmittedEventArgs;
using AutoSuggestBoxSuggestionChosenEventArgs = CrissCross.WinUI.UI.Controls.AutoSuggestBoxSuggestionChosenEventArgs;
using AutoSuggestBoxTextChangedEventArgs = CrissCross.WinUI.UI.Controls.AutoSuggestBoxTextChangedEventArgs;
using AutoSuggestionBoxTextChangeReason = CrissCross.WinUI.UI.Controls.AutoSuggestionBoxTextChangeReason;
using Border = CrissCross.WinUI.UI.Controls.Border;
using ContentDialog = CrissCross.WinUI.UI.Controls.ContentDialog;
using ContentDialogResult = CrissCross.WinUI.UI.Controls.ContentDialogResult;
using Frame = Microsoft.UI.Xaml.Controls.Frame;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
using CrissCross.Reactive.WPF.UI.Hardware;
using Frame = System.Windows.Controls.Frame;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
using CrissCross.WPF.UI.Hardware;
using Frame = System.Windows.Controls.Frame;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ContentDialog</c>.</summary>
public sealed partial class ContentDialogPropertyTests
{
    /// <summary>Verifies the alert dialog shows the given texts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAlertAsync_BuildsTheDialog()
    {
        foreach (var useToken in new[] { false, true })
        {
            await Assert.That(await Alerts(useToken)).IsTrue();
        }
    }

    /// <summary>Shows an alert and closes it.</summary>
    /// <param name="useToken">True to use the overload with a token.</param>
    /// <returns>True when the dialog carried the texts.</returns>
    private static async Task<bool> Alerts(bool useToken)
    {
        var presenter = new ContentPresenter();
        var service = new ContentDialogService();
        service.SetContentPresenter(presenter);
        const string Title = "title";
        const string Message = "message";
        const string Close = "close";
        var showing = useToken
            ? service.ShowAlertAsync(Title, Message, Close, CancellationToken.None)
            : service.ShowAlertAsync(Title, Message, Close);
        var dialog = (ContentDialog)presenter.Content;
        var built = Equals(dialog.Title, Title) && Equals(dialog.Content, Message) && dialog.CloseButtonText == Close;
        dialog.Hide(ContentDialogResult.None);
        return built && await showing == ContentDialogResult.None;
    }
}
