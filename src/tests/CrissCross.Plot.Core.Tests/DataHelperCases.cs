// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Runtime.CompilerServices;
using CrissCross.Plot.FontResolvers;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the helpers behind the data: list views, range trees, images and font files.</summary>
internal static class DataHelperCases
{
    /// <summary>The largest number tried.</summary>
    internal const int Maximum = 20;

    /// <summary>Two of something.</summary>
    internal const int Pair = 2;

    /// <summary>Makes a resolver with the older constructor, which is obsolete and so reached without naming it.</summary>
    /// <param name="path">The font file.</param>
    /// <param name="styled">Whether it is bold and italic.</param>
    /// <returns>The resolver.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static FileFontResolver Legacy(string path, bool styled) =>
        new("name", path, styled ? FontWeight.Bold : FontWeight.Normal, styled ? FontSlant.Italic : FontSlant.Upright, FontSpacing.Normal);

    /// <summary>Checks a list view lists the expected items by place and by enumeration.</summary>
    /// <param name="view">The view.</param>
    /// <param name="expected">The items.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Lists(IReadOnlyList<int> view, int[] expected)
    {
        if (view.Count != expected.Length)
        {
            return false;
        }

        var place = 0;
        foreach (var item in view)
        {
            if (item != expected[place] || view[place] != item)
            {
                return false;
            }

            place++;
        }

        var untyped = 0;
        foreach (var item in (IEnumerable)view)
        {
            untyped += Equals(item, expected[untyped]) ? 1 : 0;
        }

        return place == expected.Length && untyped == expected.Length;
    }
}
