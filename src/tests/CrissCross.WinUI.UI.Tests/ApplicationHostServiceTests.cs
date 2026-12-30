// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using Page = Microsoft.UI.Xaml.Controls.Page;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using Page = Microsoft.UI.Xaml.Controls.Page;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ApplicationHostService</c>, the service that opens the first page when the host starts.</summary>
public sealed class ApplicationHostServiceTests
{
    /// <summary>The service needs a registered window, shows it once, and opens the page.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task PageHost_OpensTheRegisteredWindowOnce()
    {
        var seen = string.Empty;
        var services = new Services();
        var host = new ApplicationHostService<HostWindow, Page>(services);
        var refused = false;
        try
        {
            await host.StartAsync(CancellationToken.None);
        }
        catch (InvalidOperationException)
        {
            refused = true;
        }

        var window = OpenedWindows.Track(new HostWindow());
        services.Window = window;
        try
        {
            await host.StartAsync(CancellationToken.None);
            await host.StartAsync(CancellationToken.None);
            await host.StopAsync(CancellationToken.None);
            seen = $"{refused} {window.Shown} {window.Opened?.Name}";
        }
        finally
        {
            window.Close();
        }

        await Assert.That(seen).IsEqualTo("True 1 Page");
    }

    /// <summary>A window that records what the host asks of it.</summary>
    internal sealed class HostWindow : Window, INavigationWindow
    {
        /// <summary>Gets the number of times the window was shown.</summary>
        internal int Shown { get; private set; }

        /// <summary>Gets the page that was asked for.</summary>
        internal Type? Opened { get; private set; }

        /// <inheritdoc />
        public INavigationView GetNavigation() => throw new NotSupportedException();

        /// <inheritdoc />
        public bool Navigate(Type pageType)
        {
            Opened = pageType;
            return true;
        }

        /// <inheritdoc />
        public void SetServiceProvider(IServiceProvider serviceProvider)
        {
        }

        /// <inheritdoc />
        public void SetPageService(IPageService pageService)
        {
        }

        /// <inheritdoc />
        public void ShowWindow()
        {
            Shown++;
            Activate();
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void CloseWindow() => Close();
    }

    /// <summary>Supplies the window.</summary>
    private sealed class Services : IServiceProvider
    {
        /// <summary>Gets or sets the registered window.</summary>
        internal INavigationWindow? Window { get; set; }

        /// <inheritdoc />
        public object? GetService(Type serviceType) => serviceType == typeof(INavigationWindow) ? Window : null;
    }
}
