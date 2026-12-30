// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.CalendarDatePicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.CalendarDatePicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the icon states of <c>CalendarDatePicker</c>.</summary>
public sealed partial class CalendarDatePickerPropertyTests
{
    /// <summary>The visual state follows the icon and the content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplateAndOnContentChanged_ShowTheIconState() =>
        await Assert.That(await IconContentChecks.FollowsTheIconAndContent(
            static () => new Subject(),
            static (button, hasIcon) => button.Icon = hasIcon ? new Microsoft.UI.Xaml.Controls.FontIcon() : null)).IsTrue();
}
