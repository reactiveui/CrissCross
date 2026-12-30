// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests searching data sources within the usual distance.</summary>
public sealed class NearestPointExtensionsTests
{
    /// <summary>Checks a source that is not rendered has no point near the mouse.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetNearest_PassesTheUsualDistance()
    {
        var recorder = new DistanceRecorder();

        _ = ((IScatterSource)recorder).GetNearest(default, default);
        await Assert.That(recorder.Distance).IsEqualTo(NearestPointExtensions.DefaultDistance);
        _ = ((ISignalXYSource)recorder).GetNearestX(default, default);
        _ = ((IVectorFieldSource)recorder).GetNearest(default, default);
        await Assert.That(recorder.Distance).IsEqualTo(NearestPointExtensions.DefaultDistance);
    }
}
