// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Reactive.Tests;
using CrissCross.TestExecutors;
using ReactiveUI.Reactive.Builder;
using Splat;
using TUnit.Core.Executors;
using TUnit.Core.Interfaces;

[assembly: TestExecutor<ReactiveUiTestExecutor>]

namespace CrissCross.Reactive.Tests;

/// <summary>
/// Installs a service locator of the test's own with the ReactiveUI core services, and an immediate main thread
/// scheduler, which reactive-shim tests need before they create property observables. Splat keeps the locator to the
/// running test; tests that run at the same time share the scheduler, and the last to finish puts the previous one back.
/// </summary>
public sealed class ReactiveUiTestExecutor : ITestExecutor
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
