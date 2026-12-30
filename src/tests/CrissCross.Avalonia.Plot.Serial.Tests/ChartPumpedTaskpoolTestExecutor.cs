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
/// that runs work at once until the test asks it to wait to be pumped as the TaskpoolScheduler. The previous scheduler comes back afterwards.
/// </summary>
public sealed class ChartPumpedTaskpoolTestExecutor : ITestExecutor
{
    /// <inheritdoc/>
    public ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return new ChartUiTestExecutor().ExecuteTest(context, async () =>
        {
            var previous = RxSchedulers.TaskpoolScheduler;
            try
            {
                RxSchedulers.TaskpoolScheduler = new ManualPumpScheduler { RunsAtOnce = true };
                await action();
            }
            finally
            {
                RxSchedulers.TaskpoolScheduler = previous;
            }
        });
    }
}
