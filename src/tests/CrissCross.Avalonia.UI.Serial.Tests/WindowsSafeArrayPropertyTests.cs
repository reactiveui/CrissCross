// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="WindowsSafeArray"/>.</summary>
public sealed class WindowsSafeArrayPropertyTests
{
    /// <summary>The longest array of a sample.</summary>
    private const int LongestArray = 4096;

    /// <summary>Checks numbers come back from their array, and freeing it leaves nothing behind.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Numbers_RoundTrip()
    {
        using var arrays = new FakeSafeArrays();

        await Assert.That(() => Gen.Select(Gen.Int.Array[0, LongestArray], Gen.Double.Array[0, LongestArray], Drawn.Of).Sample(
            (integers, doubles) =>
            {
                ReadOnlySpan<int> wholes = integers;
                ReadOnlySpan<double> fractions = doubles;
                var first = WindowsSafeArray.FromValues(wholes, arrays.Calls);
                var second = WindowsSafeArray.FromValues(fractions, arrays.Calls);
                var same = WindowsSafeArray.ToValues<int>(first, arrays.Calls).AsSpan().SequenceEqual(integers)
                    && WindowsSafeArray.ToValues<double>(second, arrays.Calls).AsSpan().SequenceEqual(doubles);
                arrays.Calls.Free(first, WindowsVariant.Int32);
                arrays.Calls.Free(second, WindowsVariant.Double);
                return same && arrays.Live == 0 && arrays.Locks == 0;
            },
            threads: 1)).ThrowsNothing();
    }
}
