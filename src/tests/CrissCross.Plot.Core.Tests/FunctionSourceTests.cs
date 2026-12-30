// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>FunctionSource</c>.</summary>
public sealed class FunctionSourceTests
{
    /// <summary>Checks a function source asks for a range only when it has a way to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FunctionSource_GivesTheRangeItIsGiven()
    {
        FunctionSource source = new(static x => x);
        CoordinateRange asked = new(1, ListViewCases.Most);
        await Assert.That(source.GetRangeY(asked)).IsEqualTo(CoordinateRange.NotSet);
        source.GetRangeYFunc = static range => new(range.Max, range.Min);
        CoordinateRange given = new(ListViewCases.Most, 1);
        await Assert.That(source.GetRangeY(asked)).IsEqualTo(given);
    }
}
