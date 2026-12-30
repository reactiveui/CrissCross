// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls.Presenters;
using CsCheck;
using Splat;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
using IViewFor = ReactiveUI.Binding.Reactive.IViewFor;
#else
using CrissCross.Avalonia;
using IViewFor = ReactiveUI.Binding.IViewFor;
#endif
using static CrissCross.Avalonia.Tests.NavigationTestDoubles;

namespace CrissCross.Avalonia.Tests;

/// <summary>Checks the names, settings and view models of navigation user controls.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaLocatorTestExecutor>]
public sealed class NavigationUserControlPropertyTests
{
    /// <summary>The names a control may be given, including blank ones.</summary>
    private static readonly Gen<string?> Names = Gen.OneOf(null, string.Empty, "  ", "alpha", "beta");

    /// <summary>Checks an initialized control gives its frame its name, or a made up one, and its back setting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InitializedControl_ConfiguresItsFrame() =>
        await Assert.That(static () => Gen.Select(Names, Gen.Bool.Nullable(), Drawn.Of).Sample(
            static (name, back) =>
            {
                var control = new TestNavigationUserControl { Name = name, NavigateBackIsEnabled = back };
                control.InitializeForTest();
                using var frame = control.NavigationFrame!;
                var expected = string.IsNullOrWhiteSpace(name)
                    ? $"__crisscross_navhost_NavigationUserControl_{RuntimeHelpers.GetHashCode(control):X8}"
                    : name;
                return frame.HostName == expected
                    && ((ISetNavigation)control).Name == expected
                    && ((IUseNavigation)control).Name == expected
                    && control.Name == name
                    && control.NavigateBackIsEnabled == back
                    && control.GetValue(NavigationUserControl.NavigateBackIsEnabledProperty) == back
                    && frame.NavigateBackIsEnabled == back
                    && ReferenceEquals(control.GetValue(NavigationUserControl.NavigationFrameProperty), frame)
                    && ReferenceEquals(control.CanNavigateBack, frame.CanNavigateBackObservable);
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Checks only the empty main presenter receives the frame, once there is one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmptyMainPresenter_ReceivesTheFrame() =>
        await Assert.That(static () => Gen.Select(PresenterNames, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (presenterName, hasContent, isInitialized) =>
            {
                var control = new TestNavigationUserControl();
                var isUnframed = control.NavigationFrame is null && control.CanNavigateBack is null;
                if (isInitialized)
                {
                    control.InitializeForTest();
                }

                object? content = hasContent ? "taken" : null;
                ContentPresenter presenter = new() { Name = presenterName, Content = content };
                var isMain = presenterName == "PART_ContentPresenter";
                var accepted = control.Register(presenter);
                var isRight = isUnframed
                    && accepted == isMain
                    && ReferenceEquals(presenter.Content, content ?? (isMain ? control.NavigationFrame : null));
                control.NavigationFrame?.Dispose();
                return isRight;
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the view model of a control is whatever it was last given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewModel_IsTheLastOneGiven() =>
        await Assert.That(static () => Gen.Select(Gen.String.Null(), Gen.Bool, Drawn.Of).Array[1, 8].Sample(
            static values =>
            {
                var control = new NavigationUserControl();
                var typed = new NavigationUserControl<PageViewModel>();
                return Array.TrueForAll(values, value =>
                {
                    var (text, throughProperty) = value;
                    var model = text is null ? null : new PageViewModel();
                    if (throughProperty)
                    {
                        _ = control.SetValue(NavigationUserControl.ViewModelProperty, text);
                        ((IViewFor)typed).ViewModel = model;
                    }
                    else
                    {
                        control.ViewModel = text;
                        typed.ViewModel = model;
                    }

                    return ReferenceEquals(control.ViewModel, text)
                        && ReferenceEquals(typed.ViewModel, model)
                        && ReferenceEquals(typed.BindingRoot, model)
                        && ReferenceEquals(((IViewFor)typed).ViewModel, model);
                });
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a shown typed control holds the given view model, else the registered one, else a new one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownTypedControl_HasAViewModel() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (isGiven, isRegistered) =>
            {
                var given = isGiven ? new PageViewModel() : null;
                var registered = isRegistered ? new PageViewModel() : null;
                AppLocator.CurrentMutable.UnregisterAll<PageViewModel>();
                if (registered is not null)
                {
                    AppLocator.CurrentMutable.RegisterConstant(registered);
                }

                var control = new NavigationUserControl<PageViewModel> { ViewModel = given };
                try
                {
                    using var host = new ControlHost(control);
                    var expected = given ?? registered;
                    return expected is null ? control.ViewModel is not null : ReferenceEquals(control.ViewModel, expected);
                }
                finally
                {
                    AppLocator.CurrentMutable.UnregisterAll<PageViewModel>();
                }
            },
            iter: 20,
            threads: 1)).ThrowsNothing();
}
