// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveHandle</c>.</summary>
public sealed class InteractiveHandlePropertyTests
{
    /// <summary>Checks a handle keeps its parts and names its parent type and number in text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ParentIndexCursorAndToString_DescribeTheHandle()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, Reach], static input =>
        {
            using var plot = new Plot();
            var parent = plot.Add.InteractiveMarker(new(0, 0));
            var handle = new InteractiveHandle(parent, Cursor.Hand, input);
            var text = handle.ToString();
            return ReferenceEquals(handle.Parent, parent) && handle.Index == input && handle.Cursor == Cursor.Hand
                && text.Contains(parent.GetType().Name, StringComparison.Ordinal)
                && text.EndsWith(input.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
