// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Converters;
#else
using CrissCross.WPF.UI.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks picker types and their numbers round trip.</summary>
public sealed class PickerTypeToIntConverterPropertyTests
{
    /// <summary>Verifies converting to a number and back gives the same picker.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertBack_ReversesConvert()
    {
        Gen.Enum<PickerType>().Sample(static picker =>
        {
            var converter = new PickerTypeToIntConverter();
            var number = converter.Convert(picker, typeof(int), null!, CultureInfo.InvariantCulture);
            return (int)number == (int)picker
                && (PickerType)converter.ConvertBack(number, typeof(PickerType), null!, CultureInfo.InvariantCulture) == picker;
        });

        await Task.CompletedTask;
    }
}
