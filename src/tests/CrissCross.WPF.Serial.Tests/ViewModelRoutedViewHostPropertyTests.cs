// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Windows;
using CsCheck;
using ReactiveUI.Binding;
using Splat;
using TUnit.Core.Executors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Properties of the WPF routed view host.</summary>
[TestExecutor<WpfNavigationTestExecutor>]
public sealed partial class ViewModelRoutedViewHostPropertyTests
{
    /// <summary>The longest operation sequence.</summary>
    private const int MaximumSteps = 25;

    /// <summary>How much more often an ordinary call is made than a dispose call.</summary>
    private const int CommonWeight = 40;

    /// <summary>How far from the end of the history the previous entry is.</summary>
    private const int PreviousOffset = 2;

    /// <summary>The view contracts tried, including none and empty.</summary>
    private static readonly string?[] ContractChoices = [null, string.Empty, "compact", "detailed"];

    /// <summary>The overloads that carry a contract, options or a parameter.</summary>
    private static readonly Step[] CarryingSteps =
        [Step.InstanceOptions, Step.InstanceContract, Step.TypedOptions, Step.TypedContract, Step.Request, Step.Resolution];

    /// <summary>Generates navigation parameters, including none.</summary>
    private static readonly Gen<object?> Parameters = Gen.OneOf(
        Gen.Const(static () => (object?)null),
        Gen.Int.Select(static value => (object?)value),
        Gen.String.Select(static value => (object?)value));

    /// <summary>Generates blank host names.</summary>
    private static readonly Gen<string> Blanks = Gen.String[Gen.Char[" \t\r\n"], 0, 4];

    /// <summary>Generates non-blank host names.</summary>
    private static readonly Gen<string> HostNames = Gen.String[Gen.Char.AlphaNumeric, 1, 8];

    /// <summary>The calls made on a host.</summary>
    internal enum Step
    {
        /// <summary>Navigate an untyped instance.</summary>
        Instance = 0,

        /// <summary>Navigate an untyped instance with options.</summary>
        InstanceOptions = 1,

        /// <summary>Navigate an untyped instance with a contract.</summary>
        InstanceContract = 2,

        /// <summary>Navigate a typed instance.</summary>
        Typed = 3,

        /// <summary>Navigate a typed instance with options.</summary>
        TypedOptions = 4,

        /// <summary>Navigate a typed instance with a contract.</summary>
        TypedContract = 5,

        /// <summary>Navigate by type.</summary>
        Request = 6,

        /// <summary>Navigate a resolved pair.</summary>
        Resolution = 7,

        /// <summary>Navigate back.</summary>
        Back = 8,

        /// <summary>Clear the history.</summary>
        Clear = 9,

        /// <summary>Refresh the host.</summary>
        Refresh = 10,

        /// <summary>Set the host up again.</summary>
        Setup = 11,

        /// <summary>Turn back navigation on or off.</summary>
        ToggleBack = 12,

        /// <summary>Remove the content.</summary>
        EmptyContent = 13,

        /// <summary>Dispose the host.</summary>
        Dispose = 14,

        /// <summary>Run the finalizer path of dispose.</summary>
        DisposeUnmanaged = 15,
    }

    /// <summary>The calls with a null argument. Those before <see cref="Request"/> pass a null view model.</summary>
    private enum NullCall
    {
        /// <summary>A null view model for the untyped overload.</summary>
        InstanceViewModel = 0,

        /// <summary>A null view model with options.</summary>
        OptionsViewModel = 1,

        /// <summary>A null view model with a contract.</summary>
        ContractViewModel = 2,

        /// <summary>A null typed view model.</summary>
        TypedViewModel = 3,

        /// <summary>A null typed view model with options.</summary>
        TypedOptionsViewModel = 4,

        /// <summary>A null typed view model with a contract.</summary>
        TypedContractViewModel = 5,

        /// <summary>A null typed request.</summary>
        Request = 6,

        /// <summary>A null resolved pair.</summary>
        Resolution = 7,

        /// <summary>Null options for the untyped overload.</summary>
        Options = 8,

        /// <summary>Null options for the typed overload.</summary>
        TypedOptions = 9,
    }

    /// <summary>Gets one call and whether a navigation clears the history. Disposal is rare so sequences stay long.</summary>
    private static Gen<HostCall> Calls =>
        Gen.Select(
            Weighted.Choose(
                Weighted.Of(CommonWeight, Gen.Int[(int)Step.Instance, (int)Step.EmptyContent]),
                Weighted.Of(1, Gen.Int[(int)Step.Dispose, (int)Step.DisposeUnmanaged])),
            Gen.Bool,
            static (step, reset) => new HostCall((Step)step, reset));

    /// <summary>Verifies every overload and command leaves the host, its content and its streams agreeing with a plain list.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnySequence_MatchesASimpleHistory()
    {
        TestViewModel? fromViewType = null;
        AppLocator.CurrentMutable.Register<IViewFor<TestViewModel>>(() => new TestView { ViewModel = fromViewType });
        var checkedInputs = 0;
        Calls.Array[1, MaximumSteps].Sample(
            calls =>
            {
                checkedInputs++;
                var name = Guid.NewGuid().ToString();
                var host = Register(name);
                var model = new HostHistoryModel();
                var current = new List<object?>();
                var backStates = new List<bool?>();
                using var currentSubscription = host.CurrentViewModel.Subscribe(current.Add);
                using var backSubscription = host.CanNavigateBackObservable.Subscribe(backStates.Add);
                var agrees = true;
                foreach (var (step, reset) in calls)
                {
                    var next = new TestViewModel();
                    fromViewType = next;
                    agrees = Apply(host, model, step, reset, next) && Matches(host, model, current, backStates);
                    if (!agrees)
                    {
                        break;
                    }
                }

                var released = Release(host, name);
                return agrees && released;
            },
            iter: 200,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies the dependency properties and view locator return what was set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_AnyValues_RoundTrip()
    {
        var flag = Gen.OneOf<bool?>(null, false, true);
        var checkedInputs = 0;
        Gen.Select(Gen.String, flag, flag, Gen.Bool, Drawn.Of).Sample(
            (name, canGoBack, enabled, hasLocator) =>
            {
                checkedInputs++;
                IViewLocator? locator = hasLocator ? new TestViewLocator() : null;
                using var host = new ViewModelRoutedViewHost { HostName = name, CanNavigateBack = canGoBack, NavigateBackIsEnabled = enabled, ViewLocator = locator };
                return host.HostName == name
                    && Equals(host.GetValue(ViewModelRoutedViewHost.HostNameProperty), name)
                    && host.CanNavigateBack == canGoBack
                    && Equals(host.GetValue(ViewModelRoutedViewHost.CanNavigateBackProperty), canGoBack)
                    && host.NavigateBackIsEnabled == enabled
                    && Equals(host.GetValue(ViewModelRoutedViewHost.NavigateBackIsEnabledProperty), enabled)
                    && ReferenceEquals(host.ViewLocator, locator);
            },
            iter: 50,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies a new host takes whichever view locator the service locator holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_AnyRegisteredLocator_UsesIt()
    {
        var checkedInputs = 0;
        Gen.Int[1, 3].Sample(
            registrations =>
            {
                checkedInputs++;
                TestViewLocator? locator = null;
                for (var index = 0; index < registrations; index++)
                {
                    locator = new();
                    AppLocator.CurrentMutable.RegisterConstant<IViewLocator>(locator);
                }

                using var host = new ViewModelRoutedViewHost();
                return ReferenceEquals(host.ViewLocator, locator);
            },
            iter: 10,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies setup and template application refuse every blank name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Setup_AnyBlankName_Throws()
    {
        var checkedInputs = 0;
        Gen.Select(Blanks, Gen.Bool, Drawn.Of).Sample(
            (name, throughTemplate) =>
            {
                checkedInputs++;
                using var host = new ViewModelRoutedViewHost { HostName = name };
                try
                {
                    if (throughTemplate)
                    {
                        host.OnApplyTemplate();
                    }
                    else
                    {
                        host.Setup();
                    }

                    return false;
                }
                catch (ArgumentException)
                {
                    return true;
                }
            },
            iter: 50,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies applying the template lets a registered host of any name complete requests.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_AnyHostName_CompletesNavigation()
    {
        var checkedInputs = 0;
        HostNames.Sample(
            name =>
            {
                checkedInputs++;
                var host = Register(name);
                var window = new Window { Content = host };
                window.Show();
                WpfTestPump.Drain();
                var viewModel = new TestViewModel();
                host.Navigate(new NavigationResolution(viewModel, new TestView(), null, null, NavigationType.New));
                var shown = ReferenceEquals((host.Content as TestView)?.ViewModel, viewModel);
                window.Close();
                host.Dispose();
                return shown;
            },
            iter: 10,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies every contract reaches the locator and every parameter reaches both view models.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_AnyContractAndParameter_ReachesTheLocatorAndViewModels()
    {
        var registered = new TestViewModel();
        foreach (var contract in ContractChoices)
        {
            AppLocator.CurrentMutable.Register(() => registered, contract);
        }

        var call = Gen.Select(
            Gen.OneOf(CarryingSteps),
            Gen.Bool,
            Gen.OneOf(ContractChoices),
            Parameters,
            static (step, reset, contract, parameter) => new CarryingCall(step, reset, contract, parameter));
        var checkedInputs = 0;
        Gen.Select(call.Array[1, MaximumSteps], Parameters, Drawn.Of).Sample(
            (calls, backParameter) =>
            {
                checkedInputs++;
                var name = Guid.NewGuid().ToString();
                var host = Register(name);
                var locator = (TestViewLocator)host.ViewLocator!;
                TestViewModel? previous = null;
                var agrees = true;
                foreach (var (step, reset, contract, parameter) in calls)
                {
                    var next = new TestViewModel();
                    registered = next;
                    locator.Contracts.Clear();
                    Navigate(host, step, reset, next, new() { Contract = contract, Parameter = parameter });

                    // A resolved pair already has its view, so the locator is not asked.
                    string?[] asked = step == Step.Resolution ? [] : [contract];
                    agrees &= locator.Contracts.SequenceEqual(asked)
                        && next.Arrivals is [var arrived]
                        && Equals(arrived, parameter)
                        && (previous is null || Equals(previous.Departures[^1], parameter));
                    previous = next;
                }

                if (host.NavigationStack.Count > 1)
                {
                    var target = new TestViewModel();
                    registered = target;
                    agrees &= ReferenceEquals(host.NavigateBack(backParameter), target)
                        && target.Arrivals is [var arrived]
                        && Equals(arrived, backParameter)
                        && Equals(previous!.Departures[^1], backParameter);
                }

                var released = Release(host, name);
                return agrees && released;
            },
            iter: 100,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>
    /// Verifies null requests, resolutions and options are refused, a null view model is ignored,
    /// and neither changes the history.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_AnyNullArgument_LeavesTheHistoryUnchanged()
    {
        var checkedInputs = 0;
        Gen.Select(Gen.Int[0, 3], Gen.Enum<NullCall>().Array[1, MaximumSteps], Gen.Bool, Drawn.Of).Sample(
            (entries, calls, reset) =>
            {
                checkedInputs++;
                var name = Guid.NewGuid().ToString();
                var host = Register(name);
                using var recorder = new HostRecorder(host);
                _ = Fill(host, entries);
                var agrees = true;
                foreach (var call in calls)
                {
                    var before = recorder.Capture();
                    Exception? thrown = null;
                    try
                    {
                        NavigateWithNull(host, call, reset);
                    }
                    catch (ArgumentException exception)
                    {
                        thrown = exception;
                    }

                    agrees &= (call >= NullCall.Request ? thrown is ArgumentNullException : thrown is null) && recorder.Capture() == before;
                }

                var released = Release(host, name);
                return agrees && released;
            },
            iter: 100,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>
    /// Verifies forward requests change nothing without a view locator, or with one that finds nothing,
    /// while going back still uses the view already recorded.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_WithoutAViewForAnyRequest_ChangesNothing()
    {
        AppLocator.CurrentMutable.Register(static () => new TestViewModel());
        var call = Gen.Select(Gen.Int[(int)Step.Instance, (int)Step.Request], Gen.Bool, static (step, reset) => new HostCall((Step)step, reset));
        var checkedInputs = 0;
        Gen.Select(Gen.Int[0, 3], call.Array[1, MaximumSteps], Gen.Bool, Drawn.Of).Sample(
            (entries, calls, hasLocator) =>
            {
                checkedInputs++;
                var name = Guid.NewGuid().ToString();
                var host = Register(name);
                using var recorder = new HostRecorder(host);
                var views = Fill(host, entries);
                host.ViewLocator = hasLocator ? new TestViewLocator { FindsNothing = true } : null;
                var before = recorder.Capture();
                var agrees = true;
                foreach (var (step, reset) in calls)
                {
                    Navigate(host, step, reset, new(), new());
                    agrees &= recorder.Capture() == before;
                }

                if (entries > 1)
                {
                    agrees &= host.NavigateBack() is not null
                        && host.NavigationStack.Count == entries - 1
                        && ReferenceEquals(host.Content, views[^PreviousOffset]);
                }

                var released = Release(host, name);
                return agrees && released;
            },
            iter: 100,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Navigates forward a number of times with resolved pairs.</summary>
    /// <param name="host">The host.</param>
    /// <param name="entries">How many entries to add.</param>
    /// <returns>The views shown, oldest first.</returns>
    private static List<TestView> Fill(ViewModelRoutedViewHost host, int entries)
    {
        var views = new List<TestView>(entries);
        for (var index = 0; index < entries; index++)
        {
            var view = new TestView();
            views.Add(view);
            host.Navigate(new NavigationResolution(new TestViewModel(), view, null, null, NavigationType.New));
        }

        return views;
    }

    /// <summary>Makes one navigation call with a null argument.</summary>
    /// <param name="host">The host.</param>
    /// <param name="call">Which argument of which overload is null.</param>
    /// <param name="reset">Whether to use the overload that clears the history.</param>
    private static void NavigateWithNull(ViewModelRoutedViewHost host, NullCall call, bool reset)
    {
        if (call < NullCall.Request)
        {
            var step = call switch
            {
                NullCall.InstanceViewModel => Step.Instance,
                NullCall.OptionsViewModel => Step.InstanceOptions,
                NullCall.ContractViewModel => Step.InstanceContract,
                NullCall.TypedViewModel => Step.Typed,
                NullCall.TypedOptionsViewModel => Step.TypedOptions,
                _ => Step.TypedContract,
            };
            Navigate(host, step, reset, null!, new());
            return;
        }

        if (reset)
        {
            NavigateAndResetRefused(host, call);
            return;
        }

        NavigateRefused(host, call);
    }

    /// <summary>Calls an overload that refuses a null argument.</summary>
    /// <param name="host">The host.</param>
    /// <param name="call">Which argument of which overload is null.</param>
    private static void NavigateRefused(ViewModelRoutedViewHost host, NullCall call)
    {
        switch (call)
        {
            case NullCall.Request:
            {
                host.Navigate((NavigationKeyRequest<TestViewModel>)null!);
                break;
            }

            case NullCall.Resolution:
            {
                host.Navigate((NavigationResolution)null!);
                break;
            }

            case NullCall.Options:
            {
                host.Navigate((IRxObject)new TestViewModel(), null!);
                break;
            }

            default:
            {
                host.Navigate(new TestViewModel(), null!);
                break;
            }
        }
    }

    /// <summary>Calls an overload that clears the history and refuses a null argument.</summary>
    /// <param name="host">The host.</param>
    /// <param name="call">Which argument of which overload is null.</param>
    private static void NavigateAndResetRefused(ViewModelRoutedViewHost host, NullCall call)
    {
        switch (call)
        {
            case NullCall.Request:
            {
                host.NavigateAndReset((NavigationKeyRequest<TestViewModel>)null!);
                break;
            }

            case NullCall.Resolution:
            {
                host.NavigateAndReset((NavigationResolution)null!);
                break;
            }

            case NullCall.Options:
            {
                host.NavigateAndReset((IRxObject)new TestViewModel(), null!);
                break;
            }

            default:
            {
                host.NavigateAndReset(new TestViewModel(), null!);
                break;
            }
        }
    }

    /// <summary>Creates, registers and sets up a host.</summary>
    /// <param name="name">The host name.</param>
    /// <returns>The host.</returns>
    private static ExposedHost Register(string name)
    {
        ExposedHost host = new() { HostName = name, ViewLocator = new TestViewLocator() };
        new HostOwner(name).SetMainNavigationHost(host);
        return host;
    }

    /// <summary>Disposes a host, which must release it whatever calls came before.</summary>
    /// <param name="host">The host.</param>
    /// <param name="name">Its name.</param>
    /// <returns>Whether the host left the registry and refuses to be set up again.</returns>
    private static bool Release(ViewModelRoutedViewHost host, string name)
    {
        host.Dispose();
        return !HostOwner.IsRegistered(name) && !SetsUp(host);
    }

    /// <summary>Makes one call on the host and the model.</summary>
    /// <param name="host">The host.</param>
    /// <param name="model">The model.</param>
    /// <param name="step">The call.</param>
    /// <param name="reset">Whether a navigation clears the history.</param>
    /// <param name="next">The view model for a navigation.</param>
    /// <returns>Whether the call's own result was right.</returns>
    private static bool Apply(ExposedHost host, HostHistoryModel model, Step step, bool reset, TestViewModel next)
    {
        switch (step)
        {
            case <= Step.Resolution:
            {
                Navigate(host, step, reset, next, new() { Parameter = step });
                model.Forward(next, reset);
                return true;
            }

            case Step.Back:
            {
                var returned = host.NavigateBack(reset ? next : null);
                return ReferenceEquals(returned, model.Back());
            }

            case Step.Clear:
            {
                host.ClearHistory();
                model.History.Clear();
                return true;
            }

            case Step.Refresh:
            {
                host.Refresh();
                model.Refresh();
                return true;
            }

            case Step.Setup:
            {
                return SetsUp(host) != model.Disposed;
            }

            case Step.ToggleBack:
            {
                model.Enabled = !model.Enabled;
                host.NavigateBackIsEnabled = model.Enabled;
                return true;
            }

            case Step.EmptyContent:
            {
                host.Content = null;
                model.Empty();
                return true;
            }

            default:
            {
                Dispose(host, model, step == Step.Dispose);
                return true;
            }
        }
    }

    /// <summary>Disposes the host and the model.</summary>
    /// <param name="host">The host.</param>
    /// <param name="model">The model.</param>
    /// <param name="disposing">Whether to take the managed path.</param>
    private static void Dispose(ExposedHost host, HostHistoryModel model, bool disposing)
    {
        if (disposing)
        {
            host.Dispose();
        }
        else
        {
            host.DisposeCore(false);
        }

        model.Dispose(disposing);
    }

    /// <summary>Calls one navigation overload.</summary>
    /// <param name="host">The host.</param>
    /// <param name="step">Which overload.</param>
    /// <param name="reset">Whether to use the overload that clears the history.</param>
    /// <param name="next">The target.</param>
    /// <param name="options">The contract and parameter, for the overloads that take them.</param>
    private static void Navigate(ViewModelRoutedViewHost host, Step step, bool reset, TestViewModel next, NavigationRequestOptions options)
    {
        if (reset)
        {
            NavigateAndReset(host, step, next, options);
            return;
        }

        switch (step)
        {
            case Step.Instance:
            {
                host.Navigate((IRxObject)next);
                break;
            }

            case Step.InstanceOptions:
            {
                host.Navigate((IRxObject)next, options);
                break;
            }

            case Step.InstanceContract:
            {
                host.Navigate((IRxObject)next, options.Contract, options.Parameter);
                break;
            }

            case Step.Typed:
            {
                host.Navigate(next);
                break;
            }

            case Step.TypedOptions:
            {
                host.Navigate(next, options);
                break;
            }

            case Step.TypedContract:
            {
                host.Navigate(next, options.Contract, options.Parameter);
                break;
            }

            case Step.Request:
            {
                host.Navigate(new NavigationKeyRequest<TestViewModel> { Options = options });
                break;
            }

            default:
            {
                host.Navigate(new NavigationResolution(next, new TestView(), options.Contract, options.Parameter, NavigationType.New));
                break;
            }
        }
    }

    /// <summary>Calls one overload that clears the history.</summary>
    /// <param name="host">The host.</param>
    /// <param name="step">Which overload.</param>
    /// <param name="next">The target.</param>
    /// <param name="options">The request options.</param>
    private static void NavigateAndReset(ViewModelRoutedViewHost host, Step step, TestViewModel next, NavigationRequestOptions options)
    {
        switch (step)
        {
            case Step.Instance:
            {
                host.NavigateAndReset((IRxObject)next);
                break;
            }

            case Step.InstanceOptions:
            {
                host.NavigateAndReset((IRxObject)next, options);
                break;
            }

            case Step.InstanceContract:
            {
                host.NavigateAndReset((IRxObject)next, options.Contract, options.Parameter);
                break;
            }

            case Step.Typed:
            {
                host.NavigateAndReset(next);
                break;
            }

            case Step.TypedOptions:
            {
                host.NavigateAndReset(next, options);
                break;
            }

            case Step.TypedContract:
            {
                host.NavigateAndReset(next, options.Contract, options.Parameter);
                break;
            }

            case Step.Request:
            {
                host.NavigateAndReset(new NavigationKeyRequest<TestViewModel> { Options = options });
                break;
            }

            default:
            {
                host.NavigateAndReset(new NavigationResolution(next, new TestView(), options.Contract, options.Parameter, NavigationType.New));
                break;
            }
        }
    }

    /// <summary>Sets the host up, which a disposed host refuses.</summary>
    /// <param name="host">The host.</param>
    /// <returns>Whether setup was accepted.</returns>
    private static bool SetsUp(ViewModelRoutedViewHost host)
    {
        try
        {
            host.Setup();
            return true;
        }
        catch (ObjectDisposedException)
        {
            return false;
        }
    }

    /// <summary>Compares everything observable with the model.</summary>
    /// <param name="host">The host.</param>
    /// <param name="model">The model.</param>
    /// <param name="current">The view models announced.</param>
    /// <param name="backStates">The back states announced.</param>
    /// <returns>Whether they agree.</returns>
    private static bool Matches(ViewModelRoutedViewHost host, HostHistoryModel model, List<object?> current, List<bool?> backStates) =>
        host.RequiresSetup
        && host.NavigationStack.Count == model.History.Count
        && ReferenceEquals((host.Content as TestView)?.ViewModel, model.Shown)
        && (host.Content is null) == (model.Shown is null)
        && host.CanNavigateBack == model.CanNavigateBack
        && current.SequenceEqual(model.CurrentViewModels, ReferenceEqualityComparer.Instance)
        && backStates.SequenceEqual(model.BackStates);

    /// <summary>Records what a host announces, to show whether a call changed anything.</summary>
    private sealed class HostRecorder : IDisposable
    {
        /// <summary>The host.</summary>
        private readonly ViewModelRoutedViewHost _host;

        /// <summary>The subscription to the current view model stream.</summary>
        private readonly IDisposable _current;

        /// <summary>The subscription to the back state stream.</summary>
        private readonly IDisposable _back;

        /// <summary>How many view models have been announced.</summary>
        private int _arrivals;

        /// <summary>How many back states have been announced.</summary>
        private int _backStates;

        /// <summary>Initializes a new instance of the <see cref="HostRecorder"/> class.</summary>
        /// <param name="host">The host to watch.</param>
        public HostRecorder(ViewModelRoutedViewHost host)
        {
            _host = host;
            _current = host.CurrentViewModel.Subscribe(_ => _arrivals++);
            _back = host.CanNavigateBackObservable.Subscribe(_ => _backStates++);
        }

        /// <summary>Takes a snapshot of the host.</summary>
        /// <returns>The content, history, back state and announcement counts.</returns>
        public HostCapture Capture() =>
            new(_host.Content, _host.NavigationStack.Count, _host.CanNavigateBack, _arrivals, _backStates);

        /// <inheritdoc/>
        public void Dispose()
        {
            _current.Dispose();
            _back.Dispose();
        }
    }

    /// <summary>Exposes the protected dispose method.</summary>
    private sealed class ExposedHost : ViewModelRoutedViewHost
    {
        /// <summary>Runs the protected dispose method.</summary>
        /// <param name="disposing">Whether disposal is explicit.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void DisposeCore(bool disposing) => Dispose(disposing);
    }
}
