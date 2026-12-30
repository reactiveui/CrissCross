// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls.Presenters;
using Avalonia.Media;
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

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <c>ContentDialogService</c>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class ContentDialogServicePropertyTests
{
    /// <summary>Checks the dialog service shows dialogs only in the presenter it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DialogService_UsesOnlyItsPresenter()
    {
        var service = new ContentDialogService();
        await Assert.That(() => service.GetContentPresenter()).Throws<ArgumentNullException>();
        await Assert.That(() => service.ShowAsync(new(), CancellationToken.None)).Throws<ArgumentNullException>();

        var presenter = new ContentPresenter();
        service.SetContentPresenter(presenter);

        await Assert.That(service.GetContentPresenter()).IsSameReferenceAs(presenter);
        await Assert.That(() => service.ShowAsync(null!, CancellationToken.None)).Throws<ArgumentNullException>();
        await Assert.That(() => service.ShowAsync(new ContentDialog { ContentPresenter = new() }, CancellationToken.None))
            .Throws<InvalidOperationException>();

        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();
        var dialog = new ContentDialog();
        var shown = service.ShowAsync(dialog, cancelled.Token);
        await Assert.That(dialog.ContentPresenter).IsSameReferenceAs(presenter);
        _ = shown;
        await Assert.That(() => ContentDialogServiceExtensions.ShowAsync(null!, dialog)).Throws<ArgumentNullException>();
    }
}
