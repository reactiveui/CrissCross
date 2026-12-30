// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Interop;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Interop;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Interop;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Media;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Interop;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>TitleBarButton</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class TitleBarButtonPropertyTests
#else
public sealed partial class TitleBarButtonPropertyTests
#endif
{
    /// <summary>Verifies ButtonType keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ButtonType_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBarButton(),
            TitleBarButton.ButtonTypeProperty,
            Gen.Enum<TitleBarButtonType>(),
            static (owner, value) => owner.ButtonType = value,
            static owner => owner.ButtonType)).IsTrue();

    /// <summary>Verifies ButtonsForeground keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ButtonsForeground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBarButton(),
            TitleBarButton.ButtonsForegroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.ButtonsForeground = value,
            static owner => owner.ButtonsForeground!)).IsTrue();

    /// <summary>Verifies MouseOverButtonsForeground keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseOverButtonsForeground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBarButton(),
            TitleBarButton.MouseOverButtonsForegroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.MouseOverButtonsForeground = value,
            static owner => owner.MouseOverButtonsForeground!)).IsTrue();

    /// <summary>Verifies RenderButtonsForeground keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderButtonsForeground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBarButton(),
            TitleBarButton.RenderButtonsForegroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.RenderButtonsForeground = value,
            static owner => owner.RenderButtonsForeground!)).IsTrue();
}
