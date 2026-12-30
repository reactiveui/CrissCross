// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the editor reads and converts any markup made of the words it knows.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class HtmlContentParserPropertyTests
{
    /// <summary>The number of documents each property is given.</summary>
    private const int Samples = 5_000;

    /// <summary>Checks any markup is read, and can be changed without failing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyMarkup_IsReadAndEdited() => await Assert.That(static () => Vocabulary.Html.Sample(
        static html =>
        {
            var document = new RichTextDocument();
            document.SetText(html);
            var length = document.Length;
            var middle = length >> 1;
            _ = document.RenderedText;
            _ = HtmlDocumentNormalizer.Normalize(html, normalizeWhitespace: true);
            _ = document.ToggleFormatting(0, length, TextFormatType.Bold);
            _ = document.ToggleFormatting(0, length, TextFormatType.Underline);
            document.ClearFormatting(middle, 1);
            _ = HtmlSelectionFragment.Create(html, middle, length);
        },
        iter: Samples)).ThrowsNothing();

    /// <summary>Checks text positions count the characters that are drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyMarkup_HasPositionsForWhatIsDrawn() => await Assert.That(static () => Vocabulary.Html.Sample(
        static html =>
        {
            var drawn = new StringBuilder();
            foreach (var segment in HtmlContentParser.Parse(html))
            {
                // A picture counts as one object character.
                _ = drawn.Append(segment.IsImage ? "\uFFFC" : segment.Text);
            }

            var projection = HtmlTextProjection.Create(html);
            var (start, length) = projection.GetSourceRange(0, projection.Length);
            return projection.Text == drawn.ToString()
                && start >= 0 && length >= 0 && start + length <= html.Length;
        },
        iter: Samples)).ThrowsNothing();

    /// <summary>Checks each letter of misplaced content is found at its own place in the source.</summary>
    /// <param name="html">The markup, with each drawn letter written once.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<table>q<tr><td>z</td></tr>w</table>")]
    [Arguments("<table><tr>q<td>z</td></tr></table>")]
    [Arguments("<svg><template>q</template>z</svg>")]
    [Arguments("<svg><![CDATA[q]]>z</svg>")]
    public async Task MisplacedContent_HasItsOwnSourcePosition(string html)
    {
        var projection = HtmlTextProjection.Create(html);
        foreach (var letter in "qz")
        {
            var (start, length) = projection.GetSourceRange(projection.Text.IndexOf(letter), 1);

            await Assert.That(html[start..(start + length)]).IsEqualTo(letter.ToString());
        }
    }

    /// <summary>Checks text positions count the characters that are drawn, where a parser ignores or moves markup.</summary>
    /// <param name="html">The markup.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<head>text </head>")]
    [Arguments("<head><title>t</title><meta charset=\"utf-8\">\n</head><p>a</p>")]
    [Arguments("<strike>\n<head>\n</head></strike>")]
    [Arguments("<sub></sub><head> </head>")]
    [Arguments("<iframe>\n<div>a\nb</div></iframe>after")]
    [Arguments("<pre>\n  </pre>")]
    [Arguments("<pre>\r\na</pre>")]
    [Arguments("x<v:imagedata src=\"d\">\n</v:imagedata>y")]
    [Arguments("<v:imagedata>a\nb</v:imagedata>")]
    public async Task IgnoredAndMovedMarkup_HasPositionsForWhatIsDrawn(string html)
    {
        var drawn = new StringBuilder();
        foreach (var segment in HtmlContentParser.Parse(html))
        {
            // A picture counts as one object character.
            _ = drawn.Append(segment.IsImage ? "\uFFFC" : segment.Text);
        }

        await Assert.That(HtmlTextProjection.Create(html).Text).IsEqualTo(drawn.ToString());
    }

    /// <summary>Checks any markup is converted and read back, or refused with a documented exception.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyMarkup_IsConvertedOrRefused() => await Assert.That(static () => Vocabulary.Html.Sample(
        static html =>
        {
            try
            {
                _ = DocxDocumentConverter.ToHtml(DocxDocumentConverter.ToDocx(html));
            }
            catch (Exception error) when (error is InvalidDataException or NotSupportedException or FormatException)
            {
                // Refused.
            }

            try
            {
                _ = RtfDocumentConverter.ToHtml(RtfDocumentConverter.ToRtf(html));
            }
            catch (Exception error) when (error is NotSupportedException or FormatException)
            {
                // Refused.
            }
        },
        iter: Samples)).ThrowsNothing();
}
