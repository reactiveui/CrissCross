// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls.Primitives;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using DropDownButton = CrissCross.Reactive.WinUI.UI.Controls.DropDownButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using DropDownButton = CrissCross.WinUI.UI.Controls.DropDownButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>DropDownButton</c>.</summary>
public sealed partial class DropDownButtonPropertyTests
{
    /// <summary>Verifies Flyout keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Flyout_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DropDownButton(),
            DropDownButton.FlyoutProperty,
            Gen.Const(static () => (FlyoutBase)new Microsoft.UI.Xaml.Controls.Flyout()).Null(),
            static (owner, value) => owner.Flyout = value,
            static owner => owner.Flyout)).IsTrue();
}
