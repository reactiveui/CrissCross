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

/// <summary>Checks <c>ColorPicker</c>.</summary>
public sealed partial class ColorPickerPropertyTests
{
    /// <summary>The furthest value given in either direction.</summary>
    private const int Furthest = 2000;

    /// <summary>Verifies color channels stay within a byte.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorPicker_Channels_StayWithinAByte() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ColorPicker(),
            Gen.Int[-Furthest, Furthest],
            static (picker, value) =>
            {
                var expected = Math.Clamp(value, byte.MinValue, byte.MaxValue);
                picker.A = value;
                picker.R = value;
                picker.SetValue(ColorPicker.GProperty, (double)value);
                picker.SetValue(ColorPicker.BProperty, (double)value);
                return DoubleComparison.AreClose(picker.A, expected) && DoubleComparison.AreClose(picker.R, expected)
                    && DoubleComparison.AreClose(picker.G, expected) && DoubleComparison.AreClose(picker.B, expected);
            })).IsTrue();
}
