// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using BenchmarkDotNet.Attributes;
using CrissCross.Avalonia.UI.Controls;

namespace CrissCross.Avalonia.UI.Benchmarks;

/// <summary>Measures reading, searching and writing HTML, for a short fragment and for a document of about 50 KB.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("HtmlParserBenchmark {Length}")]
public class HtmlParserBenchmark
{
    /// <summary>One section of the document: a heading, formatted text, a list and a table.</summary>
    private const string Section = "<h2 id=\"h\">Heading &amp; more</h2><p style=\"text-align: justify; color: #333333\">Some <strong>bold</strong>, <em>italic</em> "
        + "and <a href=\"https://example.test/?a=1&amp;b=2\">linked</a> text with a non-breaking&nbsp;space and an accent \u00E9.</p>"
        + "<ul>\r\n  <li>One</li>\r\n  <li><span data-docx-run=\"r\">Two</span></li>\r\n</ul>"
        + "<table><tr><th>Name</th><th>Value</th></tr><tr><td>a</td><td><img src=\"a.png\" width=\"10\"></td></tr></table>";

    /// <summary>The elements that are searched for.</summary>
    private static readonly HtmlMatch[] Cells = [new("td"), new("th")];

    /// <summary>The source.</summary>
    private string _html = string.Empty;

    /// <summary>The parsed source.</summary>
    private HtmlNode _document = null!;

    /// <summary>Gets or sets the number of characters the source is at least.</summary>
    [Params(200, 50 * 1024)]
    public int Length { get; set; }

    /// <summary>Makes the source and parses it.</summary>
    [GlobalSetup]
    public void Setup()
    {
        var html = new StringBuilder("<!DOCTYPE html><html><head><title>Benchmark</title></head><body>");
        do
        {
            _ = html.Append(Section);
        }
        while (html.Length < Length);

        _html = html.Append("</body></html>").ToString();
        _document = HtmlDocumentParser.Parse(_html);
    }

    /// <summary>Parses the source.</summary>
    /// <returns>The number of attributes of the root element.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int Parse() => HtmlDocumentParser.Parse(_html).DocumentElement!.Attributes.Count;

    /// <summary>Writes the document as markup.</summary>
    /// <returns>The length of the markup.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int Write() => _document.ToHtml().Length;

    /// <summary>Finds every table cell of the document.</summary>
    /// <returns>The number of cells.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int FindCells() => _document.FindAll(Cells).Count;

    /// <summary>Reads the text of the document.</summary>
    /// <returns>The length of the text.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int ReadText() => _document.Body!.TextContent.Length;
}
