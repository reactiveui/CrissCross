// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the content dialog service without a host.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ContentDialogServiceTests
{
    /// <summary>Checks a service without a presenter says so instead of showing a dialog.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithoutAPresenter_Throws()
    {
        var service = new ContentDialogService();
        var dialog = new ContentDialog();

        await Assert.That(service.GetContentPresenter).Throws<ArgumentNullException>();
        await Assert.That(() => service.ShowAsync(dialog, CancellationToken.None)).Throws<ArgumentNullException>();
    }
}
