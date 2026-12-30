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
/// Runs a test on the UI thread of a headless Avalonia session of its own, with both reactive schedulers running work
/// at once. The session ends and the previous schedulers come back afterwards.
/// </summary>
public sealed class ChartUiTestExecutor : ITestExecutor
{
    /// <inheritdoc/>
    public async ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        await using var session = HeadlessUnitTestSession.StartNew(typeof(PlotTestApp));
        _ = await session.Dispatch(
            async () =>
            {
                var previousMain = RxSchedulers.MainThreadScheduler;
                var previousTaskpool = RxSchedulers.TaskpoolScheduler;
                RxSchedulers.MainThreadScheduler = ImmediateScheduler.Instance;
                RxSchedulers.TaskpoolScheduler = ImmediateScheduler.Instance;
                try
                {
                    await action();
                    return true;
                }
                finally
                {
                    RxSchedulers.MainThreadScheduler = previousMain;
                    RxSchedulers.TaskpoolScheduler = previousTaskpool;
                }
            },
            CancellationToken.None);
    }
}
