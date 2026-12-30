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

/// <summary>Checks <c>RatingControl</c>.</summary>
public sealed partial class RatingControlPropertyTests
{
    /// <summary>The furthest value given in either direction.</summary>
    private const int Furthest = 2000;

    /// <summary>The number of stars a rating control has.</summary>
    private const int Stars = 5;

    /// <summary>Verifies a rating stays between no stars and all stars.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RatingControl_Value_StaysOnTheStars() =>
        await Assert.That(await UiProperty.Sample(
            static () => new RatingControl(),
            Gen.Int[-Furthest, Furthest],
            static (rating, value) =>
            {
                rating.Value = value;
                return DoubleComparison.AreClose(rating.Value, Math.Clamp(value, 0, Stars));
            })).IsTrue();
}
