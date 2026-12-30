// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the registry and its navigator against a dictionary model of the registrations.</summary>
public sealed class NavigationRegistryPropertyTests
{
    /// <summary>The largest number of registrations to try.</summary>
    private const int MaximumRegistrations = 6;

    /// <summary>Contracts, several of which mean no contract.</summary>
    private static readonly Gen<string?> Contract = Gen.OneOf(null, string.Empty, " ", "a", "A");

    /// <summary>A registration or lookup: which view model, which view and which contract.</summary>
    private static readonly Gen<RegistrationChoice> Choice = Gen.Select(
        Gen.Bool,
        Gen.Bool,
        Contract,
        static (otherModel, otherView, contract) => new RegistrationChoice(otherModel, otherView, contract));

    /// <summary>Checks registration rejects taken keys, and resolution finds exactly what was registered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Registry_ResolvesWhatWasRegistered()
    {
        var inputs = Gen.Select(Choice.Array[0, MaximumRegistrations], Choice, Gen.Bool, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (registrations, lookup, byView) = input;
            var registry = new NavigationRegistry();
            var models = new Dictionary<ModelKey, bool>();
            var views = new Dictionary<ViewKey, bool>();
            foreach (var (otherModel, otherView, contract) in registrations)
            {
                var name = Normalize(contract);
                var modelKey = new ModelKey(otherModel, name);
                var viewKey = new ViewKey(otherModel, otherView, name);
                var modelTaken = models.ContainsKey(modelKey);
                var viewTaken = views.ContainsKey(viewKey);
                NavigationSourceKind? rejected = null;
                try
                {
                    Register(registry, otherModel, otherView, contract);
                }
                catch (NavigationRegistrationException exception)
                {
                    rejected = exception.SourceKind;
                }

                if (rejected != Conflict(modelTaken, viewTaken))
                {
                    return false;
                }

                if (modelTaken || viewTaken)
                {
                    continue;
                }

                models.Add(modelKey, otherView);
                views.Add(viewKey, true);
            }

            return byView ? ResolvesView(registry, views, lookup) : ResolvesModel(registry, models, lookup);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the typed requests use a supplied instance and keep the parameter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedRequests_UseSuppliedInstances()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Contract, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (contract, supplyModel, supplyView, holdsModel) = input;
            var registry = new NavigationRegistry();
            _ = registry.Register<Model<int>, View<int, int>>(static _ => new(), static _ => new(), contract);
            var navigator = registry.CreateNavigator();
            var parameter = new object();
            var options = new NavigationRequestOptions { Contract = contract, Parameter = parameter };
            using var model = new Model<int>();
            var view = new View<int, int> { ViewModel = holdsModel ? model : null };

            var modelRequest = new ViewModelNavigationRequest<Model<int>, View<int, int>> { ViewModel = supplyModel ? model : null, Options = options };
            var viewRequest = new ViewNavigationRequest<Model<int>, View<int, int>> { View = supplyView ? view : null, Options = options };
            var byModel = Capture(navigator.NavigateViewModel(modelRequest)).Value!;
            var byView = Capture(navigator.NavigateView(viewRequest)).Value!;

            return ReferenceEquals(byModel.ViewModel, model) == supplyModel
                && ReferenceEquals(byModel.View.ViewModel, byModel.ViewModel)
                && ReferenceEquals(byView.View, view) == supplyView
                && ReferenceEquals(byView.ViewModel, model) == (supplyView && holdsModel)
                && ReferenceEquals(byView.View.ViewModel, byView.ViewModel)
                && byModel.Contract == (string.IsNullOrWhiteSpace(contract) ? null : contract)
                && ReferenceEquals(byModel.Parameter, parameter)
                && ReferenceEquals(byView.Parameter, parameter)
                && byModel.NavigationType == NavigationType.New
                && byView.NavigationType == NavigationType.New;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a cancelled request fails, and the key requests look up their type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task KeyRequests_HonorCancellation()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (cancelled, byView) = input;
            var registry = new NavigationRegistry();
            _ = registry.Register(new NavigationRegistration<IRxObject, Model<int>, IViewFor, View<int, int>>(static _ => new(), static _ => new()));
            var navigator = registry.CreateNavigator(null);
            using var source = new CancellationTokenSource();
            if (cancelled)
            {
                source.Cancel();
            }

            var options = new NavigationRequestOptions { CancellationToken = source.Token };
            var (resolution, error) = byView
                ? Capture(navigator.NavigateView(new NavigationKeyRequest<IViewFor> { Options = options }))
                : Capture(navigator.NavigateViewModel(new NavigationKeyRequest<IRxObject> { Options = options }));

            return cancelled
                ? error is OperationCanceledException && resolution is null
                : error is null && resolution is { ViewModel: Model<int>, View: View<int, int> };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks registration requires both factories and a registration.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullRegistrations_AreRejected()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.OptionalText, static contract =>
        {
            var registry = new NavigationRegistry();
            return Nulls.Rejected(
                    () => _ = registry.Register<TestNavigationViewModel, TestNavigationView>(null!, static _ => new(), contract),
                    Nulls.CreateViewModel)
                && Nulls.Rejected(
                    () => _ = registry.Register<TestNavigationViewModel, TestNavigationView>(static _ => new(), null!, contract),
                    Nulls.CreateView)
                && Nulls.Rejected(
                    () => _ = registry.Register<TestNavigationViewModel, TestNavigationViewModel, TestNavigationView, TestNavigationView>(null!),
                    Nulls.Registration);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Gets which key a registration should be rejected for; the view model is checked first.</summary>
    /// <param name="modelTaken">Whether the view model key is taken.</param>
    /// <param name="viewTaken">Whether the view key is taken.</param>
    /// <returns>The source kind, or <see langword="null"/> when both keys are free.</returns>
    private static NavigationSourceKind? Conflict(bool modelTaken, bool viewTaken)
    {
        if (modelTaken)
        {
            return NavigationSourceKind.ViewModel;
        }

        return viewTaken ? NavigationSourceKind.View : null;
    }

    /// <summary>Gets the model's name for a contract.</summary>
    /// <param name="contract">The contract.</param>
    /// <returns>The contract, or empty when it means none.</returns>
    private static string Normalize(string? contract) => string.IsNullOrWhiteSpace(contract) ? string.Empty : contract;

    /// <summary>Registers one of the four view model and view pairs.</summary>
    /// <param name="registry">The registry.</param>
    /// <param name="otherModel">Whether to use the second view model type.</param>
    /// <param name="otherView">Whether to use the second view type.</param>
    /// <param name="contract">The contract.</param>
    private static void Register(NavigationRegistry registry, bool otherModel, bool otherView, string? contract) =>
        _ = otherModel
            ? RegisterStringModel(registry, otherView, contract)
            : RegisterIntModel(registry, otherView, contract);

    /// <summary>Registers the first view model type with one of its views.</summary>
    /// <param name="registry">The registry.</param>
    /// <param name="otherView">Whether to use the second view type.</param>
    /// <param name="contract">The contract.</param>
    /// <returns>The registry, ready for the next registration of the first type.</returns>
    private static INavigationRegistry RegisterIntModel(NavigationRegistry registry, bool otherView, string? contract) =>
        otherView
            ? registry.Register<Model<int>, View<int, string>>(static _ => new(), static _ => new(), contract)
            : registry.Register<Model<int>, View<int, int>>(static _ => new(), static _ => new(), contract);

    /// <summary>Registers the second view model type with one of its views.</summary>
    /// <param name="registry">The registry.</param>
    /// <param name="otherView">Whether to use the second view type.</param>
    /// <param name="contract">The contract.</param>
    /// <returns>The registry, ready for the next registration of the second type.</returns>
    private static INavigationRegistry RegisterStringModel(NavigationRegistry registry, bool otherView, string? contract) =>
        otherView
            ? registry.Register<Model<string>, View<string, string>>(static _ => new(), static _ => new(), contract)
            : registry.Register<Model<string>, View<string, int>>(static _ => new(), static _ => new(), contract);

    /// <summary>Checks a lookup by view model type.</summary>
    /// <param name="registry">The registry.</param>
    /// <param name="models">The registrations by view model and contract.</param>
    /// <param name="lookup">The lookup.</param>
    /// <returns>Whether the navigator agrees with the model.</returns>
    private static bool ResolvesModel(
        NavigationRegistry registry,
        Dictionary<ModelKey, bool> models,
        RegistrationChoice lookup)
    {
        var key = lookup.OtherModel ? typeof(Model<string>) : typeof(Model<int>);
        var (resolution, error) = Capture(registry.CreateNavigator().NavigateViewModel(key, new() { Contract = lookup.Contract }));
        if (models.TryGetValue(new(lookup.OtherModel, Normalize(lookup.Contract)), out var otherView))
        {
            return resolution is not null
                && resolution.ViewModel.GetType() == key
                && resolution.View.GetType().GenericTypeArguments[1] == (otherView ? typeof(string) : typeof(int))
                && ReferenceEquals(resolution.View.ViewModel, resolution.ViewModel);
        }

        List<string> known = [];
        foreach (var (model, contract) in models.Keys)
        {
            if (model == lookup.OtherModel)
            {
                known.Add(contract);
            }
        }

        return Reports(error, NavigationSourceKind.ViewModel, key, lookup.Contract, known);
    }

    /// <summary>Checks a lookup by view type.</summary>
    /// <param name="registry">The registry.</param>
    /// <param name="views">The registrations by view and contract.</param>
    /// <param name="lookup">The lookup.</param>
    /// <returns>Whether the navigator agrees with the model.</returns>
    private static bool ResolvesView(
        NavigationRegistry registry,
        Dictionary<ViewKey, bool> views,
        RegistrationChoice lookup)
    {
        var intKey = lookup.OtherView ? typeof(View<int, string>) : typeof(View<int, int>);
        var stringKey = lookup.OtherView ? typeof(View<string, string>) : typeof(View<string, int>);
        var key = lookup.OtherModel ? stringKey : intKey;
        var (resolution, error) = Capture(registry.CreateNavigator().NavigateView(key, new() { Contract = lookup.Contract }));
        if (views.ContainsKey(new(lookup.OtherModel, lookup.OtherView, Normalize(lookup.Contract))))
        {
            return resolution is not null && resolution.View.GetType() == key && ReferenceEquals(resolution.View.ViewModel, resolution.ViewModel);
        }

        List<string> known = [];
        foreach (var (model, view, contract) in views.Keys)
        {
            if (model == lookup.OtherModel && view == lookup.OtherView)
            {
                known.Add(contract);
            }
        }

        return Reports(error, NavigationSourceKind.View, key, lookup.Contract, known);
    }

    /// <summary>Checks a failed lookup says what was asked for and which contracts exist.</summary>
    /// <param name="error">The error.</param>
    /// <param name="kind">The expected source kind.</param>
    /// <param name="key">The requested type.</param>
    /// <param name="contract">The requested contract.</param>
    /// <param name="known">The registered contracts for the type.</param>
    /// <returns>Whether the error describes the lookup.</returns>
    private static bool Reports(Exception? error, NavigationSourceKind kind, Type key, string? contract, List<string> known) =>
        error is NavigationResolutionException failure
        && failure.SourceKind == kind
        && failure.SourceKey == key
        && Normalize(failure.Contract) == Normalize(contract)
        && failure.KnownContracts.Count == known.Count
        && known.TrueForAll(name => Array.IndexOf([.. failure.KnownContracts], name.Length == 0 ? null : name) >= 0);

    /// <summary>Reads the single result of a navigation, which completes during subscription.</summary>
    /// <typeparam name="T">The result type.</typeparam>
    /// <param name="source">The navigation.</param>
    /// <returns>The result or the error.</returns>
    private static Captured<T> Capture<T>(IObservable<T> source)
        where T : class
    {
        T? value = null;
        Exception? error = null;
        using var subscription = source.Subscribe(result => value = result, failure => error = failure);
        return new(value, error);
    }

    /// <summary>A view model type.</summary>
    /// <typeparam name="TTag">Makes each view model type distinct.</typeparam>
    [System.Diagnostics.DebuggerDisplay("Model: {Name}")]
    private sealed class Model<TTag> : RxObject
    {
        /// <summary>Gets the type that tells this view model apart.</summary>
        public static Type Tag => typeof(TTag);
    }

    /// <summary>A view type.</summary>
    /// <typeparam name="TModelTag">The tag of the view model it shows.</typeparam>
    /// <typeparam name="TTag">Makes each view type distinct.</typeparam>
    [System.Diagnostics.DebuggerDisplay("View: {ViewModel}")]
    private sealed class View<TModelTag, TTag> : IViewFor<Model<TModelTag>>
    {
        /// <summary>Gets the type that tells this view apart.</summary>
        public static Type Tag => typeof(TTag);

        /// <inheritdoc/>
        public Model<TModelTag>? ViewModel { get; set; }

        /// <inheritdoc/>
        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (Model<TModelTag>?)value;
        }
    }
}
