// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the order in which <see cref="SnackbarPresenter"/> shows snackbars.</summary>
public sealed class SnackbarPresenterTests
{
    /// <summary>The time a snackbar stays when nothing ends it sooner.</summary>
    private static readonly TimeSpan Short = TimeSpan.FromMilliseconds(20);

    /// <summary>A display time that a test always ends itself.</summary>
    private static readonly TimeSpan Long = TimeSpan.FromMinutes(1);

    /// <summary>Queued snackbars are shown one after another, and the oldest are dropped when too many wait.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task AddToQue_ShowsInOrderWithinTheLimit()
    {
        var seen = string.Empty;
        using var presenter = new Probe { ResourceLimits = ControlResourceLimits.Default with { MaximumQueuedMessages = 1 } };
        var first = Make(presenter, Short);
        var dropped = Make(presenter, Short);
        var last = Make(presenter, Short);
        List<object> shown = [];
        _ = presenter.RegisterPropertyChangedCallback(
            ContentControl.ContentProperty,
            (_, _) =>
            {
                if (presenter.Content is not { } content)
                {
                    return;
                }

                shown.Add(content);
            });
        presenter.AddToQue(first);
        presenter.AddToQue(dropped);
        presenter.AddToQue(last);
        var waiting = presenter.Waiting;

        // The presenter is in no window, so no frame is drawn to wait on.
        _ = await UiWait.Until(presenter, () => shown.Count == 2 && presenter.Content is null, ContentControl.ContentProperty);
        seen = $"{waiting} {ReferenceEquals(shown[0], first)} {ReferenceEquals(shown[1], last)} {first.IsShown} {presenter.ResourceLimits is not null}";

        await Assert.That(seen).IsEqualTo("1 True True False True");
    }

    /// <summary>A snackbar shown at once ends the one on screen, and hiding ends it early.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ImmediatelyDisplay_ReplacesTheCurrentSnackbar()
    {
        var seen = string.Empty;
        using var presenter = new Probe();
        await presenter.HideCurrent();
        var first = Make(presenter, Long);
        var second = Make(presenter, Long);
        var waiting = presenter.ImmediatelyDisplay(first);
        var current = ReferenceEquals(presenter.Content, first) && first.IsShown;
        var replacing = presenter.ImmediatelyDisplay(second);
        _ = await UiWait.Until(presenter, () => ReferenceEquals(presenter.Content, second), ContentControl.ContentProperty);
        var replaced = !first.IsShown && second.IsShown;
        await presenter.HideCurrent();
        await waiting;
        await replacing;
        await presenter.ImmediatelyDisplay(null!);
        seen = $"{current} {replaced} {presenter.Content is null}";

        await Assert.That(seen).IsEqualTo("True True True");
    }

    /// <summary>Unloading ends the snackbar on screen, and a disposed presenter shows nothing more.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task UnloadedAndDisposed_ShowNothing()
    {
        var seen = string.Empty;
        var presenter = new Probe();
        presenter.Unload();
        var first = Make(presenter, Long);
        var showing = presenter.ImmediatelyDisplay(first);
        presenter.Unload();
        var unloaded = presenter.Content is null && !first.IsShown;
        await showing;
        presenter.Release(false);
        presenter.Dispose();
        presenter.Dispose();
        presenter.AddToQue(Make(presenter, Short));
        await presenter.ImmediatelyDisplay(first);
        await presenter.HideCurrent();
        presenter.Unload();
        seen = $"{unloaded} {presenter.Waiting} {presenter.Content is null}";

        await Assert.That(seen).IsEqualTo("True 0 True");
    }

    /// <summary>Makes a snackbar.</summary>
    /// <param name="presenter">The presenter of the snackbar.</param>
    /// <param name="timeout">The display time.</param>
    /// <returns>The snackbar.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Snackbar Make(SnackbarPresenter presenter, TimeSpan timeout) => new(presenter) { Timeout = timeout };

    /// <summary>Reaches the members that a derived presenter can use.</summary>
    private sealed class Probe : SnackbarPresenter
    {
        /// <summary>Gets the number of snackbars that wait.</summary>
        internal int Waiting => Queue.Count;

        /// <summary>Unloads the presenter.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Unload() => OnUnloaded();

        /// <summary>Disposes as a derived presenter would.</summary>
        /// <param name="disposing">Whether managed resources are released.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Release(bool disposing) => Dispose(disposing);
    }
}
