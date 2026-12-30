// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Reads what a browser wrapper has created and released, through its public surface.</summary>
internal static class HostedOverlay
{
    /// <summary>Gets the overlay window a wrapper created.</summary>
    /// <param name="wrapper">The wrapper.</param>
    /// <returns>The window, or null when the wrapper created none.</returns>
    internal static Window? Find(WebView2Wpf wrapper) =>
        ((ContentControl)wrapper).Content is Grid layout ? ((WindowHost<Window>)layout.Children[1]).Window : null;

    /// <summary>Gives the wrapper new content and reports whether it reaches the overlay, which stops once released.</summary>
    /// <param name="wrapper">The wrapper.</param>
    /// <param name="overlay">The overlay window it created.</param>
    /// <returns>Whether the overlay shows the new content.</returns>
    internal static bool Follows(WebView2Wpf wrapper, Window overlay)
    {
        var content = new object();
        wrapper.Content = content;
        return ReferenceEquals(overlay.Content, content);
    }

    /// <summary>Reports whether the wrapper's browser has been disposed.</summary>
    /// <param name="wrapper">The wrapper.</param>
    /// <returns>Whether it has.</returns>
    internal static bool IsDisposed(WebView2Wpf wrapper) =>
        BrowserTestSupport.Outcome(() => _ = wrapper.CoreWebView2) == typeof(ObjectDisposedException);
}
