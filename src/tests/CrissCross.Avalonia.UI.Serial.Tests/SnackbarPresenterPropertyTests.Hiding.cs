// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>SnackbarPresenter</c>.</summary>
public sealed partial class SnackbarPresenterPropertyTests
{
    /// <summary>The longest wait for a snackbar, in seconds.</summary>
    private const int WaitSeconds = 20;

    /// <summary>Checks showing, hiding and unloading leave the presenter empty with a live token source.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ImmediatelyDisplayAsyncAndHideCurrentAsyncAndOnUnloaded_EmptyThePresenter()
    {
        ProbePresenter presenter = new();
        using ControlHost host = new(presenter);
        Snackbar snackbar = new(presenter) { Timeout = TimeSpan.FromMinutes(1) };
        var first = presenter.Source;

        presenter.Unload();
        await presenter.HideCurrentAsync();
        var shown = presenter.ImmediatelyDisplayAsync(snackbar);
        await Assert.That(presenter.SnackbarContent).IsSameReferenceAs(snackbar);

        await snackbar.HideAsync().WaitAsync(TimeSpan.FromSeconds(WaitSeconds));
        await Assert.That(snackbar.IsShown).IsFalse();

        presenter.Reset();
        await Assert.That(presenter.Source).IsNotSameReferenceAs(first);
        await Assert.That(presenter.Source.IsCancellationRequested).IsFalse();

        presenter.Unload();
        presenter.Dispose();
        await shown.WaitAsync(TimeSpan.FromSeconds(WaitSeconds));
    }

    /// <summary>Checks a new token source replaces the old each time it is reset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task CancellationTokenSourceAndResetCancellationTokenSource_ReplaceTheSource() =>
        await Assert.That(static () => Gen.Int[1, Registration.Samples].Sample(
            static times =>
            {
                using ProbePresenter presenter = new();
                HashSet<CancellationTokenSource> seen = [presenter.Source];
                for (var i = 0; i < times; i++)
                {
                    presenter.Reset();
                    _ = seen.Add(presenter.Source);
                }

                return seen.Count == times + 1;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>A presenter which shows its protected members.</summary>
    [System.Diagnostics.DebuggerDisplay("ProbePresenter: {SnackbarContent}")]
    private sealed class ProbePresenter : SnackbarPresenter
    {
        /// <summary>Gets the token source.</summary>
        internal CancellationTokenSource Source => CancellationTokenSource;

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(SnackbarPresenter);

        /// <summary>Replaces the token source.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Reset() => ResetCancellationTokenSource();

        /// <summary>Reports that the presenter left the screen.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Unload() => OnUnloaded();
    }
}
