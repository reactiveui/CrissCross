// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Core.Executors;
using TUnit.Core.Interfaces;
#if REACTIVE_SHIM
using ReactiveUI.Reactive.Builder;
#else
using ReactiveUI;
using ReactiveUI.Builder;
#endif

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>
/// Runs a test on a thread of its own in a single threaded apartment, with ReactiveUI built, main thread work run at once
/// and no Windows Forms synchronization context. The scheduler and the context setting are put back afterwards.
/// </summary>
public sealed class WinFormsTestExecutor : ITestExecutor
{
    /// <summary>Builds the ReactiveUI services once per process, which is all the builder allows.</summary>
    private static readonly Lazy<bool> Services = new(static () =>
    {
        _ = RxAppBuilder.CreateReactiveUIBuilder().WithCoreServices().BuildApp();
        RxSchedulers.MainThreadScheduler = ImmediateScheduler.Instance;
        return true;
    });

    /// <inheritdoc/>
    public ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return new STAThreadExecutor().ExecuteTest(context, async () =>
        {
            _ = Services.Value;
            var installed = WindowsFormsSynchronizationContext.AutoInstall;
            var scheduler = RxSchedulers.MainThreadScheduler;
            try
            {
                // No message loop runs here, so a Windows Forms context would never resume anything.
                WindowsFormsSynchronizationContext.AutoInstall = false;
                RxSchedulers.MainThreadScheduler = ImmediateScheduler.Instance;
                await action();
            }
            finally
            {
                RxSchedulers.MainThreadScheduler = scheduler;
                WindowsFormsSynchronizationContext.AutoInstall = installed;
            }
        });
    }
}
