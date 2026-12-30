// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
#endif
using GridViewColumn = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.GridViewColumn;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>Calendar</c>.</summary>
public sealed class CalendarPropertyTests
{
    /// <summary>Every culture gets a Gregorian calendar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GregorianFormat_IsFoundForEveryCulture()
    {
        var all = CultureInfo.GetCultures(CultureTypes.SpecificCultures);
        var others = 0;
        foreach (var culture in all)
        {
            if (DateTimeHelper.GetDateFormat(culture).Calendar is not GregorianCalendar)
            {
                others++;
            }
        }

        await Assert.That(others).IsEqualTo(0);
    }
}
