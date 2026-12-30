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

/// <summary>Tests for <c>MinConverter</c>.</summary>
public sealed class MinConverterPropertyTests
{
    /// <summary>Checks the smaller of a number and a limit, the limit written the same way in every culture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.Culture("de-DE")]
    public async Task Minimum_ReadsItsLimitTheSameInEveryCulture()
    {
        var number = Gen.Int[-Largest, Largest].Select(static value => value / Quarters);

        Gen.Select(number, number, Gen.Bool, Drawn.Of).Sample(
            static (value, limit, isText) =>
            {
                var converter = new MinConverter();
                object parameter = isText ? limit.ToString(CultureInfo.InvariantCulture) : limit;
                var smaller = converter.Convert(value, typeof(double), parameter, CultureInfo.CurrentCulture);
                return Every.One(
                    smaller is double answer && answer.CompareTo(Math.Min(value, limit)) == 0,
                    Equals(Forward(converter, value), value),
                    Equals(converter.Convert("text", typeof(double), parameter, CultureInfo.CurrentCulture), "text"),
                    Equals(converter.ConvertBack(value, typeof(double), parameter, CultureInfo.CurrentCulture), BindingOperations.DoNothing));
            },
            threads: 1);

        await Assert.That(MinConverter.Instance.Convert(null, typeof(double), null, CultureInfo.InvariantCulture)).IsNull();
    }
}
