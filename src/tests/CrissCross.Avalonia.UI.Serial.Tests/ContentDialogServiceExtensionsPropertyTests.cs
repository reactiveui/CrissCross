// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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
using ContentPresenter = Avalonia.Controls.Presenters.ContentPresenter;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ContentDialogServiceExtensions</c>.</summary>
public sealed class ContentDialogServiceExtensionsPropertyTests
{
    /// <summary>Checks a dialog shown through the extension goes into the presenter of the service.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ShowAsync_UsesThePresenterOfTheService() =>
        await Assert.That(static () => Gen.Int[0, Registration.Greatest].Sample(
            static number =>
            {
                ContentDialogService service = new();
                ContentPresenter presenter = new();
                service.SetContentPresenter(presenter);
                ContentDialog dialog = new() { Title = $"{number}" };
                _ = ContentDialogServiceExtensions.ShowAsync(service, dialog);
                return ReferenceEquals(dialog.ContentPresenter, presenter);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
