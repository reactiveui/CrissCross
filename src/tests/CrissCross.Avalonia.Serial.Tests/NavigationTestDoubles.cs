// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
using ReactiveUI.Binding.Reactive;
#else
using CrissCross.Avalonia;
using ReactiveUI;
using ReactiveUI.Binding;
#endif

namespace CrissCross.Avalonia.Tests;

/// <summary>The view models, views, hosts and helpers the navigation tests share.</summary>
internal static class NavigationTestDoubles
{
    /// <summary>Gets presenter names: the two of the templates, near misses, none, and any other.</summary>
    internal static Gen<string?> PresenterNames { get; } = Gen.OneOf(
        Gen.OneOf("PART_ContentPresenter", "PART_ContentPresenter2"),
        Gen.OneOf(null, string.Empty, "part_contentpresenter", "PART_ContentPresenter "),
        Gen.String.Select(static text => (string?)text));

    /// <summary>Makes a host name no other test uses, because hosts are registered process wide.</summary>
    /// <param name="prefix">A word that says what the host is for.</param>
    /// <returns>The host name.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string UniqueName(string prefix) => $"{prefix}-{Guid.NewGuid():N}";

    /// <summary>Creates a set up host that can find views.</summary>
    /// <param name="hostName">The host name, which must be unique to the test.</param>
    /// <returns>The host.</returns>
    internal static ViewModelRoutedViewHost CreateHost(string hostName)
    {
        var window = new TestNavigationWindow { HostName = hostName };
        var host = window.NavigationFrame!;
        host.ViewLocator = new PageViewLocator();
        window.SetMainNavigationHost(host);
        return host;
    }

    /// <summary>Creates a set up host that can find views, and gives the window that owns it.</summary>
    /// <param name="hostName">The host name, which must be unique to the test.</param>
    /// <param name="locator">The locator the host finds views with.</param>
    /// <returns>The window.</returns>
    internal static TestNavigationWindow CreateOwner(string hostName, PageViewLocator locator)
    {
        var window = new TestNavigationWindow { HostName = hostName };
        var host = window.NavigationFrame!;
        host.ViewLocator = locator;
        window.SetMainNavigationHost(host);
        return window;
    }

    /// <summary>Gets whether a host can still be reached under a name.</summary>
    /// <param name="hostName">The name, which no other host may use.</param>
    /// <returns>Whether a host is registered under the name.</returns>
    internal static bool IsRegistered(string hostName)
    {
        try
        {
            _ = new HostedNavigator().NavigateBack(hostName, null);
            return true;
        }
        catch (KeyNotFoundException)
        {
            return false;
        }
    }

    /// <summary>One request a locator received.</summary>
    /// <param name="ViewModel">The view model it was asked about.</param>
    /// <param name="Contract">The contract it was given.</param>
    /// <param name="ByRuntimeType">Whether the view was asked for by the runtime type of the view model.</param>
    internal readonly record struct Lookup(object? ViewModel, string? Contract, bool ByRuntimeType);

    /// <summary>A caller that reaches hosts by name.</summary>
    internal sealed class HostedNavigator : IUseHostedNavigation
    {
        /// <summary>Gets no name, because each request names its host.</summary>
        public string? Name => null;
    }

    /// <summary>A view model that keeps the navigations that reached it.</summary>
    internal class RecordingViewModel : RxObject
    {
        /// <summary>Gets the navigations to this view model, oldest first.</summary>
        internal List<IViewModelNavigationEventArgs> Arrivals { get; } = [];

        /// <inheritdoc/>
        public override void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
        {
            Arrivals.Add(e);
            base.WhenNavigatedTo(e, disposables);
        }
    }

    /// <summary>The first view model navigated to.</summary>
    internal sealed class PageViewModel : RecordingViewModel;

    /// <summary>The second view model navigated to.</summary>
    internal sealed class OtherViewModel : RecordingViewModel;

    /// <summary>The view of one view model type.</summary>
    /// <typeparam name="TViewModel">The view model type.</typeparam>
    internal sealed class PageView<TViewModel> : Control, IViewFor<TViewModel>
        where TViewModel : class
    {
        /// <summary>Gets or sets the view model.</summary>
        public TViewModel? ViewModel { get; set; }

        /// <inheritdoc/>
        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (TViewModel?)value;
        }
    }

    /// <summary>Finds a <see cref="PageView{TViewModel}"/> for every view model.</summary>
    internal sealed class PageViewLocator : IViewLocator
    {
        /// <summary>Gets the requests received, oldest first.</summary>
        internal List<Lookup> Lookups { get; } = [];

        /// <summary>Gets or sets a value indicating whether the locator finds no view.</summary>
        internal bool FindsNothing { get; set; }

        /// <summary>Gets or sets the view model that found views already have.</summary>
        internal object? PresetViewModel { get; set; }

        /// <inheritdoc/>
        public IViewFor? ResolveView<TViewModel>(TViewModel viewModel, string? contract)
            where TViewModel : class
        {
            Lookups.Add(new(viewModel, contract, ByRuntimeType: false));
            return Find((IViewFor<TViewModel>)new PageView<TViewModel>());
        }

        /// <inheritdoc/>
        public IViewFor? ResolveView(object? viewModel, string? contract)
        {
            Lookups.Add(new(viewModel, contract, ByRuntimeType: true));
            return Find(viewModel is OtherViewModel ? new PageView<OtherViewModel>() : new PageView<PageViewModel>());
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IViewFor? ResolveViewUnsafe(object? viewModel, string? contract) => ResolveView(viewModel, contract);

        /// <summary>Gives back a view, unless the locator finds none.</summary>
        /// <param name="view">The view made for the request.</param>
        /// <returns>The view, or <see langword="null"/>.</returns>
        private IViewFor? Find(IViewFor view)
        {
            if (FindsNothing)
            {
                return null;
            }

            if (PresetViewModel is not null)
            {
                view.ViewModel = PresetViewModel;
            }

            return view;
        }
    }

    /// <summary>Exposes the protected parts of a transition control.</summary>
    internal sealed class OpenTransitionControl : ReactiveTransitioningContentControl
    {
        /// <summary>Runs the disposal override.</summary>
        /// <param name="disposing">Whether managed resources are released.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Release(bool disposing) => Dispose(disposing);

        /// <summary>Registers a presenter.</summary>
        /// <param name="presenter">The presenter.</param>
        /// <returns>Whether it was accepted.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool Register(ContentPresenter presenter) => RegisterContentPresenter(presenter);
    }

    /// <summary>Exposes the protected parts of a navigation window.</summary>
    internal sealed class TestNavigationWindow : NavigationWindow
    {
        /// <summary>Initializes the window.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void InitializeForTest() => OnInitialized();

        /// <summary>Closes the window.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void CloseForTest() => OnClosed(EventArgs.Empty);

        /// <summary>Registers a presenter.</summary>
        /// <param name="presenter">The presenter.</param>
        /// <returns>Whether it was accepted.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool Register(ContentPresenter presenter) => RegisterContentPresenter(presenter);
    }

    /// <summary>Exposes the protected parts of a typed navigation window.</summary>
    internal sealed class TestTypedNavigationWindow : NavigationWindow<PageViewModel>
    {
        /// <summary>Registers a presenter.</summary>
        /// <param name="presenter">The presenter.</param>
        /// <returns>Whether it was accepted.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool Register(ContentPresenter presenter) => RegisterContentPresenter(presenter);
    }

    /// <summary>Exposes the protected parts of a typed navigation control.</summary>
    [ExcludeFromViewRegistration]
    internal sealed class TestTypedNavigationUserControl : NavigationUserControl<PageViewModel>
    {
        /// <summary>Runs the control's initialization hook without attaching it to a window.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void InitializeForTest() => OnInitialized();

        /// <summary>Registers a presenter.</summary>
        /// <param name="presenter">The presenter.</param>
        /// <returns>Whether it was accepted.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool Register(ContentPresenter presenter) => RegisterContentPresenter(presenter);
    }

    /// <summary>Exposes the protected parts of a navigation control.</summary>
    internal sealed class TestNavigationUserControl : NavigationUserControl
    {
        /// <summary>Runs the control's initialization hook without attaching it to a window.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void InitializeForTest() => OnInitialized();

        /// <summary>Registers a presenter.</summary>
        /// <param name="presenter">The presenter.</param>
        /// <returns>Whether it was accepted.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool Register(ContentPresenter presenter) => RegisterContentPresenter(presenter);
    }
}
