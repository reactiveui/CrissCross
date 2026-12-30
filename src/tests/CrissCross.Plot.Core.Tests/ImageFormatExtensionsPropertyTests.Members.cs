// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ImageFormatExtensions</c>.</summary>
public sealed class ImageFormatExtensionsPropertyTests
{
    /// <summary>Checks a format has a pixel encoding of the same name exactly when it is a raster format.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RasterFormats_AreThoseWithAPixelEncoding()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-Two, 8], static input =>
        {
            var format = (ImageFormat)input;
            if (!Enum.IsDefined(format))
            {
                return Refuses<ArgumentException>(() => _ = format.IsRasterFormat()) && Refuses<NotSupportedException>(() => _ = format.ToSKFormat());
            }

            return format.IsRasterFormat()
                ? string.Equals(format.ToSKFormat().ToString(), format.ToString(), StringComparison.Ordinal)
                : Refuses<NotSupportedException>(() => _ = format.ToSKFormat());
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
