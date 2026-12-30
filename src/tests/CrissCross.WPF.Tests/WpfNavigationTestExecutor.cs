// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Threading;
using Splat;
using Splat.Builder;
using TUnit.Core.Executors;
using TUnit.Core.Interfaces;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Reactive;
using ReactiveUI.Reactive.Builder;
#else
using ReactiveUI;
using ReactiveUI.Builder;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Scopes ReactiveUI services and an immediate main scheduler to a dedicated STA test thread.</summary>
public sealed class WpfNavigationTestExecutor : ITestExecutor
{
    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public ValueTask ExecuteTest(TestContext context, Func<ValueTask> action) =>
        new STAThreadExecutor().ExecuteTest(context, async () =>
        {
            _ = Dispatcher.CurrentDispatcher;
            using var resolver = new ModernDependencyResolver();
            using var scope = resolver.WithResolver();
            var previousScheduler = RxSchedulers.MainThreadScheduler;
            try
            {
                RegisterWpfServices(resolver);
                RxSchedulers.MainThreadScheduler = ImmediateScheduler.Instance;
                await action();
            }
            finally
            {
                RxSchedulers.MainThreadScheduler = previousScheduler;
            }
        });

    /// <summary>Registers ReactiveUI's WPF services in a resolver.</summary>
    /// <param name="resolver">The resolver.</param>
    internal static void RegisterWpfServices(IMutableDependencyResolver resolver)
    {
        // The builder runs once per process until its state is reset, and each resolver needs its own services.
        AppBuilder.ResetBuilderStateForTests();
        _ = resolver.CreateReactiveUIBuilder().WithWpf().WithMainThreadScheduler(ImmediateScheduler.Instance).BuildApp();
    }
}
