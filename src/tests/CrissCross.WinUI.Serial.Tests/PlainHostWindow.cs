// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>A window that hosts a navigation frame without deriving from the navigation window.</summary>
internal sealed class PlainHostWindow : Window, ISetNavigation
{
    /// <inheritdoc/>
    public string? Name { get; init; }
}
