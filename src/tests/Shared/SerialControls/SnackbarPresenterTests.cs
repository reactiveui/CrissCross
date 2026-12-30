// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>
/// Checks <c>SnackbarPresenter</c> shows its whole queue. The display runs on the dispatcher's real timers, so these
/// tests run where nothing else is using the dispatcher.
/// </summary>
public sealed class SnackbarPresenterTests
{
    /// <summary>The number of snackbars queued.</summary>
    private const int SnackbarCount = 3;

    /// <summary>Verifies each snackbar leaves by itself when its time is up.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddToQue_ShowsEveryQueuedSnackbar()
    {
        var presenter = new ExposedSnackbarPresenter();
        var opened = 0;
        var closed = 0;
        var last = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        for (var i = 0; i < SnackbarCount; i++)
        {
            var snackbar = new Snackbar(presenter) { Timeout = TimeSpan.FromMilliseconds(1) };
            snackbar.Opened += (_, _) => opened++;
            snackbar.Closed += (_, _) =>
            {
                closed++;
                if (closed == SnackbarCount)
                {
                    last.SetResult(true);
                }
            };
            presenter.AddToQue(snackbar);
        }

        _ = await last.Task.WaitAsync(TimeSpan.FromSeconds(SnackbarCount));
        await Assert.That(opened).IsEqualTo(SnackbarCount);
        await Assert.That(closed).IsEqualTo(SnackbarCount);
        await Assert.That(presenter.Waiting.Count).IsEqualTo(0);
    }
}
