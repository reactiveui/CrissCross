// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.ValueCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Location</c>.</summary>
public sealed partial class LocationPropertyTests
{
    /// <summary>Checks a location gives back what it was made from, and refuses to be read as the other kind.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Locations_KeepTheirUnit()
    {
        var checks = PropertyCheck.Holds(ValueCases.Numbers, static input =>
        {
            var (a, b, c, d) = input;
            var pixel = Location.Pixel(a, b);
            var coordinates = Location.Coordinates(c, d);
            var nowhere = Location.Unspecified;
            var ok = pixel.Unit == LocationUnit.Pixel && coordinates.Unit == LocationUnit.Coordinates && nowhere.Unit == LocationUnit.Unspecified
                && double.IsNaN(nowhere.X) && double.IsNaN(nowhere.Y) && pixel.ToPixel().Equals(new(a, b)) && coordinates.ToCoordinates().Equals(new(c, d))
                && Throws(() => _ = pixel.ToCoordinates()) && Throws(() => _ = coordinates.ToPixel());
            pixel.X = c;
            pixel.Y = d;
            return ok && pixel.ToPixel().Equals(new(c, d));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
