// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks edits of a document by the positions of its visible text.</summary>
public sealed partial class RichTextDocumentTests
{
    /// <summary>Checks clearing the formatting keeps the text, including characters that HTML reserves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearedFormatting_KeepsTheText()
    {
        var document = Create();
        document.AppendText(" &lt;b&gt; &amp;");
        document.ClearFormatting();
        await Assert.That(document.RenderedText).IsEqualTo($"{Visible} <b> &");
        await Assert.That(document.PlainText).DoesNotContain("<strong>");
    }
}
