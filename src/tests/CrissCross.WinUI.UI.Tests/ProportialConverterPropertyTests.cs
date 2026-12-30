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

/// <summary>Checks the rules of <see cref="ProportialConverter"/>.</summary>
public sealed class ProportialConverterPropertyTests
{
    /// <summary>The smallest scale.</summary>
    private const double Smallest = 1D;

    /// <summary>The largest scale.</summary>
    private const double Largest = 1_000D;

    /// <summary>The value grows in proportion to the available size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_ScalesToTheAvailableSize() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Select(ValidValues.Length, ValidValues.Length, ValidValues.Between(Smallest, Largest), Drawn.Of),
            static input =>
            {
                const double Error = 1e-6;
                var (value, size, scale) = input;
                var result = Convert.ToDouble(new ProportialConverter().Convert([value, size, scale], null), System.Globalization.CultureInfo.InvariantCulture);
                return Math.Abs((result * scale) - (value * size)) <= Error * Math.Max(1D, value * size);
            }) > 0).IsTrue();
}
