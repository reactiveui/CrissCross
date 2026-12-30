// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CircularBuffer</c>.</summary>
public sealed partial class CircularBufferPropertyTests
{
    /// <summary>Checks listing gives the newest items the buffer has room for, oldest first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetEnumerator_ListsTheLastItemsInOrder()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Six], Gen.Int.Array[0, Reach / Five], static (size, items) => new BufferCase(size, items)), static input =>
        {
            var buffer = new CrissCross.Plot.Collections.CircularBuffer<int>(input.Capacity);
            foreach (var item in input.Items)
            {
                buffer.Add(item);
            }

            var listed = new List<int>();
            foreach (var item in buffer)
            {
                listed.Add(item);
            }

            var kept = Math.Min(input.Capacity, input.Items.Length);
            var right = listed.Count == kept;
            for (var i = 0; right && i < kept; i++)
            {
                right = listed[i] == input.Items[input.Items.Length - kept + i];
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A capacity and the items added.</summary>
    /// <param name="Capacity">The capacity.</param>
    /// <param name="Items">The items.</param>
    private readonly record struct BufferCase(int Capacity, int[] Items);
}
