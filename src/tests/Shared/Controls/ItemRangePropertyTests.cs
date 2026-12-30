// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>ItemRange</c>.</summary>
public sealed class ItemRangePropertyTests
{
    /// <summary>Verifies a range holds its ends and everything between them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Contains_IncludesBothEnds()
    {
        var index = Gen.Int[-5, 5];
        Gen.Select(index, index, index, Drawn.Of).Sample(static (start, end, item) =>
        {
            var range = new ItemRange(start, end);
            return range.StartIndex == start && range.EndIndex == end
                && range.Contains(item) == (item >= start && item <= end);
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies value equality, the hash and the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Equality_FollowsTheEnds()
    {
        var index = Gen.Int[0, 3];
        Gen.Select(index, index, index, index, Drawn.Of).Sample(static (start, end, otherStart, otherEnd) =>
        {
            var range = new ItemRange(start, end);
            var other = new ItemRange(otherStart, otherEnd);
            var same = start == otherStart && end == otherEnd;
            object boxed = other;
            return (range == other) == same && (range != other) != same
                && range.Equals(other) == same && range.Equals(boxed) == same
                && (!same || range.GetHashCode() == other.GetHashCode())
                && !string.IsNullOrEmpty(range.ToString());
        });
        await Task.CompletedTask;
    }
}
