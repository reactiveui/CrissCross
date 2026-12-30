// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Data;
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

/// <summary>Checks an enum value matches only itself.</summary>
public sealed class EnumToBoolConverterPropertyTests
{
    /// <summary>Verifies the result says whether the two values are the same.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_IsTrueOnlyForTheSameValue()
    {
        Gen.Select(Gen.Enum<DayOfWeek>(), Gen.Enum<DayOfWeek>(), Drawn.Of).Sample(static (value, parameter) =>
        {
            var converter = new EnumToBoolConverter<DayOfWeek>();
            return (bool)converter.Convert(value, typeof(bool), parameter, CultureInfo.InvariantCulture) == (value == parameter)
                && converter.ConvertBack(true, typeof(DayOfWeek), parameter, CultureInfo.InvariantCulture) == Binding.DoNothing;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a value or parameter of another type is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_WithAnotherType_Throws()
    {
        Gen.Select(Gen.String, Gen.Bool, Drawn.Of).Sample(static (text, asValue) =>
        {
            try
            {
                _ = new EnumToBoolConverter<DayOfWeek>().Convert(asValue ? text : DayOfWeek.Monday, typeof(bool), asValue ? DayOfWeek.Monday : text, CultureInfo.InvariantCulture);
                return false;
            }
            catch (ArgumentException)
            {
                return true;
            }
        });

        await Task.CompletedTask;
    }
}
