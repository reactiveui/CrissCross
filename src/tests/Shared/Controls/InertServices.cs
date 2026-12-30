// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using INavigationView = CrissCross.Reactive.WinUI.UI.Controls.INavigationView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using INavigationView = CrissCross.WinUI.UI.Controls.INavigationView;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Services that do nothing, for checks that only need one instance to differ from another.</summary>
internal static class InertServices
{
    /// <summary>A page service with no pages.</summary>
    [DebuggerDisplay("InertPageService")]
    internal sealed class Pages : IPageService
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T? GetPage<T>(PageNavigationRequest<T> request)
            where T : class => null;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public FrameworkElement? GetPage(Type pageType) => null;
    }

    /// <summary>A navigation window that shows nothing.</summary>
    [DebuggerDisplay("InertNavigationWindow")]
    internal sealed class Window : INavigationWindow
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public INavigationView GetNavigation() => null!;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Navigate(Type pageType) => false;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetServiceProvider(IServiceProvider serviceProvider) => ArgumentNullException.ThrowIfNull(serviceProvider);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetPageService(IPageService pageService) => ArgumentNullException.ThrowIfNull(pageService);

        /// <inheritdoc/>
        public void ShowWindow() => throw new NotSupportedException();

        /// <inheritdoc/>
        public void CloseWindow() => throw new NotSupportedException();
    }
}
