// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.Maui.Controls;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui;
using ReactiveUI.Binding.Reactive;
#else
using CrissCross.Maui;
using ReactiveUI.Binding;
#endif

namespace CrissCross.Maui.Tests;

/// <summary>Holds the views, view models and locator used by the navigation shell tests.</summary>
internal static class NavigationShellDoubles
{
    /// <summary>Creates a test page by the name of its type.</summary>
    /// <param name="pageType">The name of a page type declared here.</param>
    /// <returns>The page, which is a <see cref="TestPage"/> when the name is not one of the marked pages.</returns>
    internal static TestPage CreatePage(string pageType) => pageType switch
    {
        nameof(StillPage) => new StillPage(),
        nameof(DerivedStillPage) => new DerivedStillPage(),
        _ => new TestPage(),
    };

    /// <summary>Creates a shell that exposes its protected members.</summary>
    /// <returns>The shell.</returns>
    internal static NavigationShellProbe CreateShell() => new();

    /// <summary>Exposes the protected members of the shell.</summary>
    internal sealed class NavigationShellProbe : NavigationShell
    {
        /// <summary>Projects an object to a page.</summary>
        /// <param name="value">The value to project.</param>
        /// <returns>The page, when the value is one.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Page? ProjectPage(object value) => ToPage(value);

        /// <summary>Calls the protected release method.</summary>
        /// <param name="disposing">Whether managed resources are released.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Release(bool disposing) => Dispose(disposing);
    }

    /// <summary>Provides a routed view model that records the parameters of its navigation events.</summary>
    internal class RecordingViewModel : RxObject
    {
        /// <summary>Gets the parameters of the navigations that arrived here, in order.</summary>
        public List<object?> Arrivals { get; } = [];

        /// <summary>Gets the parameters of the navigations that asked to leave here, in order.</summary>
        public List<object?> Departures { get; } = [];

        /// <inheritdoc/>
        public override void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables) => Arrivals.Add(e.NavigationParameter);

        /// <inheritdoc/>
        public override void WhenNavigating(IViewModelNavigatingEventArgs e) => Departures.Add(e.NavigationParameter);
    }

    /// <summary>Provides a routed view model.</summary>
    internal sealed class TestViewModel : RecordingViewModel;

    /// <summary>Provides a second kind of routed view model.</summary>
    internal sealed class OtherViewModel : RecordingViewModel;

    /// <summary>Provides a view model that the application locator cannot supply.</summary>
    internal sealed class UnregisteredViewModel : RxObject;

    /// <summary>Provides a routed page view.</summary>
    internal class TestPage : ContentPage, IViewFor<TestViewModel>, INotifiyNavigation
    {
        /// <inheritdoc/>
        public bool ISetupNavigatedTo { get; set; }

        /// <inheritdoc/>
        public bool ISetupNavigatedFrom { get; set; }

        /// <inheritdoc/>
        public bool ISetupNavigating { get; set; }

        /// <inheritdoc/>
        public CompositeDisposable CleanUp { get; } = new();

        /// <inheritdoc/>
        public TestViewModel? ViewModel { get; set; }

        /// <inheritdoc/>
        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (TestViewModel?)value;
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        /// <summary>Releases the subscriptions of the page.</summary>
        /// <param name="disposing">Whether managed resources are released.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!disposing)
            {
                return;
            }

            CleanUp.Dispose();
        }
    }

    /// <summary>Provides a page that asks for no animation.</summary>
    [ExcludeFromViewRegistration]
    internal class StillPage : TestPage, INavigationAnimationPreference
    {
        /// <inheritdoc/>
        public bool AnimatesNavigation => false;
    }

    /// <summary>Provides a page that inherits the request for no animation.</summary>
    [ExcludeFromViewRegistration]
    internal sealed class DerivedStillPage : StillPage;

    /// <summary>Provides a view that is not a page and accepts any view model.</summary>
    internal sealed class PlainView : IViewFor
    {
        /// <inheritdoc/>
        public object? ViewModel { get; set; }
    }

    /// <summary>Supplies a new page for every request and records the contracts asked for.</summary>
    internal sealed class RecordingViewLocator : IViewLocator
    {
        /// <summary>Gets the contracts asked for, in order.</summary>
        public List<string?> Contracts { get; } = [];

        /// <summary>Finds a view for a view model.</summary>
        /// <typeparam name="TViewModel">The view model type.</typeparam>
        /// <param name="viewModel">The view model.</param>
        /// <param name="contract">The contract.</param>
        /// <returns>A new view.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        IViewFor? IViewLocator.ResolveView<TViewModel>(TViewModel viewModel, string? contract)
            where TViewModel : class => Create(viewModel, contract);

        /// <summary>Finds a view for an object.</summary>
        /// <param name="viewModel">The view model.</param>
        /// <param name="contract">The contract.</param>
        /// <returns>A new view.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        IViewFor? IViewLocator.ResolveView(object? viewModel, string? contract) => Create(viewModel, contract);

        /// <summary>Finds a view from the runtime type of a view model.</summary>
        /// <param name="viewModel">The view model.</param>
        /// <param name="contract">The contract.</param>
        /// <returns>A new page.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        IViewFor? IViewLocator.ResolveViewUnsafe(object? viewModel, string? contract) => ((IViewLocator)this).ResolveView(viewModel, contract);

        /// <summary>Records a contract and creates a view that can hold the view model.</summary>
        /// <param name="viewModel">The view model asked for.</param>
        /// <param name="contract">The contract.</param>
        /// <returns>A plain view for the second view model kind, otherwise a page that already holds a view model.</returns>
        private IViewFor Create(object? viewModel, string? contract)
        {
            Contracts.Add(contract);
            return viewModel is OtherViewModel ? new PlainView() : new TestPage { ViewModel = new() };
        }
    }
}
