// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.GuardCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>AlphaType</c>.</summary>
public sealed class AlphaTypePropertyTests
{
    /// <summary>Checks the bytes of a picture are described by their alpha and channel order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AlphaTypes_AreDescribed()
    {
        var checks = PropertyCheck.Holds(Gen.Enum<SKAlphaType>(), static alpha =>
        {
            var expected = alpha switch
            {
                SKAlphaType.Opaque => AlphaType.Opaque,
                SKAlphaType.Premul => AlphaType.Premultiplied,
                SKAlphaType.Unpremul => AlphaType.Unpremultiplied,
                _ => AlphaType.Unknown,
            };
            return Image.ToAlphaType(alpha) == expected && Image.ToAlphaType((SKAlphaType)NoSuchValue) == AlphaType.Unknown;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
