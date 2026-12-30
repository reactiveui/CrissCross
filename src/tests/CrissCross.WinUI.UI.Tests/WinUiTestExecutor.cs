// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Core.Interfaces;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Runs a whole test on the WinUI application thread, then closes the windows and popups it left open.</summary>
/// <remarks>A test must not wait on the thread pool for work that it sends back to the application thread.</remarks>
internal sealed class WinUiTestExecutor : ITestExecutor
{
    /// <inheritdoc/>
    public async ValueTask ExecuteTest(TestContext context, Func<ValueTask> action) =>
        await WinUiThread.Run(async () =>
        {
            try
            {
                await action();
            }
            finally
            {
                OpenedWindows.CloseAll();
            }
        });
}
