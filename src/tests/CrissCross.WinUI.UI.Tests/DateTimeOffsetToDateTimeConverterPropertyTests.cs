// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters;
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Gauges.Converters;
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <c>DateTimeOffsetToDateTimeConverter</c> does.</summary>
public sealed class DateTimeOffsetToDateTimeConverterPropertyTests
{
    /// <summary>A moment converts to the local date and time, and a date converts back to the same moment.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Moment_ConvertsToLocalTimeAndBack() =>
        await Assert.That(await UiProperty.Sample(
            static () => new DateTimeOffsetToDateTimeConverter(),
            UiValues.Date,
            static (converter, date) =>
            {
                var moment = new DateTimeOffset(date, TimeZoneInfo.Local.GetUtcOffset(date));
                return converter.Convert(moment, typeof(DateTime), null, string.Empty) is DateTime local
                    && local == moment.LocalDateTime
                    && converter.ConvertBack(date, typeof(DateTimeOffset), null, string.Empty) is DateTimeOffset back
                    && back.DateTime == date
                    && converter.Convert(null, typeof(DateTime), null, string.Empty) is null
                    && converter.ConvertBack("no date", typeof(DateTimeOffset), null, string.Empty) == DependencyProperty.UnsetValue;
            })).IsTrue();
}
