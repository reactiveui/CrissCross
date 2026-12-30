// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat;
using TUnit.Core.Interfaces;
#if REACTIVE_SHIM
using ReactiveUI.Reactive.Builder;
#else
using ReactiveUI;
using ReactiveUI.Builder;
#endif

namespace CrissCross.Tests;

/// <summary>
/// Gives one test a service locator of its own, with the ReactiveUI core services built into it, and puts the previous
/// locator and reactive schedulers back afterwards. Under <c>System.Reactive</c> main thread work also runs at once, as
/// it does for every other test of that assembly.
/// </summary>
public sealed class IsolatedLocatorTestExecutor : ITestExecutor
{
    /// <inheritdoc/>
    public async ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        var previousMain = RxSchedulers.MainThreadScheduler;
        var previousTaskpool = RxSchedulers.TaskpoolScheduler;
        using var resolver = new ModernDependencyResolver();
        var locator = resolver.WithResolver();
        try
        {
            // The builder builds only once in a process unless told that nothing is built yet.
            Splat.Builder.AppBuilder.ResetBuilderStateForTests();
            _ = resolver.CreateReactiveUIBuilder().WithCoreServices().BuildApp();
#if REACTIVE_SHIM
            RxSchedulers.MainThreadScheduler = ImmediateScheduler.Instance;
#endif
            await action();
        }
        finally
        {
            RxSchedulers.MainThreadScheduler = previousMain;
            RxSchedulers.TaskpoolScheduler = previousTaskpool;
            locator.Dispose();
        }
    }
}
