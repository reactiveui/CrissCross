// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>DataSourceExtensions</c>.</summary>
public sealed class DataSourceExtensionsPropertyTests
{
    /// <summary>Checks searching a sorted list, or part of it, answers as searching an array does, and order is told.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BinarySearch_AgreesWithTheArrayOne()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Whole.Array[0, 10], Whole, Count, Count, static (values, wanted, a, b) => new SearchCase(values, wanted, a, b)), static input =>
        {
            var sorted = (int[])input.Values.Clone();
            Array.Sort(sorted);
            IReadOnlyList<int> list = sorted;
            var from = sorted.Length == 0 ? 0 : input.From % sorted.Length;
            var length = Math.Min(input.Length, sorted.Length - from);
            var found = list.BinarySearch(from, length, input.Wanted);
            var expected = Array.BinarySearch(sorted, from, length, input.Wanted);
            var ascending = true;
            for (var i = 1; i < input.Values.Length; i++)
            {
                ascending &= input.Values[i] >= input.Values[i - 1];
            }

            return (found < 0 ? found == expected : sorted[found] == input.Wanted && expected >= 0)
                && input.Values.IsAscending(null) == (ascending && input.Values.Length > 0)
                && Refuses<ArgumentOutOfRangeException>(() => _ = list.BinarySearch(0, sorted.Length + 1, input.Wanted));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the drawn part of a source lies inside its data, and the closest index stays inside that part.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetRenderIndexRange_IsTheAskedPartOfTheData()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Count, Gen.Int[-Three, 14], Gen.Int[-Three, 14], Whole, static (a, b, c, d) => new RenderCase(a, b, c, d)), static input =>
        {
            var ys = new Coordinates[input.Length];
            var source = new DataSources.CoordinateDataSource(ys) { MinRenderIndex = input.First, MaxRenderIndex = input.Last };
            var low = Math.Max(0, input.First);
            var high = Math.Min(input.Length - 1, input.Last);
            var range = source.GetRenderIndexRange();
            var count = source.GetRenderIndexCount();
            var right = count == Math.Max(0, high - low + 1);
            if (input.Length > 0 && input.First >= 0 && input.First < input.Length && input.First <= high)
            {
                right &= range.Min == input.First && range.Max == high;
                var numbers = new int[input.Length];
                for (var i = 0; i < numbers.Length; i++)
                {
                    numbers[i] = i * Three;
                }

                var closest = numbers.GetClosestIndex(input.Wanted, range, null);
                var atOrAbove = range.Min;
                while (atOrAbove < range.Max && numbers[atOrAbove] < input.Wanted)
                {
                    atOrAbove++;
                }

                right &= closest == atOrAbove;
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Values to search and the part of them to search.</summary>
    /// <param name="Values">The values.</param>
    /// <param name="Wanted">The value looked for.</param>
    /// <param name="From">Where to start.</param>
    /// <param name="Length">How far to look.</param>
    private readonly record struct SearchCase(int[] Values, int Wanted, int From, int Length);

    /// <summary>A source length and the part of it to draw.</summary>
    /// <param name="Length">The length.</param>
    /// <param name="First">The first index to draw.</param>
    /// <param name="Last">The last index to draw.</param>
    /// <param name="Wanted">The value looked for.</param>
    private readonly record struct RenderCase(int Length, int First, int Last, int Wanted);
}
