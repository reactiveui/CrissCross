// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Extensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ContentDialogServiceExtensions</c>.</summary>
public sealed class ContentDialogServiceExtensionsPropertyTests
{
    /// <summary>The dialog that is shown has the texts that were asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAlertAsyncAndShowSimpleDialogAsync_ShowTheTexts() =>
        await Assert.That(await UiProperty.Sample(
            static () => new TestContentDialogService(),
            Gen.Select(UiValues.Text, UiValues.Text, UiValues.Text, Gen.Bool, Drawn.Of),
            static (service, input) =>
            {
                var (title, message, close, simple) = input;
                var showing = simple
                    ? service.ShowSimpleDialogAsync(new(title, message, close))
                    : service.ShowAlertAsync(title, message, close);
                return showing.IsCompletedSuccessfully
                    && service.Shown is { } dialog
                    && Equals(dialog.Title, title)
                    && Equals(dialog.Content, message)
                    && dialog.CloseButtonText == close;
            })).IsTrue();
}
