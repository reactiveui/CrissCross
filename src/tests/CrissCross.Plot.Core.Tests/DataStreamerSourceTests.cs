// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>DataStreamerSource</c>.</summary>
public sealed class DataStreamerSourceTests
{
    /// <summary>Checks clearing a streamer with a value that does not count leaves it without limits until it has one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Streamer_ClearedWithABadValue_WaitsForAGoodOne()
    {
        DataStreamerSource source = new(new double[NonFiniteLimitCases.Length]);
        source.Clear(double.NaN);
        await Assert.That(source.GetAxisLimits().IsReal).IsFalse();
        source.Add(NonFiniteLimitCases.Reach);
        await Assert.That(source.DataMin).IsEqualTo(NonFiniteLimitCases.Reach);
        await Assert.That(source.GetAxisLimits().Top).IsEqualTo(NonFiniteLimitCases.Reach);
        source.Clear(NonFiniteLimitCases.Reach);
        await Assert.That(source.DataMax).IsEqualTo(NonFiniteLimitCases.Reach);
    }
}
