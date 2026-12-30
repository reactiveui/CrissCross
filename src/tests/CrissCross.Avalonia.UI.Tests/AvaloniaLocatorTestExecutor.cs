// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat;
using TUnit.Core.Interfaces;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Avalonia.Reactive;
using ReactiveUI.Reactive;
using ReactiveUI.Reactive.Builder;
#else
using ReactiveUI;
using ReactiveUI.Avalonia;
using ReactiveUI.Builder;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>
/// Runs a test on the Avalonia UI thread with a service locator of its own, which holds the ReactiveUI Avalonia
/// services. The previous locator and reactive schedulers come back afterwards, and with them go the test's
/// registrations.
/// </summary>
public sealed class AvaloniaLocatorTestExecutor : ITestExecutor
{
    /// <inheritdoc/>
    public async ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        await AvaloniaTestUiThread.RunAsync(async () =>
        {
            var previousMain = RxSchedulers.MainThreadScheduler;
            var previousTaskpool = RxSchedulers.TaskpoolScheduler;
            using var resolver = new ModernDependencyResolver();
            var locator = resolver.WithResolver();
            try
            {
                // The builder builds only once in a process unless told that nothing is built yet.
                Splat.Builder.AppBuilder.ResetBuilderStateForTests();
                _ = resolver.CreateReactiveUIBuilder().WithAvalonia().WithCoreServices().BuildApp();
                await action();
            }
            finally
            {
                RxSchedulers.MainThreadScheduler = previousMain;
                RxSchedulers.TaskpoolScheduler = previousTaskpool;
                locator.Dispose();
            }
        });
    }
}
