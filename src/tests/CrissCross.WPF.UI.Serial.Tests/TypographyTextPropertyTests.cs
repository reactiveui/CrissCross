// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the typography metadata.</summary>
public sealed class TypographyTextPropertyTests
{
    /// <summary>Every typography and color a block is given stays set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_AreKept()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Enum<FontTypography>(), Gen.Enum<TextColor>(), Drawn.Of).Sample(
                static (typography, color) =>
                {
                    TextBlock block = new() { FontTypography = typography, Appearance = color };
                    return block.FontTypography == typography && block.Appearance == color;
                },
                threads: 1);
            return true;
        }
    }
}
