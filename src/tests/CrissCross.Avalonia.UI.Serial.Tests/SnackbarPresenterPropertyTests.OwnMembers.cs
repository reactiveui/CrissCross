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
    /// <summary>Checks a snackbar added behind the one shown is kept waiting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task AddToQueue_KeepsLaterSnackbarsWaiting() =>
        await Assert.That(static () => Gen.Int[1, Registration.Least].Sample(
            static count =>
            {
                using WaitingPresenter presenter = new();
                for (var index = 0; index <= count; index++)
                {
                    presenter.AddToQueue(new Snackbar { Timeout = TimeSpan.FromHours(1) });
                }

                return presenter.Waiting == count;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>A presenter which tells how many snackbars wait.</summary>
    [System.Diagnostics.DebuggerDisplay("WaitingPresenter: {Waiting}")]
    private sealed class WaitingPresenter : SnackbarPresenter
    {
        /// <summary>Gets the number of snackbars waiting.</summary>
        internal int Waiting => Queue.Count;
    }
}
