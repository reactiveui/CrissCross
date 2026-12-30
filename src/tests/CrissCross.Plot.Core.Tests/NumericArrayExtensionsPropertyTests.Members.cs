// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>NumericArrayExtensions</c>.</summary>
public sealed class NumericArrayExtensionsPropertyTests
{
    /// <summary>Checks numbers are carried over into another numeric kind, and a short destination is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertTo_RoundsIntoTheOtherKind()
    {
        var checks = PropertyCheck.Holds(Whole.Array[0, 8], static input =>
        {
            var values = Array.ConvertAll(input, static v => (double)v);
            var whole = new int[values.Length];
            var real = new float[values.Length + 1];
            values.ConvertTo(whole);
            values.ConvertTo(real);
            var right = whole.AsSpan().SequenceEqual(input);
            for (var i = 0; right && i < values.Length; i++)
            {
                right = Exactly.Same(real[i], values[i]);
            }

            return right && (values.Length == 0 || Refuses<ArgumentOutOfRangeException>(() => values.ConvertTo(new int[values.Length - 1])));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
