// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Avalonia;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using NavigationControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
using NavigationControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
#endif
using static CrissCross.Avalonia.UI.Tests.ControlEdgePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>TimePicker</c>.</summary>
public sealed partial class TimePickerPropertyTests
{
    /// <summary>Checks a time picker keeps its two times alike, whichever is set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TimePicker_KeepsItsTwoTimesAlike()
    {
        const int minutesInADay = 24 * 60;
        var picker = new TimePicker();

        Gen.Select(Gen.Int[0, minutesInADay - 1], Gen.Bool, Drawn.Of).Sample(
            (minutes, throughBase) =>
            {
                var time = TimeSpan.FromMinutes(minutes);
                if (throughBase)
                {
                    picker.SelectedTime = time;
                }
                else
                {
                    picker.Time = time;
                }

                return picker.Time == time && picker.SelectedTime == time;
            },
            iter: ControlEdgePropertyFixtures.Samples,
            threads: 1);

        picker.SelectedTime = null;
        await Assert.That(picker.SelectedTime).IsNull();
    }
}
