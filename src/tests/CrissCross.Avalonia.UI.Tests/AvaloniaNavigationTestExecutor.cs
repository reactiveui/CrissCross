// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Core.Interfaces;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>
/// Installs what <see cref="AvaloniaLocatorTestExecutor"/> installs, and a main thread scheduler that runs work at
/// once, so that a navigation is complete when the request returns. Everything is put back afterwards.
/// </summary>
public sealed class AvaloniaNavigationTestExecutor : ITestExecutor
{
    /// <inheritdoc/>
    public ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return new AvaloniaLocatorTestExecutor().ExecuteTest(context, async () =>
        {
            // The locator executor puts the previous scheduler back.
            RxSchedulers.MainThreadScheduler = ImmediateScheduler.Instance;
            await action();
        });
    }
}
