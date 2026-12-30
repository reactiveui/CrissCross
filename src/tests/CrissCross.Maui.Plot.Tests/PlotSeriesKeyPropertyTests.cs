// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="PlotSeriesKey"/>.</summary>
public sealed class PlotSeriesKeyPropertyTests
{
    /// <summary>Checks a key is its name and axis, so both count when keys are compared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Key_IsItsNameAndAxis()
    {
        Gen.Select(PlotGenerators.Name, Gen.Int[0, 3], static (name, axis) => new PlotSeriesKey(name, axis)).Equality(static fields => fields
            .Compared(static (key, name) => key with { Name = name }, PlotGenerators.Name)
            .Compared(static (key, axis) => key with { Axis = axis }, Gen.Int));
        var key = new PlotSeriesKey("Speed", 1);

        await Assert.That(key.Name).IsEqualTo("Speed");
        await Assert.That(key.Axis).IsEqualTo(1);
    }
}
