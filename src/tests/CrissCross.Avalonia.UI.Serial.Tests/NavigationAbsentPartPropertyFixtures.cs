// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Runtime.CompilerServices;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CsCheck;
using ReactiveUI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using PageControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
using TypedPageControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl<CrissCross.Avalonia.UI.Tests.NavigationAbsentPartPropertyFixtures.PageModel>;
#else
using CrissCross.Avalonia.UI.Controls;
using PageControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
using TypedPageControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl<CrissCross.Avalonia.UI.Tests.NavigationAbsentPartPropertyFixtures.PageModel>;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the navigation absent part tests share.</summary>
internal static class NavigationAbsentPartPropertyFixtures
{
    /// <summary>The number of values each property is given.</summary>
    internal const int Samples = 10;

    /// <summary>Where the toggle button of a second template is among the buttons made.</summary>
    internal const int NewToggle = 2;

    /// <summary>The width of a bar.</summary>
    internal const double Width = 200;

    /// <summary>The height of a bar.</summary>
    internal const double Height = 40;

    /// <summary>Reads the text the debugger shows.</summary>
    /// <param name="page">The control.</param>
    /// <returns>The text.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_DebuggerDisplay")]
    internal static extern string Describe(PageControl page);

    /// <summary>A view model for a page.</summary>
    internal sealed class PageModel : RxObject;

    /// <summary>Makes a border for any page.</summary>
    internal sealed class Services : IServiceProvider
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => new global::Avalonia.Controls.Border();
    }

    /// <summary>A navigation control with the given text.</summary>
    /// <param name="text">The text, or <see langword="null"/>.</param>
    internal sealed class NamedPage(string? text) : PageControl
    {
        /// <inheritdoc/>
        public override string? ToString() => text;
    }

    /// <summary>A menu item written from the interface alone.</summary>
    internal sealed class OwnItem : INavigationViewItem
    {
        /// <inheritdoc/>
        public event EventHandler<RoutedEventArgs>? Click;

        /// <inheritdoc/>
        public string Id { get; } = nameof(OwnItem);

        /// <inheritdoc/>
        public object? Content { get; set; }

        /// <inheritdoc/>
        public IIconElement? Icon { get; set; }

        /// <inheritdoc/>
        public IList MenuItems { get; } = new List<object>();

        /// <inheritdoc/>
        public object? MenuItemsSource { get; set; }

        /// <inheritdoc/>
        public bool IsActive { get; private set; }

        /// <inheritdoc/>
        public bool IsExpanded { get; set; }

        /// <inheritdoc/>
        public bool HasMenuItems => MenuItems.Count > 0;

        /// <inheritdoc/>
        public string TargetPageTag { get; set; } = string.Empty;

        /// <inheritdoc/>
        public Type? TargetPageType { get; set; }

        /// <inheritdoc/>
        public Type? TargetViewModelType { get; set; }

        /// <inheritdoc/>
        public string? TargetHostName { get; set; }

        /// <inheritdoc/>
        public InfoBadge? InfoBadge { get; set; }

        /// <inheritdoc/>
        public NavigationCacheMode NavigationCacheMode { get; set; }

        /// <inheritdoc/>
        public IControlTemplate? Template { get; set; }

        /// <inheritdoc/>
        public INavigationViewItem? NavigationViewItemParent { get; set; }

        /// <inheritdoc/>
        public bool IsMenuElement { get; set; }

        /// <inheritdoc/>
        public void Activate(INavigationView navigationView)
        {
            IsActive = true;
            Click?.Invoke(this, new());
        }

        /// <inheritdoc/>
        public void Deactivate(INavigationView navigationView) => IsActive = false;
    }
}
