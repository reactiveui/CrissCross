// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the queue and closing behaviour of <c>SnackbarPresenter</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class SnackbarPresenterPropertyTests
#else
public sealed partial class SnackbarPresenterPropertyTests
#endif
{
    /// <summary>The number of snackbars the commands choose from.</summary>
    internal const int SnackbarCount = 3;

    /// <summary>A change made to the presenter by a generated command.</summary>
    internal enum Command
    {
        /// <summary>Adds a snackbar to the queue.</summary>
        Queue = 0,

        /// <summary>Shows a snackbar at once.</summary>
        Now = 1,

        /// <summary>Hides the current snackbar.</summary>
        Hide = 2,

        /// <summary>Presses the close button of the current snackbar.</summary>
        CloseButton = 3,
    }

    /// <summary>Verifies no more than the limit wait, and that the newest ones are kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddToQue_KeepsOnlyTheNewestWaiting()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int Most = 60;
            Gen.Select(Gen.Int[1, Most], Gen.Int[0, Most], Drawn.Of).Sample(
                static (limit, queued) =>
                {
                    var presenter = new ExposedSnackbarPresenter { ResourceLimits = new() { MaximumQueuedMessages = limit } };

                    // The first goes on screen and stays there, so the rest wait.
                    presenter.AddToQue(new(presenter) { Timeout = TimeSpan.FromHours(1) });
                    var added = new List<Snackbar>();
                    for (var i = 0; i < queued; i++)
                    {
                        added.Add(new(presenter) { Timeout = TimeSpan.FromHours(1) });
                        presenter.AddToQue(added[i]);
                    }

                    var waiting = presenter.Waiting.ToArray();
                    presenter.Dispose();
                    var expected = Math.Min(limit, queued);
                    return waiting.Length == expected && (expected == 0 || ReferenceEquals(waiting[^1], added[^1]));
                },
                iter: 25,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a disposed presenter shows nothing and every call is still safe.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_EndsTheDisplayAndStopsShowing()
    {
        var presenter = new ExposedSnackbarPresenter();
        var first = new Snackbar(presenter) { Timeout = TimeSpan.FromHours(1) };
        var second = new Snackbar(presenter);
        presenter.AddToQue(first);
        presenter.ExposedDispose(false);
        var stillShown = first.IsShown;
        presenter.Dispose();
        presenter.Dispose();

        // The first snackbar is still leaving, so these arrive while the presenter is busy.
        var immediate = presenter.ImmediatelyDisplay(second);
        var hiding = presenter.HideCurrent();
        presenter.AddToQue(second);
        await hiding;
        await immediate;
        await presenter.ImmediatelyDisplay(second);
        await presenter.ImmediatelyDisplay(null!);
        presenter.ExposedOnUnloaded();

        // The display that disposal ended finishes on a later turn of the dispatcher in some frameworks.
        _ = await UiWait.Until(presenter, () => !first.IsShown && presenter.OnScreen is null, SnackbarPresenter.ContentProperty);
        await Assert.That(stillShown && !first.IsShown && !second.IsShown && presenter.OnScreen is null).IsTrue();
    }

    /// <summary>Verifies a missing snackbar cannot be queued, and resetting replaces the token source.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Reset_ReplacesTheTokenSource()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            using var presenter = new ExposedSnackbarPresenter();
            var before = presenter.Ending;
            presenter.ExposedReset();
            var replaced = !ReferenceEquals(before, presenter.Ending) && !presenter.Ending.IsCancellationRequested;
            try
            {
                presenter.AddToQue(null!);
                return false;
            }
            catch (ArgumentNullException)
            {
                return replaced;
            }
        }
    }
}
