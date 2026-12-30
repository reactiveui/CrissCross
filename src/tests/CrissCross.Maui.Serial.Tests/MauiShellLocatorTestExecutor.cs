// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat;
using TUnit.Core.Interfaces;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Reactive.Builder;
#else
using ReactiveUI.Builder;
#endif

namespace CrissCross.Maui.Tests;

/// <summary>
/// Installs what <see cref="MauiShellTestExecutor"/> installs, then gives the test a service locator of its own with
/// the ReactiveUI core services, so that the views and view models it registers go when it ends.
/// </summary>
public sealed class MauiShellLocatorTestExecutor : ITestExecutor
{
    /// <inheritdoc/>
    public ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return new MauiShellTestExecutor().ExecuteTest(context, async () =>
        {
            using var resolver = new ModernDependencyResolver();
            var locator = resolver.WithResolver();
            try
            {
                // The builder builds only once in a process unless told that nothing is built yet.
                Splat.Builder.AppBuilder.ResetBuilderStateForTests();
                _ = RxAppBuilder.CreateReactiveUIBuilder().WithCoreServices().BuildApp();
                await action();
            }
            finally
            {
                locator.Dispose();
            }
        });
    }
}
