// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>PassiveScrollViewer</c>.</summary>
public sealed partial class PassiveScrollViewerPropertyTests
{
    /// <summary>Verifies ComputedHorizontalScrollBarVisibility reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ComputedHorizontalScrollBarVisibility_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new PassiveScrollViewer(),
            PassiveScrollViewer.ComputedHorizontalScrollBarVisibilityProperty,
            static owner => owner.ComputedHorizontalScrollBarVisibility)).IsTrue();

    /// <summary>Verifies ComputedVerticalScrollBarVisibility reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ComputedVerticalScrollBarVisibility_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new PassiveScrollViewer(),
            PassiveScrollViewer.ComputedVerticalScrollBarVisibilityProperty,
            static owner => owner.ComputedVerticalScrollBarVisibility)).IsTrue();
}
