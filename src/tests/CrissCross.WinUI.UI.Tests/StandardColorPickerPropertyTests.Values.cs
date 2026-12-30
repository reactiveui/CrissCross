// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.StandardColorPicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.StandardColorPicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>StandardColorPicker</c>.</summary>
public sealed partial class StandardColorPickerPropertyTests
{
    /// <summary>Verifies UseHintColor keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UseHintColor_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.UseHintColorProperty,
            Gen.Bool,
            static (owner, value) => owner.UseHintColor = value,
            static owner => owner.UseHintColor)).IsTrue();
}
