// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
using TextBlock = CrissCross.Reactive.WinUI.UI.Controls.TextBlock;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
using TextBlock = CrissCross.WinUI.UI.Controls.TextBlock;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>TextBlock</c>.</summary>
public sealed partial class TextBlockPropertyTests
{
    /// <summary>The text element shows the text and the font of the block.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnTextChangedAndApplyFont_ReachTheTextElement() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeText(),
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 0, 8], Gen.Int[8, 72], Drawn.Of),
            static (block, input) =>
            {
                var (text, size) = input;
                block.Text = text;
                block.FontSize = size;
                block.Refresh();
                var element = (NativeTextBlock)block.Element;
                return element.Text == text && DoubleComparison.AreClose(element.FontSize, size);
            })).IsTrue();

    /// <summary>Exposes the protected members.</summary>
    private sealed class ProbeText : TextBlock
    {
        /// <summary>Gets the element that shows the text.</summary>
        internal Microsoft.UI.Xaml.FrameworkElement Element => TextElement;

        /// <summary>Copies the font to the text element.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Refresh() => ApplyFont();
    }
}
