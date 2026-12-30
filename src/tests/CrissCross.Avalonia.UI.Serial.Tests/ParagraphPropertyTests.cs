// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>Paragraph</c>.</summary>
public sealed class ParagraphPropertyTests
{
    /// <summary>Checks a new block has no margin and starts at the left, and keeps what it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task MarginAndTextAlignment_AreKept() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, Registration.Greatest], Gen.Enum<TextAlignment>(), Drawn.Of).Sample(
            static (side, alignment) =>
            {
                FlowDocument.Paragraph block = new();
                var isPlain = block.Margin == default && block.TextAlignment == TextAlignment.Left;
                block.Margin = new(side);
                block.TextAlignment = alignment;
                return isPlain && block.Margin == new Thickness(side) && block.TextAlignment == alignment;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a new paragraph holds no inline and keeps each one added.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Inlines_HoldWhatIsAdded() =>
        await Assert.That(static () => Gen.Int[0, Registration.Least].Sample(
            static count =>
            {
                FlowDocument.Paragraph paragraph = new();
                var isEmpty = paragraph.Inlines.Count == 0;
                for (var index = 0; index < count; index++)
                {
                    paragraph.Inlines.Add(new FlowDocument.RunInline());
                }

                return isEmpty && paragraph.Inlines.Count == count;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
