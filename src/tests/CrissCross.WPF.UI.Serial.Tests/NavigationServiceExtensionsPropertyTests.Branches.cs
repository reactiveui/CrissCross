// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>NavigationServiceExtensions</c>.</summary>
public sealed class NavigationServiceExtensionsPropertyTests
{
    /// <summary>The pane mode reaches a control when the service has one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetPaneDisplayMode_ReachesTheControlIfThereIsOne()
    {
        INavigationService? missing = null;
        var none = missing!.SetPaneDisplayMode(NavigationViewPaneDisplayMode.Left) is null;
        NavigationService service = new(null!);
        Uncontrolled bare = new();
        var without = ReferenceEquals(bare.SetPaneDisplayMode(NavigationViewPaneDisplayMode.Left), bare);
        NavigationView view = new();
        service.SetNavigationControl(view);
        _ = service.SetPaneDisplayMode(NavigationViewPaneDisplayMode.Top);
        await Assert.That(none && without && view.PaneDisplayMode == NavigationViewPaneDisplayMode.Top).IsTrue();
    }

    /// <summary>The built in service refuses the request before it has a control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetPaneDisplayMode_WithoutAControl_Throws()
    {
        NavigationService service = new(null!);
        await Assert.That(() => service.SetPaneDisplayMode(NavigationViewPaneDisplayMode.Left)).Throws<ArgumentNullException>();
    }

    /// <summary>A service that has no control yet.</summary>
    private sealed class Uncontrolled : INavigationService
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Navigate(Type pageType) => false;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Navigate(Type pageType, object? dataContext) => false;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Navigate(string pageIdOrTargetTag) => false;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Navigate(string pageIdOrTargetTag, object? dataContext) => false;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool NavigateWithHierarchy(Type pageType) => false;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool NavigateWithHierarchy(Type pageType, object? dataContext) => false;

        /// <inheritdoc/>
        public INavigationView GetNavigationControl() => null!;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetNavigationControl(INavigationView navigation) => ArgumentNullException.ThrowIfNull(navigation);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetPageService(IPageService pageService) => ArgumentNullException.ThrowIfNull(pageService);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool GoBack() => false;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool GoForward() => false;
    }
}
