// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Location</c>.</summary>
public sealed class LocationTests
{
    /// <summary>Checks a location gives back its position only in the unit it was made in.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Locations_KeepTheirUnit()
    {
        var pixel = Location.Pixel(1, CoordinateMathCases.Half);
        var data = Location.Coordinates(CoordinateMathCases.Half, 1);
        var none = Location.Unspecified;

        Pixel onScreen = new(1, CoordinateMathCases.Half);
        Coordinates inData = new(CoordinateMathCases.Half, 1);

        await Assert.That(pixel.ToPixel()).IsEqualTo(onScreen);
        await Assert.That(data.ToCoordinates()).IsEqualTo(inData);
        await Assert.That(() => pixel.ToCoordinates()).Throws<InvalidOperationException>();
        await Assert.That(() => data.ToPixel()).Throws<InvalidOperationException>();
        await Assert.That(Drawn.Of(none.Unit, double.IsNaN(none.X), double.IsNaN(none.Y))).IsEqualTo(Drawn.Of(LocationUnit.Unspecified, true, true));
    }
}
