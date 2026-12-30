// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Drives a host while keeping a plain list of the routes it should hold.</summary>
internal sealed class HostHistoryModel : IDisposable
{
    /// <summary>The number of distinct routes a sequence draws from.</summary>
    internal const int RouteCount = 3;

    /// <summary>The number of ways to request a forward navigation.</summary>
    internal const int OverloadCount = 3;

    /// <summary>The position of the previous entry, counted from the end of the history.</summary>
    private const int PreviousFromEnd = 2;

    /// <summary>The view models of the routes.</summary>
    private readonly TestViewModel[] _models = [new(), new(), new()];

    /// <summary>The views of the routes.</summary>
    private readonly TestView[] _views = [new(), new(), new()];

    /// <summary>The routes the host should hold, newest last.</summary>
    private readonly List<int> _history = [];

    /// <summary>The host under test.</summary>
    private readonly ViewModelRoutedViewHost _host;

    /// <summary>The route on screen, or -1 before the first navigation.</summary>
    private int _shown = -1;

    /// <summary>Whether back navigation is permitted.</summary>
    private bool? _permitted = true;

    /// <summary>The latest view model the host published.</summary>
    private object? _publishedModel;

    /// <summary>The latest back availability the host published.</summary>
    private bool? _publishedCanGoBack;

    /// <summary>Initializes a new instance of the <see cref="HostHistoryModel"/> class.</summary>
    /// <param name="host">A registered host with an empty history.</param>
    /// <param name="canNavigateBack">The back availability stream of the type under test.</param>
    private HostHistoryModel(ViewModelRoutedViewHost host, IObservable<bool?> canNavigateBack)
    {
        _host = host;
        _host.ViewLocator = new TestLocator(model => _views[Array.FindIndex(_models, x => ReferenceEquals(x, model))]);

        // Disposing the host ends both subscriptions.
        _ = _host.CurrentViewModel.Subscribe(model => _publishedModel = model);
        _ = canNavigateBack.Subscribe(canGoBack => _publishedCanGoBack = canGoBack);
    }

    /// <summary>Gets a value indicating whether back navigation should be offered.</summary>
    private bool CanGoBack => _permitted is true && _history.Count > 1;

    /// <inheritdoc/>
    public void Dispose()
    {
        foreach (var model in _models)
        {
            model.Dispose();
        }
    }

    /// <summary>Generates a sequence of operations.</summary>
    /// <returns>The generator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Gen<HostHistoryStep[]> Steps() =>
        Gen.Select(
                Gen.Enum<HostStep>(),
                Gen.Int[0, RouteCount - 1],
                Gen.Int[0, OverloadCount - 1],
                Gen.OneOf((bool?)null, true, false),
                static (step, route, overload, permitted) => new HostHistoryStep(step, route, overload, permitted))
            .Array[1, 12];

    /// <summary>Runs a sequence against a host.</summary>
    /// <param name="host">A registered host with an empty history.</param>
    /// <param name="canNavigateBack">The back availability stream of the type under test.</param>
    /// <param name="steps">The operations, their route, the overload to use and the permission to set.</param>
    /// <returns>Whether the host agreed with the list after every operation.</returns>
    internal static bool Matches(ViewModelRoutedViewHost host, IObservable<bool?> canNavigateBack, HostHistoryStep[] steps)
    {
        using var model = new HostHistoryModel(host, canNavigateBack);
        foreach (var (step, route, overload, permitted) in steps)
        {
            var applied = step switch
            {
                HostStep.Navigate => model.Forward(route, overload, false),
                HostStep.Reset => model.Forward(route, overload, true),
                HostStep.Back => model.Back(),
                HostStep.Clear => model.Clear(),
                HostStep.Permit => model.Permit(permitted),
                HostStep.Setup => model.SetUpAgain(),
                _ => model.Refresh(),
            };

            if (!applied || !model.Agrees())
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Compares the host with the list.</summary>
    /// <returns>Whether they agree.</returns>
    private bool Agrees() =>
        _host.NavigationStack.Count == _history.Count
        && ReferenceEquals(_host.Content, _shown < 0 ? null : _views[_shown])
        && _host.CanNavigateBack == CanGoBack
        && (_publishedCanGoBack is null || _publishedCanGoBack == CanGoBack)
        && ReferenceEquals(_publishedModel, _shown < 0 ? null : _models[_shown]);

    /// <summary>Navigates forward through one of the overloads.</summary>
    /// <param name="route">The route.</param>
    /// <param name="overload">Which overload to use.</param>
    /// <param name="reset">Whether to replace the history.</param>
    /// <returns>Always true.</returns>
    private bool Forward(int route, int overload, bool reset)
    {
        var request = overload switch
        {
            0 => reset ? () => _host.NavigateAndReset(_models[route], null, null) : (Action)(() => _host.Navigate(_models[route], null, null)),
            1 => reset ? () => _host.NavigateAndReset((IRxObject)_models[route], null, null) : () => _host.Navigate((IRxObject)_models[route], null, null),
            _ => reset
                ? () => _host.NavigateAndReset(TestHosts.Resolve(_models[route], _views[route]))
                : () => _host.Navigate(TestHosts.Resolve(_models[route], _views[route])),
        };
        request();
        if (reset)
        {
            _history.Clear();
        }

        _history.Add(route);
        _shown = route;
        return true;
    }

    /// <summary>Navigates back.</summary>
    /// <returns>Whether the host returned the expected view model.</returns>
    private bool Back()
    {
        var expected = CanGoBack ? _models[_history[^PreviousFromEnd]] : null;
        if (!ReferenceEquals(_host.NavigateBack(), expected))
        {
            return false;
        }

        if (expected is null)
        {
            return true;
        }

        _history.RemoveAt(_history.Count - 1);
        _shown = _history[^1];
        return true;
    }

    /// <summary>Clears the history.</summary>
    /// <returns>Always true.</returns>
    private bool Clear()
    {
        _host.ClearHistory();
        _history.Clear();
        return true;
    }

    /// <summary>Changes whether back navigation is permitted.</summary>
    /// <param name="permitted">The setting.</param>
    /// <returns>Always true.</returns>
    private bool Permit(bool? permitted)
    {
        _host.NavigateBackIsEnabled = permitted;
        _permitted = permitted;
        return true;
    }

    /// <summary>Refreshes the host, which drops earlier entries when back navigation is disabled.</summary>
    /// <returns>Always true.</returns>
    private bool Refresh()
    {
        _host.Refresh();
        if (_permitted is false && _history.Count > 1)
        {
            _history.RemoveRange(0, _history.Count - 1);
        }

        return true;
    }

    /// <summary>Sets the host up again, which must not repeat or drop navigation.</summary>
    /// <returns>Always true.</returns>
    private bool SetUpAgain()
    {
        _host.Setup();
        return true;
    }
}
