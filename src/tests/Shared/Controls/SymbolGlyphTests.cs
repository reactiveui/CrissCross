// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>SymbolGlyph</c>.</summary>
public sealed class SymbolGlyphTests
{
    /// <summary>A name that is no symbol gives the default of its style.</summary>
    /// <param name="name">The name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("NoSuchSymbol")]
    public async Task Parse_OfAnUnknownName_GivesTheDefault(string name)
    {
        await Assert.That(SymbolGlyph.Parse(name)).IsEqualTo(SymbolGlyph.DefaultIcon);
        await Assert.That(SymbolGlyph.ParseFilled(name)).IsEqualTo(SymbolGlyph.DefaultFilledIcon);
    }
}
