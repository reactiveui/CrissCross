// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Core.Interfaces;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>
/// Starts the WinUI application and its control styles before a test that stays on its own thread and dispatches the
/// samples of its properties to the application thread. WinUI can start an application only once in a process, so it
/// stays for the life of the test process.
/// </summary>
public sealed class WinUiApplicationTestExecutor : ITestExecutor
{
    /// <inheritdoc/>
    public async ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        await WinUiThread.EnsureStartedAsync();
        await action();
    }
}
