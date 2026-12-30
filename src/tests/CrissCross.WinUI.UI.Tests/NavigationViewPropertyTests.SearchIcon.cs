// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the icon of the search button in the compact pane.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>The size of the copied glyph.</summary>
    private const double GlyphSize = 24D;

    /// <summary>A symbol or glyph icon is copied, and any other icon becomes a magnifying glass.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CopySearchIcon_CopiesTheGlyphOfTheBox()
    {
        var symbol = new SymbolIcon(SymbolRegular.Home24);
        var glyph = new Microsoft.UI.Xaml.Controls.FontIcon { Glyph = "g", FontSize = GlyphSize };
        var system = new Microsoft.UI.Xaml.Controls.SymbolIcon(Symbol.Home);

        var symbolCopy = NavigationView.CopySearchIcon(symbol);
        var glyphCopy = (Microsoft.UI.Xaml.Controls.FontIcon)NavigationView.CopySearchIcon(glyph);
        var systemCopy = (Microsoft.UI.Xaml.Controls.SymbolIcon)NavigationView.CopySearchIcon(system);
        var fallback = (SymbolIcon)NavigationView.CopySearchIcon(null);

        await Assert.That(symbolCopy).IsNotSameReferenceAs(symbol);
        await Assert.That(((SymbolIcon)symbolCopy).Symbol).IsEqualTo(SymbolRegular.Home24);
        await Assert.That(glyphCopy).IsNotSameReferenceAs(glyph);
        await Assert.That($"{glyphCopy.Glyph} {glyphCopy.FontSize}").IsEqualTo("g 24");
        await Assert.That(systemCopy).IsNotSameReferenceAs(system);
        await Assert.That(systemCopy.Symbol).IsEqualTo(Symbol.Home);
        await Assert.That(fallback.Symbol).IsEqualTo(SymbolRegular.Search24);
    }
}
