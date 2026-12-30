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

/// <summary>Properties of drawing an icon with a font character.</summary>
public sealed class FontIconsPropertyTests
{
    /// <summary>The longest character string drawn.</summary>
    private const int Longest = 4;

    /// <summary>A change of the glyph reaches the block of an icon that has been drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GlyphMetadata_CopiesEveryChangeToTheBlock()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.String[1, Longest].Sample(
                static glyph =>
                {
                    ExposedFontIcon icon = new();
                    icon.Draw();
                    icon.Glyph = glyph;
                    return icon.Drawn!.Text == glyph;
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>A font icon whose block the test can read.</summary>
    private sealed class ExposedFontIcon : FontIcon
    {
        /// <summary>Gets the block that draws.</summary>
        internal System.Windows.Controls.TextBlock? Drawn => TextBlock;

        /// <summary>Makes the block.</summary>
        internal void Draw() => _ = InitializeChildren();
    }
}
