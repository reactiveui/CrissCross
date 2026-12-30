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

/// <summary>Checks the brush names of an appearance that does not exist.</summary>
public sealed partial class ButtonPropertyTests
{
    /// <summary>A number that names no appearance changes no brush.</summary>
    /// <param name="value">The number.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-1)]
    [Arguments(99)]
    public async Task GetKey_UnknownAppearance_NamesNoBrush(int value) =>
        await Assert.That(ButtonAppearance.GetKey((ControlAppearance)value, Microsoft.UI.Xaml.Controls.Control.BackgroundProperty)).IsNull();
}
