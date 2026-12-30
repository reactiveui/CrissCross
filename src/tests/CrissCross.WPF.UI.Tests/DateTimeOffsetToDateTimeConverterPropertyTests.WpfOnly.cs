// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Data;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Converters;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Converters;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks dates gain and lose their offset.</summary>
public sealed class DateTimeOffsetToDateTimeConverterPropertyTests
{
    /// <summary>The first year of the round-trip dates.</summary>
    private const int FirstYear = 2000;

    /// <summary>The last year of the round-trip dates.</summary>
    private const int LastYear = 2100;

    /// <summary>Verifies a local date picked from an offset date names the same instant.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertBack_ReversesConvert()
    {
        Gen.DateTime[new(FirstYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), new(LastYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified)].Sample(static date =>
        {
            var converter = new DateTimeOffsetToDateTimeConverter();
            var local = (DateTime)converter.Convert(new DateTimeOffset(date.Ticks, TimeSpan.Zero), typeof(DateTime), null, CultureInfo.InvariantCulture)!;
            var back = (DateTimeOffset)converter.ConvertBack(local, typeof(DateTimeOffset), null, CultureInfo.InvariantCulture)!;
            return back.DateTime == local;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies nothing stays nothing and other types are ignored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_WithOtherValues_DoesNothing()
    {
        Gen.String.Sample(static text =>
        {
            var converter = new DateTimeOffsetToDateTimeConverter();
            return converter.Convert(null, typeof(DateTime), null, CultureInfo.InvariantCulture) is null
                && converter.ConvertBack(null, typeof(DateTime), null, CultureInfo.InvariantCulture) is null
                && converter.Convert(text, typeof(DateTime), null, CultureInfo.InvariantCulture) == Binding.DoNothing
                && converter.ConvertBack(text, typeof(DateTime), null, CultureInfo.InvariantCulture) == Binding.DoNothing;
        });

        await Task.CompletedTask;
    }
}
