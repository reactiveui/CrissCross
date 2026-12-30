// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Core.Interfaces;
#if REACTIVE_SHIM
using Clock = System.Reactive.Concurrency.HistoricalScheduler;
#else
using ReactiveUI;
using Clock = ReactiveUI.Primitives.Concurrency.VirtualClock;
#endif

namespace CrissCross.Tests;

/// <summary>
/// Makes the main thread scheduler a clock that the test advances itself, and puts the previous scheduler back
/// afterwards. The test reads the clock from <c>RxSchedulers.MainThreadScheduler</c>.
/// </summary>
public sealed class ManualClockTestExecutor : ITestExecutor
{
    /// <inheritdoc/>
    public async ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        var previous = RxSchedulers.MainThreadScheduler;
        try
        {
            RxSchedulers.MainThreadScheduler = new Clock();
            await action();
        }
        finally
        {
            RxSchedulers.MainThreadScheduler = previous;
        }
    }
}
