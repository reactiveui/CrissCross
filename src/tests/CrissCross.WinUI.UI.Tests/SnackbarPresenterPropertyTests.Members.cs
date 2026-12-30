// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using SnackbarPresenter = CrissCross.Reactive.WinUI.UI.Controls.SnackbarPresenter;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using SnackbarPresenter = CrissCross.WinUI.UI.Controls.SnackbarPresenter;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>SnackbarPresenter</c>.</summary>
public sealed partial class SnackbarPresenterPropertyTests
{
    /// <summary>Each reset gives a new source that is not cancelled, and unloading an empty presenter shows nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResetCancellationTokenSourceAndCancellationTokenSourceAndOnUnloaded_LeaveAFreshPresenter() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Int[1, 4],
            static (_, resets) =>
            {
                using var presenter = new ProbePresenter();
                var last = presenter.Source;
                for (var index = 0; index < resets; index++)
                {
                    presenter.Reset();
                    if (ReferenceEquals(presenter.Source, last) || presenter.Source.IsCancellationRequested)
                    {
                        return false;
                    }

                    last = presenter.Source;
                }

                presenter.Unload();
                return presenter.Content is null;
            })).IsTrue();

    /// <summary>Exposes the protected members.</summary>
    private sealed class ProbePresenter : SnackbarPresenter
    {
        /// <summary>Gets the source of the current display.</summary>
        internal CancellationTokenSource Source => CancellationTokenSource;

        /// <summary>Replaces the source.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Reset() => ResetCancellationTokenSource();

        /// <summary>Reports that the presenter was unloaded.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Unload() => OnUnloaded();
    }
}
