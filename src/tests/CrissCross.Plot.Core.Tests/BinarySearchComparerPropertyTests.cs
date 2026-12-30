// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>BinarySearchComparer</c>.</summary>
public sealed class BinarySearchComparerPropertyTests
{
    /// <summary>Checks the comparers order points by X, and refuse what they cannot order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Comparers_OrderByX()
    {
        var number = Gen.Int[-AxisAndPanelCases.Maximum, AxisAndPanelCases.Maximum];

        var checks = PropertyCheck.Holds(Gen.Select(number, number, number, Drawn.Of), static input =>
        {
            var (first, second, y) = input;
            var comparer = BinarySearchComparer.Instance;
            var sign = first.CompareTo(second);
            var a = new Coordinates(first, y);
            var b = new Coordinates(second, 0);
            RootedCoordinateVector rootedA = new(a, default);
            RootedCoordinateVector rootedB = new(b, default);
            RootedPixelVector onScreenA = new(new(first, y), default);
            RootedPixelVector onScreenB = new(new(second, 0), default);
            return comparer.Compare(a, b) == sign && comparer.Compare((double)first, second) == sign
                && comparer.Compare(rootedA, rootedB) == sign
                && comparer.Compare(onScreenA, onScreenB) == sign
                && comparer.Compare((object)a, b) == sign
                && BinarySearchComparer.GetComparer<int>().Compare(first, second) == sign
                && GenericComparer<Coordinates>.Default.Compare(a, b) == sign
                && GenericComparer<decimal>.Default.Compare(first, second) == sign;
        });

        await Assert.That(checks).IsGreaterThan(0);

        IComparer<Coordinates> points = BinarySearchComparer.Instance;
        var untyped = (System.Collections.IComparer)points;
        object same = new Coordinates(1, 1);

        await Assert.That(Drawn.Of(untyped.Compare(same, same), untyped.Compare(null, same), untyped.Compare(same, null))).IsEqualTo(Drawn.Of(0, -1, 1));
        await Assert.That(() => untyped.Compare(same, "text")).Throws<ArgumentException>();
        await Assert.That(static () => GenericComparer<object>.Default).Throws<TypeInitializationException>();
    }
}
