// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="DividedSizeConverter"/>.</summary>
public sealed partial class DividedSizeConverterPropertyTests
{
    /// <summary>The smallest divisor.</summary>
    private const double Smallest = 1D;

    /// <summary>The largest divisor.</summary>
    private const double Largest = 100D;

    /// <summary>The result times the divisor gives the value back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_Divides() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Select(ValidValues.Length, ValidValues.Between(Smallest, Largest), Drawn.Of),
            static input =>
            {
                const double Error = 1e-6;
                var (value, divisor) = input;
                var result = (double)new DividedSizeConverter().Convert(value, typeof(double), divisor, string.Empty);
                return Math.Abs((result * divisor) - value) <= Error;
            }) > 0).IsTrue();
}
