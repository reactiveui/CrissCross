// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Markup;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Markup;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>SymbolIconExtension</c>.</summary>
public sealed class SymbolIconExtensionTests
{
    /// <summary>The extension makes the icon that markup asks for.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MarkupExtensions_ProvideTheirValue()
    {
        const double size = 24D;
        var symbol = (SymbolIcon)new Symbols(SymbolRegular.Search24, true) { FontSize = size }.Make();
        var plain = (SymbolIcon)new Symbols(SymbolRegular.Add24).Make();
        var none = (SymbolIcon)new Symbols().Make();
        var seen = ($"{symbol.Symbol} {symbol.Filled} {plain.Symbol} {none is not null}");

        await Assert.That(seen).IsEqualTo("Search24 True Add24 True");
    }

    /// <summary>A symbol icon extension that the test can call.</summary>
    private sealed class Symbols : SymbolIconExtension
    {
        /// <summary>Initializes a new instance of the <see cref="Symbols"/> class.</summary>
        internal Symbols()
        {
        }

        /// <summary>Initializes a new instance of the <see cref="Symbols"/> class.</summary>
        /// <param name="symbol">The symbol.</param>
        internal Symbols(SymbolRegular symbol)
            : base(symbol)
        {
        }

        /// <summary>Initializes a new instance of the <see cref="Symbols"/> class.</summary>
        /// <param name="symbol">The symbol.</param>
        /// <param name="filled">Whether it is filled.</param>
        internal Symbols(SymbolRegular symbol, bool filled)
            : base(symbol, filled)
        {
        }

        /// <summary>Makes the value.</summary>
        /// <returns>The value.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal object Make() => ProvideValue();
    }
}
