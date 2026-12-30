// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>Snackbar</c>.</summary>
public sealed partial class SnackbarPropertyTests
{
    /// <summary>Hiding goes to the presenter the bar was made for, and hides a bar that is not shown without failing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HideAndPresenter_KeepTheBarHidden() =>
        await Assert.That(await UiProperty.Sample(
            static () => new SnackbarPresenter(),
            Gen.Int[1, 4],
            static (presenter, times) =>
            {
                var bar = new HidingProbe(presenter);
                for (var i = 0; i < times; i++)
                {
                    bar.Dismiss();
                }

                return ReferenceEquals(bar.Owner, presenter) && !bar.IsShown;
            })).IsTrue();

    /// <summary>Reaches the protected members of a snackbar.</summary>
    /// <param name="presenter">The presenter.</param>
    private sealed class HidingProbe(SnackbarPresenter presenter) : Snackbar(presenter)
    {
        /// <summary>Gets the presenter.</summary>
        internal SnackbarPresenter Owner => Presenter;

        /// <summary>Hides the bar.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Dismiss() => Hide();
    }
}
