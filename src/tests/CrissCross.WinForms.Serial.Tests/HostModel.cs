// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>A host under test beside a plain description of the state it should be in.</summary>
internal sealed class HostModel : IDisposable
{
    /// <summary>The pages needed before there is one to go back to.</summary>
    private const int TwoPages = 2;

    /// <summary>The locator given to the host.</summary>
    private readonly TestLocator _locator = new();

    /// <summary>The visited pages, newest last.</summary>
    private readonly List<ShownPage> _history = [];

    /// <summary>The back states that should have been published.</summary>
    private readonly List<bool?> _states = [];

    /// <summary>The view models that should have become current.</summary>
    private readonly List<IRxObject> _arrivals = [];

    /// <summary>The back states the host published.</summary>
    private readonly List<bool?> _publishedStates = [];

    /// <summary>The view models the host published.</summary>
    private readonly List<INotifiyRoutableViewModel> _publishedArrivals = [];

    /// <summary>The subscription to the host's back states.</summary>
    private readonly IDisposable _stateSubscription;

    /// <summary>The subscription to the host's current view models.</summary>
    private readonly IDisposable _arrivalSubscription;

    /// <summary>The page on screen, even after history is cleared.</summary>
    private ShownPage? _current;

    /// <summary>The latest requested view model.</summary>
    private IRxObject? _requested;

    /// <summary>The control the host should hold.</summary>
    private Control? _shown;

    /// <summary>Whether the service locator holds a view model.</summary>
    private bool _serviceRegistered;

    /// <summary>Whether back requests are accepted.</summary>
    private bool? _enabled = true;

    /// <summary>Whether the host has been disposed.</summary>
    private bool _disposed;

    /// <summary>Initializes a new instance of the <see cref="HostModel"/> class with a registered host.</summary>
    internal HostModel()
    {
        Name = $"Model{Guid.NewGuid():N}";
        Host = new() { HostName = Name, ViewLocator = _locator, NavigateBackIsEnabled = true };
        new Route(Name).SetMainNavigationHost(Host);
        _stateSubscription = Host.CanNavigateBackObservable.Subscribe(_publishedStates.Add);
        _arrivalSubscription = Host.CurrentViewModel.Subscribe(_publishedArrivals.Add);
    }

    /// <summary>Gets the host under test.</summary>
    internal ViewModelRoutedViewHost Host { get; }

    /// <summary>Gets the name the host was registered under.</summary>
    internal string Name { get; }

    /// <inheritdoc/>
    public void Dispose()
    {
        _stateSubscription.Dispose();
        _arrivalSubscription.Dispose();
        Host.Dispose();
        AppLocator.CurrentMutable.UnregisterAll<FirstViewModel>();
    }

    /// <summary>Applies one operation to the host and to the description.</summary>
    /// <param name="operation">The operation.</param>
    /// <returns>Whether the host still matches.</returns>
    internal bool Apply(HostOperation operation)
    {
        switch (operation.Step)
        {
            case HostStep.Back:
                {
                    if (!ReferenceEquals(Host.NavigateBack(), Back()))
                    {
                        return false;
                    }

                    break;
                }

            case HostStep.Clear:
                {
                    Host.ClearHistory();
                    _history.Clear();
                    break;
                }

            case HostStep.Refresh:
                {
                    ((IViewModelRoutedViewHost)Host).Refresh();
                    Refresh();
                    break;
                }

            case HostStep.Empty:
                {
                    Host.Content = null;
                    _shown = null;
                    break;
                }

            case HostStep.Enable:
                {
                    Host.NavigateBackIsEnabled = operation.Enabled;
                    _enabled = operation.Enabled;
                    break;
                }

            case HostStep.ToggleLocator:
                {
                    Host.ViewLocator = Host.ViewLocator is null ? _locator : null;
                    break;
                }

            case HostStep.ToggleService:
                {
                    ToggleService();
                    break;
                }

            case HostStep.Dispose:
                {
                    Host.Dispose();
                    Disposed();
                    break;
                }

            default:
                {
                    Forward(operation);
                    break;
                }
        }

        return Matches();
    }

    /// <summary>Creates a view model of the requested type.</summary>
    /// <param name="page">The type.</param>
    /// <returns>The view model.</returns>
    private static IRxObject Create(HostPage page) => page switch
    {
        HostPage.First => new FirstViewModel(),
        HostPage.Second => new SecondViewModel(),
        _ => new UnresolvableViewModel(),
    };

    /// <summary>Creates a view for a resolved request.</summary>
    /// <param name="viewModel">The view model.</param>
    /// <returns>The view.</returns>
    private static Control CreateView(IRxObject viewModel) => viewModel switch
    {
        FirstViewModel => new TestView<FirstViewModel>(),
        SecondViewModel => new TestView<SecondViewModel>(),
        _ => new TestView<UnresolvableViewModel>(),
    };

    /// <summary>Registers the service view model, or removes it.</summary>
    private void ToggleService()
    {
        _serviceRegistered = !_serviceRegistered;
        if (_serviceRegistered)
        {
            AppLocator.CurrentMutable.RegisterConstant(new FirstViewModel());
            return;
        }

        AppLocator.CurrentMutable.UnregisterAll<FirstViewModel>();
    }

    /// <summary>Navigates forward through the overload an operation names.</summary>
    /// <param name="operation">The operation.</param>
    private void Forward(HostOperation operation)
    {
        var viewModel = Create(operation.Page);
        var reset = operation.Step is HostStep.ResolvedReset or HostStep.TypedReset or HostStep.RuntimeReset;
        if (operation.Step is HostStep.Resolved or HostStep.ResolvedReset)
        {
            var view = CreateView(viewModel);
            var resolution = new NavigationResolution(viewModel, (IViewFor)view, null, null, NavigationType.New);
            if (reset)
            {
                Host.NavigateAndReset(resolution);
            }
            else
            {
                Host.Navigate(resolution);
            }

            Accept(viewModel, view, reset);
            return;
        }

        switch (operation.Step)
        {
            case HostStep.Typed:
                {
                    Host.Navigate<IRxObject>(viewModel, null, null);
                    break;
                }

            case HostStep.TypedReset:
                {
                    Host.NavigateAndReset<IRxObject>(viewModel, null, null);
                    break;
                }

            case HostStep.Runtime:
                {
                    Host.Navigate(viewModel, null, null);
                    break;
                }

            default:
                {
                    Host.NavigateAndReset(viewModel, null, null);
                    break;
                }
        }

        if (Host.ViewLocator is null || viewModel is UnresolvableViewModel)
        {
            return;
        }

        Accept(viewModel, _locator.LastView!, reset);
    }

    /// <summary>Records a forward navigation that has a view.</summary>
    /// <param name="viewModel">The view model.</param>
    /// <param name="view">The view.</param>
    /// <param name="reset">Whether history is cleared first.</param>
    private void Accept(IRxObject viewModel, Control view, bool reset)
    {
        if (_disposed)
        {
            return;
        }

        if (reset)
        {
            _history.Clear();
        }

        ShownPage page = new(viewModel, view);
        _history.Add(page);
        _requested = viewModel;
        Arrive(page);
    }

    /// <summary>Records a back request.</summary>
    /// <returns>The view model the host should report.</returns>
    private IRxObject? Back()
    {
        if (_disposed)
        {
            return null;
        }

        if (_enabled != true || _history.Count < TwoPages)
        {
            _states.Add(_history.Count > 1);
            return _requested;
        }

        _history.RemoveAt(_history.Count - 1);
        var (recorded, view) = _history[^1];
        var target = (recorded is FirstViewModel ? AppLocator.Current.GetService<FirstViewModel>() : null) ?? recorded;
        _history[^1] = new(target, view);
        _requested = target;
        Arrive(_history[^1]);
        return target;
    }

    /// <summary>Records a refresh.</summary>
    private void Refresh()
    {
        if (_disposed)
        {
            return;
        }

        _shown ??= _current?.View;
        if (_enabled != false || _history.Count < TwoPages)
        {
            return;
        }

        _history.RemoveRange(0, _history.Count - 1);
    }

    /// <summary>Records disposal, which releases the pages but keeps the list of visited types.</summary>
    private void Disposed()
    {
        _disposed = true;
        _requested = null;
        _current = null;
    }

    /// <summary>Shows a page.</summary>
    /// <param name="page">The page.</param>
    private void Arrive(ShownPage page)
    {
        _current = page;
        _shown = page.View;
        _states.Add(_history.Count > 1);
        _arrivals.Add(page.ViewModel);
    }

    /// <summary>Compares the host with the description.</summary>
    /// <returns>Whether they match.</returns>
    private bool Matches() =>
        ReferenceEquals(Host.Content, _shown)
        && Host.Controls.Count == (_disposed || _shown is null ? 0 : 1)
        && Host.RequiresSetup
        && HasHistory()
        && Host.CanNavigateBack == (_states.Count == 0 ? null : _states[^1])
        && _publishedStates.SequenceEqual(_states)
        && _publishedArrivals.SequenceEqual(_arrivals);

    /// <summary>Compares the host's history with the visited pages.</summary>
    /// <returns>Whether the view model types match in order.</returns>
    private bool HasHistory()
    {
        if (Host.NavigationStack.Count != _history.Count)
        {
            return false;
        }

        for (var i = 0; i < _history.Count; i++)
        {
            if (Host.NavigationStack[i] != _history[i].ViewModel.GetType())
            {
                return false;
            }
        }

        return true;
    }
}
