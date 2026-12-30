// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
using ReactiveUI.Reactive;
using static ReactiveUI.Reactive.TransitioningContentControl;
#else
using CrissCross.WPF.UI.Controls;
using ReactiveUI;
using static ReactiveUI.TransitioningContentControl;
#endif
using FrameworkElement = System.Windows.FrameworkElement;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>NavigationUserControl</c>.</summary>
public sealed partial class NavigationUserControlPropertyTests
{
    /// <summary>Verifies the frame made on load follows later changes of the control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_AfterLoadReachTheFrame()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var control = new NavigationUserControl { Name = "UserControlChangedHost" };
            control.RaiseEvent(new(FrameworkElement.LoadedEvent));
            if (!ReferenceEquals(control.CanNavigateBack, control.NavigationFrame.CanNavigateBackObservable))
            {
                return false;
            }

            control.NavigateBackIsEnabled = false;
            control.Transition = TransitionType.Move;
            return control.NavigationFrame.NavigateBackIsEnabled == false && control.NavigationFrame.Transition == TransitionType.Move;
        }
    }

    /// <summary>Verifies NavigateBackIsEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateBackIsEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationUserControl(),
            NavigationUserControl.NavigateBackIsEnabledProperty,
            UiValues.Flag.Nullable(),
            static (owner, value) => owner.NavigateBackIsEnabled = value,
            static owner => owner.NavigateBackIsEnabled)).IsTrue();

    /// <summary>Verifies loading the control creates a frame, names it and shows it as the content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationFrame_IsCreatedOnLoad()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var control = new NavigationUserControl { Name = "UserControlFrameHost" };
            var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            control.Loaded += (_, _) => loaded.TrySetResult();
            var window = new System.Windows.Window { Content = control };
            try
            {
                var before = control.NavigationFrame is null;
                window.Show();
                return before
                    && await UiWait.Within(loaded.Task)
                    && control.NavigationFrame is { } frame
                    && frame.HostName == control.Name
                    && ReferenceEquals(control.Content, frame);
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies Transition keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Transition_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new NavigationUserControl(),
            NavigationUserControl.TransitionProperty,
            Gen.Enum<TransitionType>(),
            static (owner, value) => owner.Transition = value,
            static owner => owner.Transition)).IsTrue();

    /// <summary>A typed control that loads keeps the view model it has, or takes one from the locator.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Loaded_KeepsTheViewModelOrTakesOne()
    {
        var model = new Model();
        var kept = new NavigationUserControl<Model> { ViewModel = model };
        var made = new NavigationUserControl<Model>();
        kept.RaiseEvent(new(FrameworkElement.LoadedEvent));
        made.RaiseEvent(new(FrameworkElement.LoadedEvent));
        IViewFor view = kept;
        await Assert.That(ReferenceEquals(view.ViewModel, model) && made.ViewModel is not null).IsTrue();
    }

    /// <summary>A view model with nothing in it.</summary>
    private sealed class Model : RxObject;
}
