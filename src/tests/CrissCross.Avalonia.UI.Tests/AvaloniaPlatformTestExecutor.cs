// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Avalonia.UI.Tests;
using TUnit.Core.Executors;
using TUnit.Core.Interfaces;

[assembly: TestExecutor<AvaloniaPlatformTestExecutor>]

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>
/// Sets up the headless Avalonia platform, its UI thread and the ReactiveUI activation services before a test that
/// stays on its own thread, so that no Avalonia object binds the platform to another thread. The platform can be set up
/// only once in a process, so it stays for the life of the test process.
/// </summary>
public sealed class AvaloniaPlatformTestExecutor : ITestExecutor
{
    /// <inheritdoc/>
    public async ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        await AvaloniaTestUiThread.EnsureStartedAsync();
        await action();
    }
}
