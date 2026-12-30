// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using CsCheck;
using Microsoft.Extensions.Hosting;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ApplicationHostService</c>.</summary>
public sealed class ApplicationHostServicePropertyTests
{
    /// <summary>Verifies starting shows the registered window once and requires one to be registered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplicationHostService_ShowsTheNavigationWindow()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var shell = new Shell();
            var service = new ApplicationHostService<HostedWindow, Page>(new Provider(shell));
            await service.StartAsync(CancellationToken.None);
            await service.StopAsync(CancellationToken.None);
            var shown = shell.Shows == 1 && shell.Page == typeof(Page);
            var open = new HostedWindow();
            try
            {
                await service.StartAsync(CancellationToken.None);
            }
            finally
            {
                open.Close();
            }

            var missing = new ApplicationHostService<HostedWindow, Page>(new Provider(null));
            try
            {
                await missing.StartAsync(CancellationToken.None);
                return false;
            }
            catch (InvalidOperationException)
            {
                return shown && shell.Shows == 1;
            }
        }
    }

    /// <summary>A window the host looks for.</summary>
    [DebuggerDisplay("HostedWindow")]
    internal sealed class HostedWindow : Window, INavigationWindow
    {
        /// <inheritdoc/>
        public Controls.INavigationView GetNavigation() => null!;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Navigate(Type pageType) => false;

        /// <inheritdoc/>
        public void SetServiceProvider(IServiceProvider serviceProvider)
        {
        }

        /// <inheritdoc/>
        public void SetPageService(IPageService pageService)
        {
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ShowWindow() => Show();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void CloseWindow() => Close();
    }

    /// <summary>A service provider holding one service.</summary>
    /// <param name="service">The service.</param>
    private sealed class Provider(object? service) : IServiceProvider
    {
        /// <inheritdoc/>
        public object? GetService(Type serviceType) => serviceType.IsInstanceOfType(service) ? service : null;
    }

    /// <summary>A navigation window that records what it is asked.</summary>
    private sealed class Shell : INavigationWindow
    {
        /// <summary>Gets the number of times it was shown.</summary>
        internal int Shows { get; private set; }

        /// <summary>Gets the last page navigated to.</summary>
        internal Type? Page { get; private set; }

        /// <inheritdoc/>
        public Controls.INavigationView GetNavigation() => null!;

        /// <inheritdoc/>
        public bool Navigate(Type pageType)
        {
            Page = pageType;
            return true;
        }

        /// <inheritdoc/>
        public void SetServiceProvider(IServiceProvider serviceProvider)
        {
        }

        /// <inheritdoc/>
        public void SetPageService(IPageService pageService)
        {
        }

        /// <inheritdoc/>
        public void ShowWindow() => Shows++;

        /// <inheritdoc/>
        public void CloseWindow()
        {
        }
    }
}
