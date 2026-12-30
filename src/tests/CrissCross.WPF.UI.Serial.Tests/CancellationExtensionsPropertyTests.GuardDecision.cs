// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
#endif
using GridViewColumn = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.GridViewColumn;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>CancellationExtensions</c>.</summary>
public sealed class CancellationExtensionsPropertyTests
{
    /// <summary>A task that is cancelled before it finishes reports the cancellation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithCancellationToken_EndsWithTheTaskOrTheCancellation()
    {
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();
        TaskCompletionSource<int> never = new(TaskCreationOptions.RunContinuationsAsynchronously);

        await Assert.That(await Task.FromResult(1).WithCancellationToken(CancellationToken.None)).IsEqualTo(1);
        await Assert.That(async () => await never.Task.WithCancellationToken(cancelled.Token)).Throws<OperationCanceledException>();
        Task plain = never.Task;
        await plain.WithCancellationToken(cancelled.Token);
        await Assert.That(never.Task.IsCompleted).IsFalse();
    }
}
