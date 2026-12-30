// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using EnumToBoolConverter = CrissCross.Reactive.WinUI.UI.Converters.EnumToBoolConverter<System.DayOfWeek>;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using EnumToBoolConverter = CrissCross.WinUI.UI.Converters.EnumToBoolConverter<System.DayOfWeek>;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>EnumToBoolConverter</c>.</summary>
public sealed class EnumToBoolConverterPropertyTests
{
    /// <summary>A value matches only the parameter that equals it, and nothing is converted back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertAndConvertBack_FollowTheEnumValue() =>
        await Assert.That(await UiProperty.Sample(
            static () => new EnumToBoolConverter(),
            Gen.Select(Gen.Enum<DayOfWeek>(), Gen.Enum<DayOfWeek>(), Drawn.Of),
            static (converter, days) =>
            {
                var (value, wanted) = days;
                return Equals(converter.Convert(value, typeof(bool), wanted, string.Empty), value == wanted)
                    && ReferenceEquals(converter.ConvertBack(true, typeof(DayOfWeek), wanted, string.Empty), DependencyProperty.UnsetValue);
            })).IsTrue();
}
