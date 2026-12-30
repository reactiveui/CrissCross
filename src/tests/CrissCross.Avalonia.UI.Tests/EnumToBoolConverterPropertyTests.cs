// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Input;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Converters;
#else
using CrissCross.Avalonia.UI.Converters;
#endif
using static CrissCross.Avalonia.UI.Tests.ConverterContractPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>EnumToBoolConverter</c>.</summary>
public sealed class EnumToBoolConverterPropertyTests
{
    /// <summary>Checks the converters between flags, enums and choices.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Flags_AreInvertedAndMatched()
    {
        Gen.Select(Gen.Bool, Gen.Enum<DayOfWeek>(), Gen.Enum<DayOfWeek>(), Drawn.Of).Sample(static (flag, value, choice) =>
        {
            var inverted = new BoolToInvertedBoolConverter();
            var matched = new EnumToBoolConverter();
            return Every.One(
                Equals(Forward(inverted, flag), !flag),
                Equals(Back(inverted, flag), !flag),
                Equals(Forward(inverted, value), false),
                Equals(matched.Convert(value, typeof(bool), choice, CultureInfo.InvariantCulture), value == choice),
                Equals(Forward(matched, value), false),
                Equals(matched.ConvertBack(flag, typeof(DayOfWeek), choice, CultureInfo.InvariantCulture), flag ? choice : BindingOperations.DoNothing),
                Equals(Back(matched, flag), BindingOperations.DoNothing));
        });

        await Assert.That(EnumToBoolConverter.Instance).IsSameReferenceAs(EnumToBoolConverter.Instance);
    }
}
