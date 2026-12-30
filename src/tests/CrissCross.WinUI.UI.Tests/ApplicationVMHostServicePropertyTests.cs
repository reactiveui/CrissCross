// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using NavigationWindow = CrissCross.Reactive.WinUI.NavigationWindow;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using NavigationWindow = CrissCross.WinUI.NavigationWindow;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ApplicationVMHostService</c>.</summary>
public sealed class ApplicationVMHostServicePropertyTests
{
    /// <summary>Starting without a window to show fails each time, and stopping always completes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StartAsyncAndStopAsync_NeedAWindowOnlyToStart() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ApplicationVMHostService<UnusedWindow, HostViewModel>(new EmptyServices()),
            Gen.Bool.Array[1, 6],
            static (service, starts) =>
            {
                foreach (var start in starts)
                {
                    var task = start ? service.StartAsync(default) : service.StopAsync(default);
                    if (start ? task.Exception?.InnerException is not InvalidOperationException : !task.IsCompletedSuccessfully)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>A window type that no test creates, so the application never has one.</summary>
    private abstract class UnusedWindow : NavigationWindow
    {
        /// <summary>Gets why a test would make this window.</summary>
        internal abstract string Purpose { get; }
    }

    /// <summary>The view model of the window.</summary>
    private sealed class HostViewModel : RxObject;

    /// <summary>A provider without services.</summary>
    private sealed class EmptyServices : IServiceProvider
    {
        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => null;
    }
}
