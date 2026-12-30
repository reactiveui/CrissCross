// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using ScrollBarVisibility = Microsoft.UI.Xaml.Controls.ScrollBarVisibility;
using ScrollMode = Microsoft.UI.Xaml.Controls.ScrollMode;
using Subject = CrissCross.Reactive.WinUI.UI.Controls.DynamicScrollViewer;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ScrollBarVisibility = Microsoft.UI.Xaml.Controls.ScrollBarVisibility;
using ScrollMode = Microsoft.UI.Xaml.Controls.ScrollMode;
using Subject = CrissCross.WinUI.UI.Controls.DynamicScrollViewer;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>DynamicScrollViewer</c>.</summary>
public sealed partial class DynamicScrollViewerPropertyTests
{
    /// <summary>Verifies HorizontalScrollBarVisibility keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HorizontalScrollBarVisibility_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.HorizontalScrollBarVisibilityProperty,
            Gen.Enum<ScrollBarVisibility>(),
            static (owner, value) => owner.HorizontalScrollBarVisibility = value,
            static owner => owner.HorizontalScrollBarVisibility)).IsTrue();

    /// <summary>Verifies HorizontalScrollMode keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HorizontalScrollMode_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.HorizontalScrollModeProperty,
            Gen.Enum<ScrollMode>(),
            static (owner, value) => owner.HorizontalScrollMode = value,
            static owner => owner.HorizontalScrollMode)).IsTrue();

    /// <summary>Verifies IsScrollSpillEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsScrollSpillEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.IsScrollSpillEnabledProperty,
            Gen.Bool,
            static (owner, value) => owner.IsScrollSpillEnabled = value,
            static owner => owner.IsScrollSpillEnabled)).IsTrue();

    /// <summary>Verifies VerticalScrollBarVisibility keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task VerticalScrollBarVisibility_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.VerticalScrollBarVisibilityProperty,
            Gen.Enum<ScrollBarVisibility>(),
            static (owner, value) => owner.VerticalScrollBarVisibility = value,
            static owner => owner.VerticalScrollBarVisibility)).IsTrue();

    /// <summary>Verifies VerticalScrollMode keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task VerticalScrollMode_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.VerticalScrollModeProperty,
            Gen.Enum<ScrollMode>(),
            static (owner, value) => owner.VerticalScrollMode = value,
            static owner => owner.VerticalScrollMode)).IsTrue();
}
