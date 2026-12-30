// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Image = CrissCross.Reactive.WinUI.UI.Controls.Image;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Image = CrissCross.WinUI.UI.Controls.Image;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI.Controls;
using Image = CrissCross.Reactive.WPF.UI.Controls.Image;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.WPF.UI.Controls;
using Image = CrissCross.WPF.UI.Controls.Image;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>Image</c>.</summary>
public sealed class ImagePropertyTests
{
    /// <summary>Verifies Source reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Source_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new Image(),
            Image.SourceProperty,
            static owner => owner.Source)).IsTrue();

    /// <summary>Verifies Stretch keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Stretch_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Image(),
            Image.StretchProperty,
            Gen.Enum<Stretch>(),
            static (owner, value) => owner.Stretch = value,
            static owner => owner.Stretch)).IsTrue();

    /// <summary>Verifies StretchDirection keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StretchDirection_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Image(),
            Image.StretchDirectionProperty,
            Gen.Enum<StretchDirection>(),
            static (owner, value) => owner.StretchDirection = value,
            static owner => owner.StretchDirection)).IsTrue();

    /// <summary>Verifies CornerRadius keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Image(),
            Image.CornerRadiusProperty,
            UiValues.Corners,
            static (owner, value) => owner.CornerRadius = value,
            static owner => owner.CornerRadius)).IsTrue();
}
