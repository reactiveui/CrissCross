// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.FontResolvers;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the weight and slant that the legacy font flags become.</summary>
public sealed class LegacyFontStyleTests
{
    /// <summary>The legacy flags become the matching weight and slant.</summary>
    /// <param name="flag">The flag.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task LegacyFontStyle_MapsTheFlags(bool flag)
    {
        using (Assert.Multiple())
        {
            await Assert.That(LegacyFontStyle.ToWeight(flag)).IsEqualTo(flag ? FontWeight.Bold : FontWeight.Normal);
            await Assert.That(LegacyFontStyle.ToSlant(flag)).IsEqualTo(flag ? FontSlant.Italic : FontSlant.Upright);
        }
    }
}
