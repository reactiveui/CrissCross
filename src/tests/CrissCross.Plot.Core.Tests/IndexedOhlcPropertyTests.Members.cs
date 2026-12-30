// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IndexedOhlc</c>.</summary>
public sealed class IndexedOhlcPropertyTests
{
    /// <summary>Checks two numbered prices are equal exactly when their number and prices are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IndexAndOhlc_DecideEquality()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Count, Gen.Int[1, 50], static (a, b) => new PriceCase(a, b)), static input =>
        {
            var price = new OHLC(input.Price, input.Price + 1, input.Price - 1, input.Price, new DateTimeOffset(2000, 1, 1, 0, 0, 0, TimeSpan.Zero), TimeSpan.FromDays(1));
            var item = new IndexedOhlc(input.Number, price);
            return item == new IndexedOhlc(input.Number, price) && item != item with { Index = input.Number + 1 }
                && item.Index == input.Number && item.Ohlc.Equals(price);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A number and a price.</summary>
    /// <param name="Number">The number.</param>
    /// <param name="Price">The price.</param>
    private readonly record struct PriceCase(int Number, int Price);
}
