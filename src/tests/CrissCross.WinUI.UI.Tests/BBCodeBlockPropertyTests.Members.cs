// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
#if REACTIVE_SHIM
using BBCodeBlock = CrissCross.Reactive.WinUI.UI.Controls.BBCodeBlock;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using BBCodeBlock = CrissCross.WinUI.UI.Controls.BBCodeBlock;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>BBCodeBlock</c>.</summary>
public sealed partial class BBCodeBlockPropertyTests
{
    /// <summary>Text without tags is shown as it is, in the font size of the block.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnTextChangedAndApplyFont_ReachTheRichTextElement() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeCode(),
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 1, 8], Gen.Int[8, 72], Drawn.Of),
            static (block, input) =>
            {
                var (text, size) = input;
                block.Text = text;
                block.FontSize = size;
                block.Refresh();
                var view = (RichTextBlock)block.Element;
                var shown = new System.Text.StringBuilder();
                foreach (var paragraph in view.Blocks)
                {
                    foreach (var inline in ((Paragraph)paragraph).Inlines)
                    {
                        _ = shown.Append(inline is Run run ? run.Text : string.Empty);
                    }
                }

                return shown.ToString() == text && DoubleComparison.AreClose(view.FontSize, size);
            })).IsTrue();

    /// <summary>Exposes the protected members.</summary>
    private sealed class ProbeCode : BBCodeBlock
    {
        /// <summary>Gets the element that shows the text.</summary>
        internal Microsoft.UI.Xaml.FrameworkElement Element => TextElement;

        /// <summary>Copies the font to the text element.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Refresh() => ApplyFont();
    }
}
