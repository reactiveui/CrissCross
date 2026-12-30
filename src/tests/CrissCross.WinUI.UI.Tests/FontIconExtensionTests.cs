// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Markup;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Markup;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>FontIconExtension</c>.</summary>
public sealed class FontIconExtensionTests
{
    /// <summary>The extension makes the icon that markup asks for.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MarkupExtensions_ProvideTheirValue()
    {
        const double size = 24D;
        var glyph = (FontIcon)new Font("a").Make();
        var sized = (FontIcon)new Font("b", new("Arial")) { FontSize = size }.Make();
        var blank = (FontIcon)new Font().Make();
        var seen = ($"{glyph.Glyph}{sized.Glyph}{blank.Glyph.Length} {sized.FontSize}");

        await Assert.That(seen).IsEqualTo("ab0 24");
    }

    /// <summary>A font icon extension that the test can call.</summary>
    private sealed class Font : FontIconExtension
    {
        /// <summary>Initializes a new instance of the <see cref="Font"/> class.</summary>
        internal Font()
        {
        }

        /// <summary>Initializes a new instance of the <see cref="Font"/> class.</summary>
        /// <param name="glyph">The glyph.</param>
        internal Font(string glyph)
            : base(glyph)
        {
        }

        /// <summary>Initializes a new instance of the <see cref="Font"/> class.</summary>
        /// <param name="glyph">The glyph.</param>
        /// <param name="family">The font.</param>
        internal Font(string glyph, Microsoft.UI.Xaml.Media.FontFamily family)
            : base(glyph, family)
        {
        }

        /// <summary>Makes the value.</summary>
        /// <returns>The value.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal object Make() => ProvideValue();
    }
}
