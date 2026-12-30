// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataSources;

/// <summary>The number of values a <see cref="SegmentedTree{T}"/> can hold.</summary>
internal static class SegmentedTreeCapacity
{
    /// <summary>The largest supported power-of-two tree capacity.</summary>
    internal const int Maximum = 0x40_00_00_00;

    /// <summary>Checks a tree can be built for a number of values.</summary>
    /// <param name="length">The number of values.</param>
    /// <exception cref="ArgumentOutOfRangeException">There are no values, or too many.</exception>
    internal static void Validate(int length)
    {
        // Callers meet these errors through the tree, so they name the property that holds the values.
        const string Property = nameof(SegmentedTree<>.SourceArray);
        ArgumentOutOfRangeExceptionHelper.ThrowIfZero(length, Property);

        if (length > Maximum)
        {
            throw new ArgumentOutOfRangeException(Property, length, $"The source array cannot exceed {Maximum} elements.");
        }
    }
}
