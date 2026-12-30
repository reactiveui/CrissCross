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

/// <summary>Checks the rules of <c>SymbolGlyph</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class SymbolGlyphPropertyTests
#else
public sealed class SymbolGlyphPropertyTests
#endif
{
    /// <summary>Every symbol's name parses to the symbol.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_RoundTripsTheName() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<SymbolRegular>(), Gen.Enum<SymbolFilled>(), Drawn.Of).Sample(static (regular, filled) =>
            SymbolGlyph.Parse(regular.ToString()) == regular && SymbolGlyph.ParseFilled(filled.ToString()) == filled)).ThrowsNothing();
}
