// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>GenericComparer</c>.</summary>
public sealed class GenericComparerPropertyTests
{
    /// <summary>Checks the comparer orders numbers as they compare themselves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Default_OrdersAsTheTypeDoes()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Whole, Whole, static (a, b) => new Coordinates(a, b)), static input =>
        {
            var order = GenericComparer<int>.Default.Compare((int)input.X, (int)input.Y);
            return Math.Sign(order) == Math.Sign(((int)input.X).CompareTo((int)input.Y)) && ReferenceEquals(GenericComparer<int>.Default, GenericComparer<int>.Default);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
