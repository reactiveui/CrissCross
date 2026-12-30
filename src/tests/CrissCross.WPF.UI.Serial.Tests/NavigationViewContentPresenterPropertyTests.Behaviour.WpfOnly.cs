// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the handlers of <c>NavigationViewContentPresenter</c>.</summary>
public sealed partial class NavigationViewContentPresenterPropertyTests
{
    /// <summary>Verifies only the side mouse buttons are swallowed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnMouseDown_SwallowsTheSideButtons() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ExposedContentPresenter(),
            Gen.Enum<MouseButton>(),
            static (presenter, button) =>
            {
                var args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, button) { RoutedEvent = UIElement.MouseDownEvent };
                presenter.ExposedOnMouseDown(args);
                return args.Handled == (button is MouseButton.XButton1 or MouseButton.XButton2);
            })).IsTrue();

    /// <summary>Verifies the handlers accept missing navigation data and initialization.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Handlers_AcceptMissingNavigationData()
    {
        var presenter = new ExposedContentPresenter();
        var dynamicScrolling = presenter.IsDynamicScrollViewerEnabled;
        presenter.ExposedOnInitialized();
        presenter.ExposedOnNavigating(null!);
        presenter.ExposedOnNavigated(null!);
        presenter.RaiseEvent(new(FrameworkElement.UnloadedEvent));
        await Assert.That(presenter.IsDynamicScrollViewerEnabled == dynamicScrolling).IsTrue();
    }

    /// <summary>A presenter subclass may report a press without its arguments.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnMouseDown_AcceptsAMissingPress()
    {
        var presenter = new ExposedPresenter();
        presenter.PressNothing();
        await Assert.That(presenter.Content is null).IsTrue();
    }

    /// <summary>Invokes the protected press of a presenter.</summary>
    private sealed class ExposedPresenter : NavigationViewContentPresenter
    {
        /// <summary>Presses with no arguments.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void PressNothing() => OnMouseDown(null!);
    }
}
