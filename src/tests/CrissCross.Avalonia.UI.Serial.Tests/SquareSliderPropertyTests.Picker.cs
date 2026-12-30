// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CalendarDatePicker = CrissCross.Reactive.Avalonia.UI.Controls.CalendarDatePicker;
using DateTimePicker = CrissCross.Reactive.Avalonia.UI.Controls.DateTimePicker;
#else
using CrissCross.Avalonia.UI.Controls;
using CalendarDatePicker = CrissCross.Avalonia.UI.Controls.CalendarDatePicker;
using DateTimePicker = CrissCross.Avalonia.UI.Controls.DateTimePicker;
#endif
using static CrissCross.Avalonia.UI.Tests.PickerPropertyFixtures;
using Border = Avalonia.Controls.Border;
using TextBox = Avalonia.Controls.TextBox;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>SquareSlider</c>.</summary>
public sealed partial class SquareSliderPropertyTests
{
    /// <summary>Checks pressing and dragging the square picks both values within their limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Square_PicksBothValues()
    {
        var place = Gen.Int[1, Side - 1];

        Gen.Select(place, place, place, place, Drawn.Of).Sample(Drags, iter: Samples, threads: 1);

        var untouched = new SquareSlider();
        await Assert.That(untouched.ValueX).IsBetween(untouched.MinimumX, untouched.MaximumX);
    }
}
