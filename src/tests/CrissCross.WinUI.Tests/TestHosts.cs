// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Creates hosts and navigation requests for checks.</summary>
internal static class TestHosts
{
    /// <summary>Creates and registers a fresh host.</summary>
    /// <returns>The registered host.</returns>
    internal static ViewModelRoutedViewHost Create()
    {
        var host = new ViewModelRoutedViewHost { HostName = UniqueName() };
        new HostRegistration(host.HostName).SetMainNavigationHost(host);
        return host;
    }

    /// <summary>Creates a route name no other check uses.</summary>
    /// <returns>The name.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string UniqueName() => Guid.NewGuid().ToString("N");

    /// <summary>Creates an already resolved request.</summary>
    /// <param name="model">The selected model.</param>
    /// <param name="view">The selected view.</param>
    /// <param name="parameter">The route parameter.</param>
    /// <returns>The resolved request.</returns>
    internal static NavigationResolution Resolve(TestViewModel model, TestView view, object? parameter = null) =>
        new(model, view, null, parameter, NavigationType.New);
}
