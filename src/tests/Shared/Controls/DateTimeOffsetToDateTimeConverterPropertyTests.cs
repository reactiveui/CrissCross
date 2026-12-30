// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;
using Microsoft.UI.Xaml.Data;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Converters;
using Microsoft.UI.Xaml.Data;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Data;
using CrissCross.Reactive.WPF.UI.Converters;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Data;
using CrissCross.WPF.UI.Converters;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks dates gain and lose their offset.</summary>
public sealed class DateTimeOffsetToDateTimeConverterPropertyTests
{
    /// <summary>The largest offset from UTC in whole hours.</summary>
    private const int LargestOffsetHours = 14;

    /// <summary>How much more often an ordinary date is generated than an end of the range.</summary>
    private const int OrdinaryWeight = 4;

    /// <summary>Verifies any date in any zone gets an offset and keeps its clock time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToDateTimeOffset_KeepsTheClockTimeForAnyDate()
    {
        Gen.Select(
                Gen.Int[0, OrdinaryWeight].SelectMany(static pick => pick == 0 ? Gen.OneOf(DateTime.MinValue, DateTime.MaxValue) : Gen.DateTime),
                Gen.Int[-LargestOffsetHours, LargestOffsetHours],
                Drawn.Of)
            .Sample(static (date, hours) =>
            {
                var zone = TimeZoneInfo.CreateCustomTimeZone("Test", TimeSpan.FromHours(hours), "Test", "Test");
                return DateTimeOffsetToDateTimeConverter.ToDateTimeOffset(date, zone).Ticks == date.Ticks;
            });

        await Task.CompletedTask;
    }

    /// <summary>A time in universal time keeps a zero offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToDateTimeOffset_OfUniversalTime_HasNoOffset() =>
        await Assert.That(DateTimeOffsetToDateTimeConverter.ToDateTimeOffset(new(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc), TimeZoneInfo.Local).Offset)
            .IsEqualTo(TimeSpan.Zero);
}
