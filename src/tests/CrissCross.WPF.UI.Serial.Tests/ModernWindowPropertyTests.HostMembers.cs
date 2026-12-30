// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the less used members of <c>ModernWindow</c>.</summary>
public sealed partial class ModernWindowPropertyTests
{
    /// <summary>The name of the window with a view model.</summary>
    private const string TypedName = "typedHost";

    /// <summary>The form with a view model names its host, navigates and keeps its app bar state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostMembers_OfBothForms_FollowTheFrame()
    {
        using ModernWindow plain = new() { Name = "plainHost" };
        using ModernWindow<GenericModel> typed = new() { Name = TypedName };
        var before = Named(plain, plain.CanNavigateBack, "plainHost") && Named(typed, typed.CanNavigateBack, TypedName);
        plain.HostName = "early";
        typed.HostName = " ";
        _ = plain.ApplyTemplate();
        plain.OnApplyTemplate();
        _ = typed.ApplyTemplate();
        typed.OnApplyTemplate();
        var early = plain.HostName == "early" && typed.HostName == TypedName;
        plain.HostName = "plainLate";
        typed.HostName = "typedLate";
        var late = Named(plain, plain.CanNavigateBack, "plainLate") && Named(typed, typed.CanNavigateBack, "typedLate");

        var menu = new System.Collections.ObjectModel.ObservableCollection<System.Windows.FrameworkElement>();
        typed.MainMenu = menu;
        var host = (IModernWindowHost)typed;
        var sticky = host.AppBarIsSticky;
        host.AppBarIsSticky = !sticky;
        var held = typed.AppBarIsSticky != sticky && ReferenceEquals(typed.MainMenu, menu) && host.Busy is not null;
        plain.Close();
        typed.Close();
        await Assert.That(before && early && late && held).IsTrue();
    }

    /// <summary>A finalizer's disposal leaves managed parts alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WithoutManagedParts_DoesNothing() =>
        await Assert.That(static () =>
        {
            using Finalized window = new();
            window.Abandon();
            using FinalizedTyped typed = new();
            typed.Abandon();
        }).ThrowsNothing();

    /// <summary>Checks the names a window gives its host.</summary>
    /// <param name="window">The window.</param>
    /// <param name="canGoBack">Its back navigation signal.</param>
    /// <param name="name">The expected name.</param>
    /// <returns>True when both interfaces give the name.</returns>
    private static bool Named(object window, IObservable<bool?> canGoBack, string name) =>
        canGoBack is not null && ((IUseNavigation)window).Name == name && ((INavigationHostWindow)window).Name == name;

    /// <summary>A window that can be disposed as a finalizer would.</summary>
    private sealed class Finalized : ModernWindow
    {
        /// <summary>Disposes without managed parts.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Abandon() => Dispose(false);
    }

    /// <summary>A window with a view model that can be disposed as a finalizer would.</summary>
    private sealed class FinalizedTyped : ModernWindow<GenericModel>
    {
        /// <summary>Disposes without managed parts.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Abandon() => Dispose(false);
    }
}
