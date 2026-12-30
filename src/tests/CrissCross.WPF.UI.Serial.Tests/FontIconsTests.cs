// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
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

/// <summary>Examples of drawing an icon with a font character.</summary>
public sealed class FontIconsTests
{
    /// <summary>A size other than the default is kept on the block that draws.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateGlyphs_CopiesTheFont()
    {
        const double size = 40D;
        FontIcon icon = new() { Glyph = "x", FontSize = size, FontWeight = FontWeights.Bold, FontStyle = FontStyles.Italic };
        var block = FontIcons.CreateGlyphs(icon, icon);
        await Assert.That(block.Text == "x"
            && DoubleComparison.AreClose(block.FontSize, size)
            && block.FontWeight == FontWeights.Bold
            && block.FontStyle == FontStyles.Italic
            && !icon.Focusable).IsTrue();
    }

    /// <summary>A default size follows the size of the parent.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateGlyphs_WithTheDefaultSize_FollowsTheParent()
    {
        const double parentSize = 33D;
        FontIcon icon = new() { FontSize = SystemFonts.MessageFontSize };
        System.Windows.Controls.StackPanel parent = new();
        System.Windows.Documents.TextElement.SetFontSize(parent, parentSize);
        _ = parent.Children.Add(icon);
        var block = FontIcons.CreateGlyphs(icon, icon);
        await Assert.That(DoubleComparison.AreClose(block.FontSize, parentSize)).IsTrue();
    }
}
