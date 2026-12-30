// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Hardware;
#else
using CrissCross.WPF.UI.Hardware;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the conversion of a rectangle by its corners.</summary>
public sealed class DpiHelperPropertyTests
{
    /// <summary>The largest length drawn.</summary>
    private const double Longest = 10_000;

    /// <summary>Verifies the converted rectangle runs between the converted corners.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MapCorners_ConvertsEachCorner()
    {
        var length = Gen.Double[0, Longest];
        var move = Gen.Double[0, Longest];
        Gen.Select(Gen.Select(length, length, length, length, Drawn.Of), move, Drawn.Of).Sample(static (lengths, shift) =>
        {
            var (left, top, width, height) = lengths;
            var mapped = DpiHelper.MapCorners(
                new(left, top, width, height),
                shift,
                shift,
                static (point, x, y) => new(point.X + x, point.Y + y));
            return mapped == new Rect(new(left + shift, top + shift), new Point(left + width + shift, top + height + shift));
        });
        await Task.CompletedTask;
    }
}
