// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ImageIconExtension = CrissCross.Reactive.WinUI.UI.Markup.ImageIconExtension;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ImageIconExtension = CrissCross.WinUI.UI.Markup.ImageIconExtension;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ImageIconExtension</c>.</summary>
public sealed partial class ImageIconExtensionPropertyTests
{
    /// <summary>The icon has the size of the markup.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ProvideValue_MakesAnIconOfTheSize() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Int[1, 64], Gen.Int[1, 64], Drawn.Of),
            static (_, size) =>
            {
                var (width, height) = size;
                var icon = (Microsoft.UI.Xaml.Controls.ImageIcon)new Probe { Width = width, Height = height }.Make();
                return DoubleComparison.AreClose(icon.Width, width) && DoubleComparison.AreClose(icon.Height, height) && icon.Source is null;
            })).IsTrue();

    /// <summary>Exposes the protected method.</summary>
    private sealed class Probe : ImageIconExtension
    {
        /// <summary>Makes the value of the markup.</summary>
        /// <returns>The value.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal object Make() => ProvideValue();
    }
}
