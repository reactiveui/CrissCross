// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>A window that hosts a navigation frame without deriving from the navigation window.</summary>
internal sealed class PlainHostWindow : Window, ISetNavigation
{
    /// <summary>Gets the name requests are routed by, when it differs from the window name.</summary>
    public string? RouteName { get; init; }

    /// <inheritdoc/>
    string? ISetNavigation.Name => RouteName ?? Name;
}
