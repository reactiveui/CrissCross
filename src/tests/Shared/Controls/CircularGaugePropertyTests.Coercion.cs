// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using ColorPicker = CrissCross.Reactive.WinUI.UI.Controls.ColorPicker;
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;
using PersonPicture = CrissCross.Reactive.WinUI.UI.Controls.PersonPicture;
using RatingControl = CrissCross.Reactive.WinUI.UI.Controls.RatingControl;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using ColorPicker = CrissCross.WinUI.UI.Controls.ColorPicker;
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;
using PersonPicture = CrissCross.WinUI.UI.Controls.PersonPicture;
using RatingControl = CrissCross.WinUI.UI.Controls.RatingControl;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>CircularGauge</c>.</summary>
public sealed partial class CircularGaugePropertyTests
{
    /// <summary>The furthest value given in either direction.</summary>
    private const int Furthest = 2000;

    /// <summary>Verifies the gauge keeps both ends of the optimal range as they were set, in either order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CircularGauge_OptimalRange_IsKeptAsSet() =>
        await Assert.That(await UiProperty.Sample(
            static () => new CircularGauge(),
            Gen.Select(Gen.Int[0, Furthest], Gen.Int[0, Furthest], Drawn.Of),
            static (_, values) =>
            {
                var gauge = new CircularGauge { OptimalRangeEndValue = values.First };
                gauge.OptimalRangeStartValue = values.Second;
                return (int)gauge.OptimalRangeEndValue == values.First && (int)gauge.OptimalRangeStartValue == values.Second;
            })).IsTrue();
}
