// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using ReactiveUI.Binding;
using Splat;
using TUnit.Core.Executors;

#if REACTIVE_SHIM
using static ReactiveUI.Reactive.TransitioningContentControl;
#else
using static ReactiveUI.TransitioningContentControl;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Properties of the navigation windows.</summary>
[TestExecutor<WpfNavigationTestExecutor>]
public sealed class NavigationWindowPropertyTests
{
    /// <summary>The step that navigates forward.</summary>
    private const int Push = 0;

    /// <summary>The step that navigates and clears the history.</summary>
    private const int Replace = 1;

    /// <summary>The step that navigates back.</summary>
    private const int Back = 2;

    /// <summary>The step that clears the history.</summary>
    private const int Clear = 3;

    /// <summary>Generates blank and non-blank names.</summary>
    private static readonly Gen<string?> Names = Gen.OneOf(null, string.Empty, " ", "\t", "main", "other").Select(static name => name);

    /// <summary>Generates window names, which must be empty or valid element names.</summary>
    private static readonly Gen<string> WindowNames = Gen.OneOf(Gen.Const(string.Empty), Gen.String[Gen.Char['a', 'z'], 1, 8]);

    /// <summary>Verifies the window properties, their dependency properties and both view model properties keep what was set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_AnyValues_RoundTrip()
    {
        var window = new NavigationWindow();
        var typed = new NavigationWindow<TestViewModel>();
        var checkedInputs = 0;
        Gen.Select(Gen.OneOf<bool?>(null, false, true), Gen.Enum<TransitionType>(), Names, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            (enabled, transition, hostName, hasViewModel, throughInterface) =>
            {
                checkedInputs++;
                var viewModel = hasViewModel ? new TestViewModel() : null;
                window.NavigateBackIsEnabled = enabled;
                window.Transition = transition;
                window.HostName = hostName;
                if (throughInterface)
                {
                    ((IViewFor)typed).ViewModel = viewModel;
                }
                else
                {
                    typed.ViewModel = viewModel;
                }

                var expectedName = string.IsNullOrWhiteSpace(hostName) ? window.Name : hostName;
                return window.NavigateBackIsEnabled == enabled
                    && Equals(window.GetValue(NavigationWindow.NavigateBackIsEnabledProperty), enabled)
                    && window.Transition == transition
                    && Equals(window.GetValue(NavigationWindow.TransitionProperty), transition)
                    && window.HostName == expectedName
                    && ((ISetNavigation)window).Name == expectedName
                    && ((IUseNavigation)window).Name == expectedName
                    && ReferenceEquals(typed.ViewModel, viewModel)
                    && ReferenceEquals(typed.BindingRoot, viewModel)
                    && ReferenceEquals(((IViewFor)typed).ViewModel, viewModel)
                    && ReferenceEquals(typed.GetValue(NavigationWindow<TestViewModel>.ViewModelProperty), viewModel);
            },
            iter: 100,
            threads: 1);
        window.Close();
        typed.Close();

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies the template yields a host carrying the window's name and settings, until the window closes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_AnyNameAndSettings_ConfiguresTheHost()
    {
        var checkedInputs = 0;
        Gen.Select(WindowNames, Names, Gen.OneOf<bool?>(null, false, true), Gen.Enum<TransitionType>(), Gen.Bool, Drawn.Of).Sample(
            (windowName, hostName, enabled, transition, applyAgain) =>
            {
                checkedInputs++;
                var window = new NavigationWindow { Name = windowName, HostName = hostName, NavigateBackIsEnabled = enabled, Transition = transition };
                window.Show();
                if (applyAgain)
                {
                    window.OnApplyTemplate();
                }

                var frame = window.NavigationFrame;
                var requested = string.IsNullOrWhiteSpace(hostName) ? windowName : hostName;
                var named = string.IsNullOrWhiteSpace(requested)
                    ? frame.HostName.StartsWith("__crisscross_navhost_NavigationWindow_", StringComparison.Ordinal)
                    : frame.HostName == requested;
                var configured = named
                    && window.HostName == frame.HostName
                    && ReferenceEquals(window.GetValue(NavigationWindow.NavigationFrameProperty), frame)
                    && frame.NavigateBackIsEnabled == enabled
                    && frame.Transition == transition;
                window.Close();
                frame.Navigate(new NavigationResolution(new TestViewModel(), new TestView(), null, null, NavigationType.New));
                return configured && frame.NavigationStack.Count == 0;
            },
            iter: 25,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies the window's back stream announces what a plain history predicts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CanNavigateBack_AnySequence_MatchesASimpleHistory()
    {
        var checkedInputs = 0;
        Gen.Int[Push, Clear].Array[1, 20].Sample(
            steps =>
            {
                checkedInputs++;
                var window = new NavigationWindow { HostName = Guid.NewGuid().ToString() };
                window.Show();
                var frame = window.NavigationFrame;
                frame.ViewLocator = new TestViewLocator();
                var model = new HostHistoryModel();
                var announced = new List<bool?>();
                using var subscription = window.CanNavigateBack.Subscribe(announced.Add);
                foreach (var step in steps)
                {
                    if (step <= Replace)
                    {
                        var next = new TestViewModel();
                        NavigationResolution resolution = new(next, new TestView(), null, null, NavigationType.New);
                        if (step == Replace)
                        {
                            frame.NavigateAndReset(resolution);
                        }
                        else
                        {
                            frame.Navigate(resolution);
                        }

                        model.Forward(next, step == Replace);
                    }
                    else if (step == Back)
                    {
                        _ = frame.NavigateBack();
                        _ = model.Back();
                    }
                    else
                    {
                        frame.ClearHistory();
                        model.History.Clear();
                    }
                }

                window.Close();
                return announced.SequenceEqual(model.BackStates);
            },
            iter: 25,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies showing a typed window supplies a view model unless one was already set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Activation_AnyStartingState_EndsWithAViewModel()
    {
        var registered = new TestViewModel();
        var checkedInputs = 0;
        Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            (preset, register) =>
            {
                checkedInputs++;
                using var resolver = new ModernDependencyResolver();
                using var scope = resolver.WithResolver(false);
                WpfNavigationTestExecutor.RegisterWpfServices(resolver);
                if (register)
                {
                    resolver.RegisterConstant(registered);
                }

                var own = preset ? new TestViewModel() : null;
                var window = new NavigationWindow<TestViewModel> { ViewModel = own };
                window.Show();
                WpfTestPump.Drain();
                var viewModel = window.ViewModel;
                window.Close();
                return viewModel is not null
                    && ((own is null) || ReferenceEquals(viewModel, own))
                    && (own is not null || ReferenceEquals(viewModel, registered) == register);
            },
            iter: 8,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
