// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.TestExecutors;
using ReactiveUI;
using Splat;
using TUnit.Core.Interfaces;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Reactive.Builder;
#else
using ReactiveUI.Builder;
#endif

namespace CrissCross.Maui.Tests;

/// <summary>
/// Installs a service locator of the test's own with the ReactiveUI core services, and a main thread scheduler that
/// runs work at once. Splat keeps the locator to the running test; tests that run at the same time share the
/// scheduler, and the last to finish puts the previous one back.
/// </summary>
public sealed class MauiReactiveUiTestExecutor : ITestExecutor
{
    /// <summary>Lets one test at a time use the builder, which records process wide that it has built.</summary>
    private static readonly Lock _builder = new();

    /// <summary>The scheduler the running tests share.</summary>
    private static readonly SharedInstallation _scheduler = new(static () =>
    {
        var previous = RxSchedulers.MainThreadScheduler;
        RxSchedulers.MainThreadScheduler = ImmediateScheduler.Instance;
        return () => RxSchedulers.MainThreadScheduler = previous;
    });

    /// <inheritdoc/>
    public async ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        using var resolver = new ModernDependencyResolver();
        using var locator = resolver.WithResolver();
        lock (_builder)
        {
            // The builder builds only once in a process unless told that nothing is built yet.
            Splat.Builder.AppBuilder.ResetBuilderStateForTests();
            _ = RxAppBuilder.CreateReactiveUIBuilder().WithCoreServices().BuildApp();
        }

        await _scheduler.Run(action);
    }
}
