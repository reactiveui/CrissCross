// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Windows.Foundation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the behaviour that the Fluent navigation windows share.</summary>
public sealed class FluentNavigationWindowsTests
{
    /// <summary>The first activation registers the frame, later ones are reported once, and each deactivation is published.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task TryActivate_ReportsEachChangeOnce()
    {
        var shown = string.Empty;
        var window = OpenedWindows.Track(new HostingWindow());
        using var host = new ViewModelRoutedViewHost();
        using var deactivated = new Signal<Unit>();
        var deactivations = 0;
        using var subscription = deactivated.Subscribe(_ => deactivations++);
        var state = default(FluentNavigationWindowState);
        var name = $"{nameof(TryActivate_ReportsEachChangeOnce)}{Environment.CurrentManagedThreadId}";

        var first = FluentNavigationWindows.TryActivate(window, host, name, ref state, true, deactivated);
        var again = FluentNavigationWindows.TryActivate(window, host, name, ref state, true, deactivated);
        var left = FluentNavigationWindows.TryActivate(window, host, name, ref state, false, deactivated);
        var back = FluentNavigationWindows.TryActivate(window, host, "another name", ref state, true, deactivated);
        shown = $"{first} {again} {left} {back} {deactivations} {state.IsRegistered} {host.HostName == name}";
        window.Close();

        await Assert.That(shown).IsEqualTo("True False False True 1 True True");
    }

    /// <summary>Releasing publishes the deactivation of an active window once, however often it is asked.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Release_OfAnActiveWindow_RunsOnce()
    {
        var shown = string.Empty;
        var window = OpenedWindows.Track(new HostingWindow());
        var host = new ViewModelRoutedViewHost();
        var activated = new Signal<Unit>();
        var deactivated = new Signal<Unit>();
        var deactivations = 0;
        var subscription = deactivated.Subscribe(_ => deactivations++);
        var state = new FluentNavigationWindowState { IsActive = true };
        TypedEventHandler<object, WindowActivatedEventArgs> handler = static (_, _) => { };

        FluentNavigationWindows.Release(window, host, ref state, activated, deactivated, handler, false);
        var kept = state.Disposed;
        FluentNavigationWindows.Release(window, host, ref state, activated, deactivated, handler, true);
        FluentNavigationWindows.Release(window, host, ref state, activated, deactivated, handler, true);
        subscription.Dispose();
        shown = $"{kept} {state.Disposed} {deactivations}";

        await Assert.That(shown).IsEqualTo("False True 1");
    }

    /// <summary>A window that can have a navigation host.</summary>
    private sealed class HostingWindow : Microsoft.UI.Xaml.Window, ISetNavigation
    {
        /// <inheritdoc/>
        public string? Name => null;
    }
}
