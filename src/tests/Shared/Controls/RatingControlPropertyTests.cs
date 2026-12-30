// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using RatingControl = CrissCross.Reactive.WinUI.UI.Controls.RatingControl;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using RatingControl = CrissCross.WinUI.UI.Controls.RatingControl;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>RatingControl</c>.</summary>
public sealed partial class RatingControlPropertyTests
{
    /// <summary>Verifies Value keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Value_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new RatingControl(),
            RatingControl.ValueProperty,
            Gen.Int[0, 5].Select(static stars => (double)stars),
            static (owner, value) => owner.Value = value,
            static owner => owner.Value)).IsTrue();

    /// <summary>Verifies MaxRating keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaxRating_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new RatingControl(),
            RatingControl.MaxRatingProperty,
            UiValues.Count,
            static (owner, value) => owner.MaxRating = value,
            static owner => owner.MaxRating)).IsTrue();

    /// <summary>Verifies HalfStarEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HalfStarEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new RatingControl(),
            RatingControl.HalfStarEnabledProperty,
            UiValues.Flag,
            static (owner, value) => owner.HalfStarEnabled = value,
            static owner => owner.HalfStarEnabled)).IsTrue();
}
