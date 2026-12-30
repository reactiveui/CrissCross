// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using SymbolFonts = CrissCross.Reactive.WinUI.UI.Controls.SymbolFonts;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using SymbolFonts = CrissCross.WinUI.UI.Controls.SymbolFonts;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which font the symbols use.</summary>
public sealed class SymbolFontsTests
{
    /// <summary>A font that the application names replaces the font of the package, and anything else does not.</summary>
    /// <param name="filled">Whether the style is filled.</param>
    /// <param name="key">The resource of the application.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false, "FluentSystemIcons")]
    [Arguments(true, "FluentSystemIconsFilled")]
    public async Task GetFont_TakesTheFontOfTheApplication(bool filled, string key)
    {
        var replacement = new FontFamily("Segoe UI");
        using (new ApplicationResourceOverride(key, replacement))
        {
            await Assert.That(SymbolFonts.GetFont(filled).Source).IsEqualTo(replacement.Source);
        }

        using (new ApplicationResourceOverride(key, "not a font"))
        {
            await Assert.That(SymbolFonts.GetFont(filled).Source).IsNotEqualTo(replacement.Source);
        }
    }
}
