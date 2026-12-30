// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>NamedEdgeValues</c>.</summary>
public sealed class NamedEdgeValuesPropertyTests
{
    /// <summary>Checks two named edge lists are equal exactly when their name and list are the same.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NameAndEdgeValues_DecideEquality()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, Three], Whole.Array[0, Four], static (a, b) => new EdgeCase(a, b)), static input =>
        {
            var name = input.Name.ToString(System.Globalization.CultureInfo.InvariantCulture);
            var values = Array.ConvertAll(input.Values, static v => (double)v);
            var item = new NamedEdgeValues(name, values);
            var (copiedName, copiedValues) = item;
            return item == new NamedEdgeValues(name, values) && item != new NamedEdgeValues($"{name}x", values) && item != new NamedEdgeValues(name, [.. values])
                && copiedName == name && ReferenceEquals(copiedValues, item.EdgeValues) && item.GetHashCode() == new NamedEdgeValues(name, values).GetHashCode();
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A name and some values.</summary>
    /// <param name="Name">The name.</param>
    /// <param name="Values">The values.</param>
    private readonly record struct EdgeCase(int Name, int[] Values);
}
