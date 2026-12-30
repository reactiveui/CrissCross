// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Numerics;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="HtmlTableLimits"/>.</summary>
public sealed class HtmlTableLimitsPropertyTests
{
    /// <summary>The largest limit of a sample.</summary>
    private const int LargestLimit = 1000;

    /// <summary>Checks a table is refused exactly when its columns, or its cells counted without overflow, pass a limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Check_AgreesWithExactArithmetic()
    {
        var size = Gen.OneOf(Gen.Long[0, LargestLimit], Gen.Long[0, long.MaxValue]);

        await Assert.That(() => Gen.Select(size, size, Gen.Int[1, LargestLimit], Gen.Int[1, LargestLimit], Drawn.Of).Sample(
            static (rows, columns, columnLimit, cellLimit) =>
            {
                var limits = new ControlResourceLimits { MaximumTableColumns = columnLimit, MaximumTableCells = cellLimit };
                var expected = columns > columnLimit || new BigInteger(rows) * columns > cellLimit;
                try
                {
                    HtmlTableLimits.Check(rows, columns, limits);
                    return !expected;
                }
                catch (InvalidDataException)
                {
                    return expected;
                }
            })).ThrowsNothing();
    }
}
