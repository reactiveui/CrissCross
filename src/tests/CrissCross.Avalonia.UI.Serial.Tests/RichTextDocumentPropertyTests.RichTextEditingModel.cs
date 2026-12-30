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

/// <summary>Tests for <c>RichTextDocument</c>.</summary>
public sealed partial class RichTextDocumentPropertyTests
{
    /// <summary>Checks a sequence of edits leaves the text a plain string would hold, and that ranges are read from it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Edits_KeepTheTextOfThePlainString()
    {
        Gen.Select(Words, Edits.Array[0, RichTextEditingModelPropertyFixtures.Most], Gen.Int[0, Far], Gen.Int[0, Far], Drawn.Of).Sample(
            static (first, edits, offset, length) =>
            {
                var document = new RichTextDocument();
                document.SetText(first);
                var model = first;
                foreach (var edit in edits)
                {
                    model = Apply(document, model, edit);
                }

                var start = Math.Min(offset, model.Length);
                var taken = Math.Min(length, model.Length - start);
                var html = document.GetHtmlRange(start, taken);
                var range = document.GetTextRange(start, taken);
                var isSame = document.RenderedText == model && document.Length == model.Length && range == model[start..(start + taken)];
                var isHtmlSame = string.Equals(RichTextEditingModelPropertyFixtures.ReadLetters(html), range, StringComparison.Ordinal);
                document.ClearFormatting();
                return isSame && isHtmlSame && document.PlainText == model && document.ResourceLimits is null;
            },
            threads: 1);

        await Assert.That(new RichTextDocument().GetHtmlRange(0, 1)).IsEmpty();
    }
}
