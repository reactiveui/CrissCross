// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Splat;

namespace CrissCross.Tests;

/// <summary>The hosts and view models that the navigation call properties use.</summary>
internal static class NavigationDoubles
{
    /// <summary>The operation a host records when asked to navigate.</summary>
    internal const string Navigated = "navigate";

    /// <summary>The operation a host records when asked to navigate and clear its history.</summary>
    internal const string Reset = "reset";

    /// <summary>The operation a host records when given a resolved view model and view.</summary>
    internal const string Resolved = "resolved";

    /// <summary>The operation a host records when asked to navigate back.</summary>
    internal const string WentBack = "back";

    /// <summary>The operation a host records when asked to clear its history.</summary>
    internal const string Cleared = "clear";

    /// <summary>The contract that the second target is registered under.</summary>
    internal const string Contract = "contract";

    /// <summary>The view models that navigation can find.</summary>
    internal sealed class Services : IDisposable
    {
        /// <summary>Gets the view model registered without a contract.</summary>
        public TargetModel Plain { get; } = new();

        /// <summary>Gets the view model registered under <see cref="Contract"/>.</summary>
        public TargetModel Contracted { get; } = new();

        /// <inheritdoc/>
        public void Dispose()
        {
            Plain.Dispose();
            Contracted.Dispose();
        }

        /// <summary>Registers the view models with the locator and the navigation registry.</summary>
        /// <returns>The registered services.</returns>
        internal static Services Register()
        {
            var services = new Services();
            var resolver = AppLocator.CurrentMutable;
            resolver.UnregisterAll<TargetModel>();
            resolver.UnregisterAll<TargetModel>(Contract);
            resolver.RegisterConstant(services.Plain);
            resolver.RegisterConstant(services.Contracted, Contract);
            var registry = new NavigationRegistry();
            _ = registry.Register<TargetModel, TargetView>(_ => services.Plain, static _ => new(), null);
            _ = registry.Register<TargetModel, TargetView>(_ => services.Contracted, static _ => new(), Contract);
            resolver.UnregisterAll<IBidirectionalNavigator>();
            resolver.UnregisterAll<INavigationRegistry>();
            resolver.RegisterConstant<INavigationRegistry>(registry);
            return services;
        }

        /// <summary>Gets the view model for a contract.</summary>
        /// <param name="contract">The contract.</param>
        /// <returns>The view model.</returns>
        internal TargetModel Target(string? contract) => contract is null ? Plain : Contracted;
    }

    /// <summary>The view model that the calls navigate to.</summary>
    [System.Diagnostics.DebuggerDisplay("TargetModel: {Name}")]
    internal sealed class TargetModel : RxObject;

    /// <summary>The view of <see cref="TargetModel"/>.</summary>
    internal sealed class TargetView : IViewFor<TargetModel>
    {
        /// <inheritdoc/>
        public TargetModel? ViewModel { get; set; }

        /// <inheritdoc/>
        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (TargetModel?)value;
        }
    }

    /// <summary>A host that records what it is asked to do.</summary>
    internal sealed class RecordingHost : IResolvedViewModelRoutedViewHost, IDisposable
    {
        /// <summary>Gets the calls, in order. A repeated navigation back is recorded once.</summary>
        public List<Call> Calls { get; } = [];

        /// <summary>Gets the back answer that the host publishes.</summary>
        public StateSignal<bool?> Back { get; } = new(null);

        /// <summary>Gets the number of times the host was set up.</summary>
        public int Setups { get; private set; }

        /// <inheritdoc/>
        public ObservableCollection<Type?> NavigationStack { get; } = [];

        /// <inheritdoc/>
        public IObservable<INotifiyRoutableViewModel> CurrentViewModel { get; } = new Signal<INotifiyRoutableViewModel>();

        /// <inheritdoc/>
        public bool? CanNavigateBack { get; set; }

        /// <inheritdoc/>
        public IObservable<bool?> CanNavigateBackObservable => Back;

        /// <inheritdoc/>
        public bool? NavigateBackIsEnabled { get; set; }

        /// <inheritdoc/>
        public string Name { get; set; } = string.Empty;

        /// <inheritdoc/>
        public string HostName { get; set; } = Guid.NewGuid().ToString();

        /// <inheritdoc/>
        public bool RequiresSetup { get; set; }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ClearHistory() => Calls.Add(new(Cleared));

        /// <inheritdoc/>
        public void Setup() => Setups++;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Navigate<TViewModel>(TViewModel viewModel, string? contract, object? parameter)
            where TViewModel : class, IRxObject => Calls.Add(new(Navigated, viewModel, contract, parameter));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Navigate(IRxObject viewModel, string? contract, object? parameter) => Calls.Add(new(Navigated, viewModel, contract, parameter));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Navigate(NavigationResolution resolution) => Calls.Add(new(Resolved, resolution.ViewModel, resolution.Contract, resolution.Parameter));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void NavigateAndReset<TViewModel>(TViewModel viewModel, string? contract, object? parameter)
            where TViewModel : class, IRxObject => Calls.Add(new(Reset, viewModel, contract, parameter));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void NavigateAndReset(IRxObject viewModel, string? contract, object? parameter) => Calls.Add(new(Reset, viewModel, contract, parameter));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void NavigateAndReset(NavigationResolution resolution) => Calls.Add(new(Reset, resolution.ViewModel, resolution.Contract, resolution.Parameter));

        /// <inheritdoc/>
        public IRxObject? NavigateBack(object? parameter)
        {
            if (Calls.Count == 0 || Calls[^1].Name != WentBack)
            {
                Calls.Add(new(WentBack, Parameter: parameter));
            }

            return null;
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Refresh() => Calls.Add(new("refresh"));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => Back.Dispose();
    }

    /// <summary>What a host was asked to do.</summary>
    /// <param name="Name">The operation.</param>
    /// <param name="Model">The view model.</param>
    /// <param name="Contract">The contract.</param>
    /// <param name="Parameter">The parameter.</param>
    internal sealed record Call(string Name, IRxObject? Model = null, string? Contract = null, object? Parameter = null);
}
