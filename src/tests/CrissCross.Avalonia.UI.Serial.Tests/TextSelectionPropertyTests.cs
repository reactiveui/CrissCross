// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextEditingModelPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>TextSelection</c>.</summary>
public sealed partial class TextSelectionPropertyTests
{
    /// <summary>Checks a selection between two pointers is the letters between them, whichever pointer comes first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Selection_IsTheTextBetweenItsPointers()
    {
        Gen.Select(Words, Gen.Int[0, Most], Gen.Int[0, Most], Drawn.Of).Sample(
            static (text, first, second) =>
            {
                var document = new FlowDocument();
                document.SetText(text);
                var selection = new TextSelection(document);
                var startsEmpty = selection is { IsEmpty: true, Length: 0 } && string.IsNullOrEmpty(selection.Text);
                var a = Math.Min(first, text.Length);
                var b = Math.Min(second, text.Length);
                selection.Select(document.GetTextPointer(a), document.GetTextPointer(b));
                var low = Math.Min(a, b);
                var expected = text.Substring(low, Math.Abs(a - b));
                var isSelected = selection.Text == expected
                    && selection.Length == expected.Length
                    && selection.IsEmpty == (expected.Length == 0)
                    && selection.GetRange() == new DocumentSpan(low, expected.Length)
                    && ReferenceEquals(selection.Document, document)
                    && selection.Start.Offset == a
                    && selection.End.Offset == b;
                selection.ApplyFormatting(TextFormatType.Bold);
                var isBold = BoldText(document) == expected;
                selection.SelectAll();
                var isAll = selection.Text == text;
                selection.Clear();
                return startsEmpty && isSelected && isBold && isAll && selection.IsEmpty;
            },
            threads: 1);

        await Assert.That(static () => new TextSelection(new()).Select(new FlowDocument().ContentStart, new FlowDocument().ContentStart))
            .Throws<InvalidOperationException>();
    }
}
