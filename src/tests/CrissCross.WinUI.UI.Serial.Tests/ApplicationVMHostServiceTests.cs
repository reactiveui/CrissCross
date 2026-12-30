// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using NavigationWindow = CrissCross.Reactive.WinUI.NavigationWindow;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using NavigationWindow = CrissCross.WinUI.NavigationWindow;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ApplicationVMHostService</c>, the service that opens the first view model when the host starts.</summary>
public sealed partial class ApplicationVMHostServiceTests
{
    /// <summary>The service needs a registered window and opens one of its type once, keeping a name it has.</summary>
    /// <param name="name">The name the window has before the host starts.</param>
    /// <param name="expected">The name afterwards.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("", "HostedWindow")]
    [Arguments("Main", "Main")]
    public async Task StartAsync_OpensTheRegisteredWindowOnce(string name, string expected)
    {
        var seen = string.Empty;

        // The host asks the locator for the view model before it asks the navigation registry.
        AppLocator.CurrentMutable.RegisterConstant(new HostViewModel());

        var services = new Services();
        var host = new ApplicationVMHostService<HostedWindow, HostViewModel>(services);
        var refused = false;
        try
        {
            await host.StartAsync(CancellationToken.None);
        }
        catch (InvalidOperationException)
        {
            refused = true;
        }

        using var window = OpenedWindows.Track(new HostedWindow());
        if (name.Length > 0)
        {
            window.HostName = name;
        }

        services.Window = window;
        try
        {
            await host.StartAsync(CancellationToken.None);
            await host.StartAsync(CancellationToken.None);
            await host.StopAsync(CancellationToken.None);
            var registered = 0;
            foreach (var open in UiApplication.Current.Windows)
            {
                registered += open is HostedWindow ? 1 : 0;
            }

            seen = $"{refused} {registered} {window.HostName} {services.Requests}";
        }
        finally
        {
            window.Close();
        }

        await Assert.That(seen).IsEqualTo($"True 1 {expected} 2");
    }

    /// <summary>A window of the type the service looks for.</summary>
    private sealed partial class HostedWindow : NavigationWindow;

    /// <summary>The view model the service opens.</summary>
    private sealed class HostViewModel : RxObject;

    /// <summary>Provides the navigation window.</summary>
    private sealed class Services : IServiceProvider
    {
        /// <summary>Gets or sets the registered window.</summary>
        internal NavigationWindow? Window { get; set; }

        /// <summary>Gets the number of times a window was asked for.</summary>
        internal int Requests { get; private set; }

        /// <inheritdoc />
        public object? GetService(Type serviceType)
        {
            Requests++;
            return serviceType == typeof(INavigationHostWindow) ? Window : null;
        }
    }
}
