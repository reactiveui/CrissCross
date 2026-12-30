// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.FontResolvers;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that each legacy font flag can be read back from the value it becomes.</summary>
public sealed class LegacyFontStylePropertyTests
{
    /// <summary>The weight is bold or normal and the slant italic or upright, each following only its own flag.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Flags_RoundTrip() =>
        await Assert.That(PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (bold, italic) = input;
            var weight = LegacyFontStyle.ToWeight(bold);
            var slant = LegacyFontStyle.ToSlant(italic);
            return (weight == FontWeight.Bold) == bold
                && (weight == FontWeight.Normal) != bold
                && (slant == FontSlant.Italic) == italic
                && (slant == FontSlant.Upright) != italic;
        })).IsGreaterThan(0);
}
