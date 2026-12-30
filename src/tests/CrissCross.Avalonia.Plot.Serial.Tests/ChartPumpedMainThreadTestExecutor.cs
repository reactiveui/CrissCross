// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Core.Interfaces;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>
/// Installs what <see cref="ChartUiTestExecutor"/> installs, and a <see cref="ManualPumpScheduler"/>
/// whose work waits until the test pumps it as the MainThreadScheduler. The previous scheduler comes back afterwards.
/// </summary>
public sealed class ChartPumpedMainThreadTestExecutor : ITestExecutor
{
    /// <inheritdoc/>
    public ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return new ChartUiTestExecutor().ExecuteTest(context, async () =>
        {
            var previous = RxSchedulers.MainThreadScheduler;
            try
            {
                RxSchedulers.MainThreadScheduler = new ManualPumpScheduler { RunsAtOnce = false };
                await action();
            }
            finally
            {
                RxSchedulers.MainThreadScheduler = previous;
            }
        });
    }
}
