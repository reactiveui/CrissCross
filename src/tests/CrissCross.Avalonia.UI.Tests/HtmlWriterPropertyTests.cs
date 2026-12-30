// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="HtmlWriter"/>.</summary>
public sealed class HtmlWriterPropertyTests
{
    /// <summary>Checks what is written for any document is read back as the same document, and is the markup of its nodes one after another.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WriteString_IsReadBackAndIsTheMarkupOfEachNode() =>
        await Assert.That(static () => HtmlMarkupGenerators.Markup.Sample(static html =>
        {
            var body = HtmlDocumentParser.Parse(html).Body!;
            var written = HtmlWriter.WriteString(body, includeSelf: false);
            var pieces = new System.Text.StringBuilder();
            foreach (var child in body.ChildNodes)
            {
                _ = pieces.Append(HtmlWriter.WriteString(child, includeSelf: true));
            }

            var whole = HtmlWriter.WriteString(body, includeSelf: true);

            // A document of frames has a frame set where the body would be.
            return written == pieces.ToString()
                && whole.StartsWith($"<{body.LocalName}", StringComparison.Ordinal)
                && whole.EndsWith($">{written}</{body.LocalName}>", StringComparison.Ordinal);
        })).ThrowsNothing();
}
