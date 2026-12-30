// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using FontIcon = CrissCross.Reactive.Avalonia.UI.Controls.FontIcon;
using IconElement = CrissCross.Reactive.Avalonia.UI.Controls.IconElement;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
using FontIcon = CrissCross.Avalonia.UI.Controls.FontIcon;
using IconElement = CrissCross.Avalonia.UI.Controls.IconElement;
#endif
using static CrissCross.Avalonia.UI.Tests.IconDrawingPropertyFixtures;
using Border = Avalonia.Controls.Border;
using Control = Avalonia.Controls.Control;
using Size = Avalonia.Size;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>SymbolIcon</c>.</summary>
public sealed partial class SymbolIconPropertyTests
{
    /// <summary>Checks a symbol icon draws the glyph of its symbol, filled or not, however it is made.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task SymbolIcons_HaveTheGlyphOfTheirSymbol()
    {
        Gen.Select(Gen.Enum<SymbolRegular>(), Gen.Int[Smallest, Largest], Gen.Bool, Gen.Int[0, 3], Drawn.Of).Sample(
            static (symbol, size, filled, form) =>
            {
                var icon = form switch
                {
                    0 => new SymbolIcon(symbol),
                    1 => new SymbolIcon(symbol, size),
                    _ => new SymbolIcon(symbol, size, filled),
                };
                var isFilled = form >= WithFill && filled;
                var glyph = isFilled ? symbol.Swap().GetString() : symbol.GetString();
                var isMade = icon.Glyph == glyph && icon.FontSize.CompareTo(form == 0 ? SymbolSize : size) == 0 && icon.Filled == isFilled;
                var later = new ExposedSymbolIcon { Symbol = symbol, Filled = isFilled, Glyph = null };
                _ = Every.Ran(later.Initialize);
                return isMade && icon.Symbol == symbol && later.Glyph == glyph && later.Runs > 0;
            },
            iter: IconDrawingPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new SymbolIcon().Glyph).IsNotNull();
    }
}
