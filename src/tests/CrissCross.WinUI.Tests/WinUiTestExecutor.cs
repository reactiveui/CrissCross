// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using TUnit.Core.Interfaces;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>
/// Runs a whole test on the WinUI application thread, starting the application and its control styles first if no test
/// has yet. WinUI can start an application only once in a process, so it stays for the life of the test process.
/// </summary>
public sealed class WinUiTestExecutor : ITestExecutor
{
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return new(WinUiThread.Run(() => action().AsTask()));
    }
}
