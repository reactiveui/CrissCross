// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ApplicationVMHostService</c>.</summary>
public sealed class ApplicationVMHostServicePropertyTests
{
    /// <summary>A service with no window of its type shows the registered one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StartAsync_ShowsTheRegisteredWindow()
    {
        const double OffScreen = -20_000D;
        AppLocator.CurrentMutable.Register(static () => new StartModel(), typeof(StartModel));

        // A window joins the application as soon as it is made, so it is only made when the service asks.
        OneWindow provider = new(static () =>
            new HostedWindow { Name = "hosted", Left = OffScreen, Top = OffScreen, ShowActivated = false, ShowInTaskbar = false });
        try
        {
            var service = new ApplicationVMHostService<HostedWindow, StartModel>(provider);
            await service.StartAsync(CancellationToken.None);
            var shown = provider.Made?.IsVisible == true;
            await service.StopAsync(CancellationToken.None);
            await Assert.That(shown).IsTrue();
        }
        finally
        {
            provider.Made?.Close();
            AppLocator.CurrentMutable.UnregisterAll<StartModel>();
        }
    }

    /// <summary>Verifies hosting requires a navigation window, unless one of its type is already open.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StartAsync_NeedsAWindow()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var service = new ApplicationVMHostService<UnopenedWindow, StartModel>(new OneWindow(static () => null!));
            await service.StopAsync(CancellationToken.None);
            try
            {
                await service.StartAsync(CancellationToken.None);
                return false;
            }
            catch (InvalidOperationException)
            {
                // With such a window already made, there is nothing to resolve or show.
                var window = new UnopenedWindow();
                await service.StartAsync(CancellationToken.None);
                window.Close();
                return true;
            }
        }
    }

    /// <summary>The view model the service navigates to.</summary>
    private sealed class StartModel : RxObject;

    /// <summary>Provides one window, made when it is first asked for.</summary>
    /// <param name="make">Makes the window.</param>
    private sealed class OneWindow(Func<NavigationWindow> make) : IServiceProvider
    {
        /// <summary>Gets the window, once made.</summary>
        internal NavigationWindow? Made { get; private set; }

        /// <inheritdoc/>
        public object? GetService(Type serviceType) => serviceType == typeof(INavigationHostWindow) ? Made ??= make() : null;
    }

    /// <summary>The window the service shows.</summary>
    private sealed class HostedWindow : NavigationWindow;

    /// <summary>A navigation window type that only one test opens.</summary>
    private sealed class UnopenedWindow : NavigationWindow;
}
