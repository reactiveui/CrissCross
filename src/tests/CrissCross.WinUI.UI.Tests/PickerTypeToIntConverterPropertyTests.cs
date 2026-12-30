// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
#else
using CrissCross.WinUI.UI.Controls;
#endif

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="PickerTypeToIntConverter"/>.</summary>
public sealed class PickerTypeToIntConverterPropertyTests
{
    /// <summary>A picker type survives the trip to a number and back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertBack_UndoesConvert() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Enum<PickerType>(),
            static value =>
            {
                var converter = new PickerTypeToIntConverter();
                var number = converter.Convert(value, typeof(int), null!, string.Empty);
                return number is int && (PickerType)converter.ConvertBack(number, typeof(PickerType), null!, string.Empty) == value;
            }) > 0).IsTrue();
}
