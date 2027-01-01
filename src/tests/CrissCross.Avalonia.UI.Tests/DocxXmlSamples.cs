// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using CsCheck;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Makes well formed XML with every kind of node that a package part can have.</summary>
internal static class DocxXmlSamples
{
    /// <summary>The most pieces of one document.</summary>
    private const int Most = 24;

    /// <summary>The pieces that open an element, each with the name that closes it after the bar.</summary>
    private static readonly string[] Openings =
    [
        "<w:p>|w:p", "<w:r w:val=\"1\" id='a&amp;b'>|w:r", "<plain xmlns=\"urn:other\" a=\"1\">|plain", "<x:deep xmlns:x='urn:x' x:a='&#10;'>|x:deep",
    ];

    /// <summary>The pieces that are complete on their own.</summary>
    private static readonly string[] Contents =
    [
        "text", " ", "\n  ", "&lt;&#x1F600;", "<![CDATA[<raw>]]>", "<!--note-->", "<?target data?>", "<w:b/>", "<w:t></w:t>", "<w:t xml:space=\"preserve\"> a </w:t>",
    ];

    /// <summary>Gets well formed documents.</summary>
    internal static Gen<string> Documents { get; } = Gen.Int[-1, Openings.Length + Contents.Length - 1].Array[0, Most].Select(Write);

    /// <summary>Writes a document.</summary>
    /// <param name="pieces">The numbers of the pieces. A negative number closes an element.</param>
    /// <returns>The XML.</returns>
    private static string Write(int[] pieces)
    {
        var xml = new StringBuilder("<?xml version=\"1.0\" encoding=\"utf-8\"?><!--before--><w:document xmlns:w=\"urn:w\">");
        var open = new Stack<string>();
        foreach (var piece in pieces)
        {
            if (piece < 0)
            {
                _ = open.TryPop(out var name) ? xml.Append("</").Append(name).Append('>') : xml;
            }
            else if (piece < Openings.Length)
            {
                var parts = Openings[piece].Split('|');
                _ = xml.Append(parts[0]);
                open.Push(parts[1]);
            }
            else
            {
                _ = xml.Append(Contents[piece - Openings.Length]);
            }
        }

        foreach (var name in open)
        {
            _ = xml.Append("</").Append(name).Append('>');
        }

        return xml.Append("</w:document>\n<!--after-->").ToString();
    }
}
