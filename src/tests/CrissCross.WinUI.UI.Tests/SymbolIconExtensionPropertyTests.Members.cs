// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;
using SymbolIconExtension = CrissCross.Reactive.WinUI.UI.Markup.SymbolIconExtension;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;
using SymbolIconExtension = CrissCross.WinUI.UI.Markup.SymbolIconExtension;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>SymbolIconExtension</c>.</summary>
public sealed partial class SymbolIconExtensionPropertyTests
{
    /// <summary>The icon shows the symbol, in the filled form when asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ProvideValue_MakesAnIconOfTheSymbol() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Int[0, 50], Gen.Bool, Gen.Int[0, 40], Drawn.Of),
            static (_, input) =>
            {
                var (which, filled, size) = input;
                var extension = new Probe { Filled = filled, FontSize = size };
                var symbol = extension.Symbol;
                var icon = (SymbolIcon)extension.Make();
                return icon.Symbol == symbol && icon.Filled == filled && (size == 0 || DoubleComparison.AreClose(icon.FontSize, size)) && which >= 0;
            })).IsTrue();

    /// <summary>Exposes the protected method.</summary>
    private sealed class Probe : SymbolIconExtension
    {
        /// <summary>Makes the value of the markup.</summary>
        /// <returns>The value.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal object Make() => ProvideValue();
    }
}
