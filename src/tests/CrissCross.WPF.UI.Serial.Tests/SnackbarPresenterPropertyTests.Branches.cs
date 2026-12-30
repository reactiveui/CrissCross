// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>SnackbarPresenter</c>.</summary>
public sealed partial class SnackbarPresenterPropertyTests
{
    /// <summary>A presenter disposed by a handler while it leaves the screen does not restart its timer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnUnloaded_WhenAHandlerDisposes_Stops()
    {
        LeavingPresenter presenter = new();
        Snackbar snackbar = new(presenter);
        snackbar.SetShownByPresenter(true);
        presenter.Content = snackbar;
        snackbar.Closed += (_, _) => presenter.Dispose();
        presenter.Leave();
        await Assert.That(!snackbar.IsShown && presenter.Content is null).IsTrue();
    }

    /// <summary>A presenter the test can take off the screen.</summary>
    private sealed class LeavingPresenter : SnackbarPresenter
    {
        /// <summary>Runs what leaving the screen runs.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Leave() => OnUnloaded();
    }
}
