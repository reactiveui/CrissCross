// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The window settings shared by the fluent windows.</summary>
internal static class FluentWindowOperations
{
    /// <summary>Gets the backdrops a fluent window asks for, in order of preference.</summary>
    /// <returns>A new list.</returns>
    internal static WindowTransparencyLevel[] Backdrop() => [WindowTransparencyLevel.Mica, WindowTransparencyLevel.AcrylicBlur];

    /// <summary>Extends the client area into the title bar, or puts it back.</summary>
    /// <param name="window">The window.</param>
    /// <param name="extend">Whether the content reaches into the title bar.</param>
    internal static void ApplyExtendedClientArea(global::Avalonia.Controls.Window window, bool extend)
    {
        window.ExtendClientAreaToDecorationsHint = extend;
        window.ExtendClientAreaTitleBarHeightHint = extend ? -1 : 0;
    }
}
