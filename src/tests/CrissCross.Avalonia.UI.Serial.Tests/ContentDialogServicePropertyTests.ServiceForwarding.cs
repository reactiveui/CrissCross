// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
#endif
using static CrissCross.Avalonia.UI.Tests.ServiceForwardingPropertyFixtures;
using Border = Avalonia.Controls.Border;
using Button = Avalonia.Controls.Button;
using CheckBox = Avalonia.Controls.CheckBox;
using Rect = Avalonia.Rect;
using StackPanel = Avalonia.Controls.StackPanel;
using TextBox = Avalonia.Controls.TextBox;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ContentDialogService</c>.</summary>
public sealed partial class ContentDialogServicePropertyTests
{
    /// <summary>Checks a dialog shown by the service goes to its presenter and answers with how it was closed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task DialogService_ShowsInItsPresenter()
    {
        Gen.Select(Gen.Enum<ContentDialogResult>(), Gen.Bool, Drawn.Of).Sample(
            static (result, throughExtension) =>
            {
                var presenter = new ContentPresenter();
                var service = new ContentDialogService();
                service.SetContentPresenter(presenter);
                var dialog = new ContentDialog();
                ContentDialogResult? closedWith = null;
                dialog.Closed += (_, e) => closedWith = e.Result;
                var shown = throughExtension ? service.ShowAsync(dialog) : service.ShowAsync(dialog, CancellationToken.None);
                var isPlaced = ReferenceEquals(presenter.Content, dialog) && ReferenceEquals(service.GetContentPresenter(), presenter);
                dialog.Hide(result);
                var isAnswered = Pump.Until(shown);
                var elsewhere = new ContentDialog { ContentPresenter = new() };
                return isPlaced
                    && isAnswered
                    && closedWith == result
                    && presenter.Content is null
                    && presenter.Content is null
                    && Refuses<InvalidOperationException>(() => _ = service.ShowAsync(elsewhere, CancellationToken.None))
                    && Refuses<ArgumentNullException>(static () => _ = new ContentDialogService().GetContentPresenter())
                    && Refuses<ArgumentNullException>(() => _ = new ContentDialogService().ShowAsync(dialog, CancellationToken.None));
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new ContentDialog().ContentPresenter).IsNull();
    }
}
