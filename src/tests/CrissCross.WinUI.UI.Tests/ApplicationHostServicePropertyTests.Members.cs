// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;
#if REACTIVE_SHIM
using HostService = CrissCross.Reactive.WinUI.UI.ApplicationHostService<Microsoft.UI.Xaml.Window, Microsoft.UI.Xaml.Controls.Page>;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using HostService = CrissCross.WinUI.UI.ApplicationHostService<Microsoft.UI.Xaml.Window, Microsoft.UI.Xaml.Controls.Page>;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ApplicationHostService</c>.</summary>
public sealed class ApplicationHostServicePropertyTests
{
    /// <summary>Starting without a window is refused, and stopping always completes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StartAsyncAndStopAsync_NeedAWindowOnlyToStart() =>
        await Assert.That(await UiProperty.Sample(
            static () => new NoServices(),
            Gen.Bool,
            static (services, cancelled) =>
            {
                var host = new HostService(services);
                var token = new CancellationToken(cancelled);
                var stopped = host.StopAsync(token).IsCompletedSuccessfully;
                try
                {
                    return host.StartAsync(token).IsFaulted && stopped;
                }
                catch (InvalidOperationException)
                {
                    return stopped;
                }
            })).IsTrue();

    /// <summary>A provider of nothing.</summary>
    private sealed class NoServices : IServiceProvider
    {
        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => null;
    }
}
