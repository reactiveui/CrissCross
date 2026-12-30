// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks which date format <c>DateTimeHelper</c> picks.</summary>
public sealed class DateTimeHelperPropertyTests
{
    /// <summary>The culture whose own calendar is not Gregorian.</summary>
    private const string Thai = "th-TH";

    /// <summary>The localized Gregorian calendar is preferred over the first, and others are passed over.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindGregorianCalendar_PrefersTheLocalizedCalendar()
    {
        var english = new GregorianCalendar(GregorianCalendarTypes.USEnglish);
        var localized = new GregorianCalendar(GregorianCalendarTypes.Localized);
        var arabic = new GregorianCalendar(GregorianCalendarTypes.Arabic);

        await Assert.That(DateTimeHelper.FindGregorianCalendar([new PersianCalendar(), english, localized, arabic])).IsSameReferenceAs(localized);
        await Assert.That(DateTimeHelper.FindGregorianCalendar([english, arabic])).IsSameReferenceAs(english);
        await Assert.That(DateTimeHelper.FindGregorianCalendar([new PersianCalendar()])).IsNull();
    }

    /// <summary>Verifies every culture gets a Gregorian format, and keeps its own when it already has one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetDateFormat_IsAlwaysGregorian()
    {
        foreach (var culture in CultureInfo.GetCultures(CultureTypes.AllCultures))
        {
            var format = DateTimeHelper.GetDateFormat(culture);

            await Assert.That(format.Calendar).IsTypeOf<GregorianCalendar>();
            if (culture.Calendar is GregorianCalendar)
            {
                await Assert.That(format).IsSameReferenceAs(culture.DateTimeFormat);
            }
        }
    }

    /// <summary>Verifies the localized Gregorian calendar wins, then the first one the culture offers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetDateFormat_UsesAnOfferedCalendar()
    {
        var offered = new CultureInfo(Thai).OptionalCalendars;
        var gregorian = Array.FindAll(offered, static calendar => calendar is GregorianCalendar);
        Gen.Shuffle(gregorian).Array[1].Sample(static shuffled =>
        {
            var calendars = shuffled[0];
            var expected = (GregorianCalendar?)Array.Find(
                    calendars,
                    static calendar => ((GregorianCalendar)calendar).CalendarType == GregorianCalendarTypes.Localized)
                ?? (GregorianCalendar)calendars[0];
            var format = DateTimeHelper.GetDateFormat(new OfferingCulture(calendars));
            return ((GregorianCalendar)format.Calendar).CalendarType == expected.CalendarType;
        });
        foreach (var calendar in gregorian)
        {
            var format = DateTimeHelper.GetDateFormat(new OfferingCulture([calendar]));
            await Assert.That(((GregorianCalendar)format.Calendar).CalendarType)
                .IsEqualTo(((GregorianCalendar)calendar).CalendarType);
        }
    }

    /// <summary>Verifies a culture offering no Gregorian calendar gets the invariant format.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetDateFormat_WithoutAGregorianCalendar_IsInvariant()
    {
        var format = DateTimeHelper.GetDateFormat(new OfferingCulture([]));

        await Assert.That(format.Calendar).IsTypeOf<GregorianCalendar>();
        await Assert.That(format.LongDatePattern).IsEqualTo(CultureInfo.InvariantCulture.DateTimeFormat.LongDatePattern);
    }

    /// <summary>A culture with another calendar is given a Gregorian one.</summary>
    /// <param name="name">The culture name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("ar-SA")]
    [Arguments("th-TH")]
    [Arguments("fa-IR")]
    public async Task GetDateFormat_IsGregorian(string name) =>
        await Assert.That(DateTimeHelper.GetDateFormat(CultureInfo.GetCultureInfo(name)).Calendar is GregorianCalendar).IsTrue();

    /// <summary>A Thai culture that offers only the given calendars.</summary>
    /// <param name="offered">The calendars to offer.</param>
    private sealed class OfferingCulture(System.Globalization.Calendar[] offered) : CultureInfo(Thai)
    {
        /// <inheritdoc/>
        public override System.Globalization.Calendar[] OptionalCalendars => offered;
    }
}
