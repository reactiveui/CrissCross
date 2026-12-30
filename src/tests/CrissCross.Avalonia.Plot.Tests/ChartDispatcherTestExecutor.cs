// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Headless;
using TUnit.Core.Interfaces;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>
/// Runs a test on the UI thread of a headless Avalonia session of its own, with main thread work posted to that
/// thread's dispatcher. The session ends and the previous scheduler comes back afterwards.
/// </summary>
public sealed class ChartDispatcherTestExecutor : ITestExecutor
{
    /// <inheritdoc/>
    public async ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        await using var session = HeadlessUnitTestSession.StartNew(typeof(PlotTestApp));
        _ = await session.Dispatch(
            async () =>
            {
                var previous = RxSchedulers.MainThreadScheduler;
#if REACTIVE_SHIM
                RxSchedulers.MainThreadScheduler = new SynchronizationContextScheduler(SynchronizationContext.Current!);
#else
                RxSchedulers.MainThreadScheduler = new SynchronizationContextSequencer(SynchronizationContext.Current!);
#endif
                try
                {
                    await action();
                    return true;
                }
                finally
                {
                    RxSchedulers.MainThreadScheduler = previous;
                }
            },
            CancellationToken.None);
    }
}
