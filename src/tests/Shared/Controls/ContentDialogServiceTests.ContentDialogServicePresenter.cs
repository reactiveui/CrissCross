// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ContentDialogService</c>.</summary>
#if CRISSCROSS_WINUI
public sealed partial class ContentDialogServiceTests
#else
public sealed class ContentDialogServiceTests
#endif
{
    /// <summary>Without a presenter the service is not ready, which is not an argument error.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetContentPresenter_WithoutOne_IsAnInvalidOperation()
    {
        var service = new ContentDialogService();

        await Assert.That(() => service.GetContentPresenter()).ThrowsExactly<InvalidOperationException>();
    }

    /// <summary>A missing dialog is refused before the missing presenter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAsync_WithoutADialog_IsAnArgumentError()
    {
        var service = new ContentDialogService();

        await Assert.That(() => service.ShowAsync(null!, CancellationToken.None)).ThrowsExactly<ArgumentNullException>();
    }
}
