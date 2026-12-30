// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.Data;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Converters;
#else
using CrissCross.Avalonia.UI.Converters;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="EnumToBoolConverter"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class EnumToBoolConverterPropertyTests
{
    /// <summary>Checks a value is true when it is the parameter, and true converts back to the parameter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_ComparesWithTheParameter()
    {
        var culture = CultureInfo.InvariantCulture;
        Gen.Select(Gen.Int[0, 2], Gen.Int[0, 2], Drawn.Of).Sample(
            (value, parameter) =>
            {
                var matches = EnumToBoolConverter.Instance.Convert((DayOfWeek)value, typeof(bool), (DayOfWeek)parameter, culture);
                var back = EnumToBoolConverter.Instance.ConvertBack(value == parameter, typeof(DayOfWeek), (DayOfWeek)parameter, culture);
                return matches!.Equals(value == parameter)
                    && (value == parameter ? back!.Equals((DayOfWeek)parameter) : ReferenceEquals(back, BindingOperations.DoNothing));
            },
            threads: 1);

        await Assert.That((bool)EnumToBoolConverter.Instance.Convert(null, typeof(bool), DayOfWeek.Monday, culture)!).IsFalse();
        await Assert.That((bool)EnumToBoolConverter.Instance.Convert(DayOfWeek.Monday, typeof(bool), null, culture)!).IsFalse();
        await Assert.That(EnumToBoolConverter.Instance.ConvertBack(true, typeof(DayOfWeek), null, culture)).IsSameReferenceAs(BindingOperations.DoNothing);
    }
}
