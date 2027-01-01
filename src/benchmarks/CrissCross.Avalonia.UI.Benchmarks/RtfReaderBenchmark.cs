// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using BenchmarkDotNet.Attributes;
using CrissCross.Avalonia.UI.Controls;

namespace CrissCross.Avalonia.UI.Benchmarks;

/// <summary>Measures reading and writing RTF, for a short fragment and for a document of about 50 KB of HTML.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("RtfReaderBenchmark {Length}")]
public class RtfReaderBenchmark
{
    /// <summary>One section of the document: a heading, formatted text, a list and a table.</summary>
    private const string Section = "<h2>Heading &amp; more</h2><p style=\"text-align: justify; color: #333333\">Some <strong>bold</strong>, <em>italic</em> "
        + "and <u>underlined</u> text with a non-breaking&nbsp;space, an accent \u00E9 and a face \U0001F600.</p>"
        + "<ul><li>One</li><li>Two</li></ul>"
        + "<table><tr><th>Name</th><th>Value</th></tr><tr><td>a</td><td>b</td></tr></table>";

    /// <summary>The HTML that is written as RTF.</summary>
    private string _html = string.Empty;

    /// <summary>The RTF that is read.</summary>
    private string _rtf = string.Empty;

    /// <summary>Gets or sets the number of characters the HTML is at least.</summary>
    [Params(200, 50 * 1024)]
    public int Length { get; set; }

    /// <summary>Makes the HTML and writes it as the RTF to read.</summary>
    [GlobalSetup]
    public void Setup()
    {
        var html = new StringBuilder();
        do
        {
            _ = html.Append(Section);
        }
        while (html.Length < Length);

        _html = html.ToString();
        _rtf = RtfDocumentConverter.ToRtf(_html);
    }

    /// <summary>Reads the RTF as HTML.</summary>
    /// <returns>The length of the HTML.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int Read() => RtfDocumentConverter.ToHtml(_rtf).Length;

    /// <summary>Writes the HTML as RTF.</summary>
    /// <returns>The length of the RTF.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int Write() => RtfDocumentConverter.ToRtf(_html).Length;
}
