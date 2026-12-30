// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Splat;

namespace CrissCross.Tests;

/// <summary>Tests how routed view hosts register and receive navigation requests.</summary>
public partial class ViewModelRoutedViewHostMixinsTests
{
    /// <summary>Installs a navigation registry that resolves one view model and view pair.</summary>
    /// <param name="viewModel">The view model the registry returns for the navigation key.</param>
    /// <param name="view">The view the registry returns with the view model.</param>
    /// <param name="contract">The optional contract that selects this pair.</param>
    private static void RegisterNavigationRegistry(
        NavigationTargetViewModel viewModel,
        NavigationTargetView view,
        string? contract)
    {
        var registry = new NavigationRegistry();
        _ = registry.Register(
            new NavigationRegistration<
                INavigationTargetViewModel,
                NavigationTargetViewModel,
                INavigationTargetView,
                NavigationTargetView
            >(_ => viewModel, _ => view)
            { Contract = contract, });

        RegisterNavigationRegistry(registry);
    }

    /// <summary>Replaces the registered navigation registry and navigator in the service locator.</summary>
    /// <param name="registry">The registry to install and use to create the new navigator.</param>
    private static void RegisterNavigationRegistry(NavigationRegistry registry)
    {
        AppLocator.CurrentMutable.UnregisterAll<IBidirectionalNavigator>();
        AppLocator.CurrentMutable.UnregisterAll<INavigationRegistry>();
        AppLocator.CurrentMutable.RegisterConstant<INavigationRegistry>(registry);
        AppLocator.CurrentMutable.RegisterConstant(registry.CreateNavigator());
    }

    /// <summary>Installs an empty registry so no navigation keys resolve.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void RegisterEmptyNavigationRegistry() => RegisterNavigationRegistry(new());

    /// <summary>Replaces the test view model registered for the given contract.</summary>
    /// <param name="viewModel">The view model the service locator should return.</param>
    /// <param name="contract">The optional contract for the registration.</param>
    private static void RegisterTestViewModel(TestViewModel viewModel, string? contract = null)
    {
        AppLocator.CurrentMutable.UnregisterAll<TestViewModel>(contract);
        AppLocator.CurrentMutable.RegisterConstant(viewModel, contract);
    }

    /// <summary>Implements the destination view model registered under the test navigation key.</summary>
    [System.Diagnostics.DebuggerDisplay("NavigationTargetViewModel: {NavigationScope}")]
    public sealed class NavigationTargetViewModel : RxObject, INavigationTargetViewModel
    {
        /// <summary>Gets the navigation scope.</summary>
        public string NavigationScope => "NavigationTarget";
    }

    /// <summary>Implements the destination view registered with the test view model.</summary>
    [System.Diagnostics.DebuggerDisplay("NavigationTargetView: {ViewScope}")]
    public sealed class NavigationTargetView : INavigationTargetView, IViewFor<NavigationTargetViewModel>
    {
        /// <summary>Gets the view scope.</summary>
        public string ViewScope => "NavigationTarget";

        /// <summary>Gets or sets the destination view model bound to this view.</summary>
        public NavigationTargetViewModel? ViewModel { get; set; }

        /// <summary>Gets or sets the destination view model through the non-generic view interface.</summary>
        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (NavigationTargetViewModel?)value;
        }
    }

    /// <summary>Supplies the route name used to register a test navigation host.</summary>
    /// <param name="name">The name to associate with the host.</param>
    [System.Diagnostics.DebuggerDisplay("TestSetNavigationViewModel: {ToString(),nq}")]
    public sealed class TestSetNavigationViewModel(string? name = TestDoubleHostName) : RxObject, ISetNavigation
    {
        string? ISetNavigation.Name => name;
    }

    /// <summary>Records navigation requests that already contain a resolved view model and view.</summary>
    /// <param name="name">The visual name of the host.</param>
    /// <param name="hostName">The logical route name, or null to use the visual name.</param>
    [System.Diagnostics.DebuggerDisplay("TestResolvedViewModelRoutedViewHost: {LastResolution}")]
    public sealed class TestResolvedViewModelRoutedViewHost(string name = TestDoubleHostName, string? hostName = null)
        : TestViewModelRoutedViewHost(name, hostName),
            IResolvedViewModelRoutedViewHost
    {
        /// <summary>Gets the last resolved request, or null before the host receives one.</summary>
        public NavigationResolution? LastResolution { get; private set; }

        /// <summary>Records a resolved request and appends its view model type to the history.</summary>
        /// <param name="resolution">The resolved view model, view, and request data.</param>
        public void Navigate(NavigationResolution resolution)
        {
            LastResolution = resolution;
            LastNavigationType = resolution.ViewModel.GetType();
            LastViewModel = resolution.ViewModel;
            LastContract = resolution.Contract;
            LastParameter = resolution.Parameter;
            NavigationStack.Add(resolution.ViewModel.GetType());
            CanNavigateBack = NavigationStack.Count > 1;
        }

        /// <summary>Records a resolved request and replaces the history with its destination type.</summary>
        /// <param name="resolution">The resolved view model, view, and request data.</param>
        public void NavigateAndReset(NavigationResolution resolution)
        {
            LastResolution = resolution;
            LastNavigationType = resolution.ViewModel.GetType();
            LastViewModel = resolution.ViewModel;
            LastContract = resolution.Contract;
            LastParameter = resolution.Parameter;
            NavigationStack.Clear();
            NavigationStack.Add(resolution.ViewModel.GetType());
            CanNavigateBack = false;
        }
    }

    /// <summary>Holds a string passed as navigation data in a test request.</summary>
    /// <param name="Value">The data to pass to the destination.</param>
    [System.Diagnostics.DebuggerDisplay("NavigationParameter: {ToString(),nq}")]
    public sealed record NavigationParameter(string Value);
}
