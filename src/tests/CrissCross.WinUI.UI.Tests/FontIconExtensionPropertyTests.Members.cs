// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using FontIconExtension = CrissCross.Reactive.WinUI.UI.Markup.FontIconExtension;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using FontIconExtension = CrissCross.WinUI.UI.Markup.FontIconExtension;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>FontIconExtension</c>.</summary>
public sealed partial class FontIconExtensionPropertyTests
{
    /// <summary>The icon holds the glyph, and the size only when one is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ProvideValue_MakesAnIconWithTheSettings() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 0, 3].Null(), Gen.Int[0, 40], Drawn.Of),
            static (_, input) =>
            {
                var (glyph, size) = input;
                var extension = new Probe { Glyph = glyph, FontSize = size };
                var icon = (Microsoft.UI.Xaml.Controls.FontIcon)extension.Make();
                var plain = new Microsoft.UI.Xaml.Controls.FontIcon();
                return icon.Glyph == (glyph ?? string.Empty) && DoubleComparison.AreClose(icon.FontSize, size > 0 ? size : plain.FontSize);
            })).IsTrue();

    /// <summary>Exposes the protected method.</summary>
    private sealed class Probe : FontIconExtension
    {
        /// <summary>Makes the value of the markup.</summary>
        /// <returns>The value.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal object Make() => ProvideValue();
    }
}
