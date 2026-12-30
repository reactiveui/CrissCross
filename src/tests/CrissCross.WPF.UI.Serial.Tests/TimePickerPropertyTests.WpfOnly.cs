// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>TimePicker</c>.</summary>
public sealed class TimePickerPropertyTests
{
    /// <summary>Verifies only the twelve hour clock shows the column for the half of the day.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClockIdentifier_ShowsTheHalfDayColumn() =>
        await Assert.That(TemplateProbe.Shown(
            new TimePicker(),
            static picker =>
            {
                foreach (var clock in Enum.GetValues<ClockIdentifier>())
                {
                    picker.ClockIdentifier = clock;
                    picker.UpdateLayout();
                    var expected = clock == ClockIdentifier.Clock24Hour
                        ? System.Windows.Visibility.Hidden
                        : System.Windows.Visibility.Visible;
                    if (TemplateProbe.Part<System.Windows.UIElement>(picker, "GridColumnType").Visibility != expected)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
