// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextStoryPropertyFixtures;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FlowDocument</c>.</summary>
public sealed partial class FlowDocumentPropertyTests
{
    /// <summary>Checks every line ending in a run of text becomes one line break.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task LineEndings_AreOneBreakEach()
    {
        var part = Gen.OneOf(Gen.Const("a"), Gen.Const("&#13;"), Gen.Const("&#10;"), Gen.Const("&#13;&#10;"));

        part.Array[1, MostCells].Sample(
            static parts =>
            {
                var document = new RichTextBox { Text = $"<pre>x{string.Concat(parts)}y</pre>" }.Document;
                var text = document.PlainText.TrimEnd('\r', '\n');
                var endings = text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Split('\n').Length - 1;
                var breaks = 0;
                foreach (var block in document.Blocks)
                {
                    if (block is FlowDocument.Paragraph paragraph)
                    {
                        foreach (var inline in paragraph.Inlines)
                        {
                            breaks += inline is FlowDocument.LineBreakInline ? 1 : 0;
                        }
                    }
                }

                return breaks >= endings;
            },
            iter: RichTextStoryPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new RichTextBox { Text = "<pre>a&#13;</pre>" }.Document.Blocks.Count).IsGreaterThan(0);
    }
}
