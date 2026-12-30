// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using Avalonia.Controls.Documents;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the BBCode block markup tests share.</summary>
internal static class BBCodeBlockMarkupFixtures
{
    /// <summary>Describes what a block draws.</summary>
    /// <param name="markup">The BBCode.</param>
    /// <returns>The description.</returns>
    internal static string Describe(string markup)
    {
        var output = new StringBuilder();
        var root = (Span)new BBCodeBlock { BBCode = markup }.Inlines![0];
        Append(output, root.Inlines);
        return output.ToString();
    }

    /// <summary>Describes some inlines.</summary>
    /// <param name="output">Receives the description.</param>
    /// <param name="inlines">The inlines.</param>
    internal static void Append(StringBuilder output, InlineCollection inlines)
    {
        foreach (var inline in inlines)
        {
            if (inline is Span span)
            {
                _ = output.Append('<').Append(DescribeStyle(span)).Append('>');
                Append(output, span.Inlines);
                _ = output.Append("</>");
            }
            else
            {
                _ = output.Append(inline is Run run ? run.Text : "\n");
            }
        }
    }

    /// <summary>Names the style that a span sets.</summary>
    /// <param name="span">The span.</param>
    /// <returns>The name.</returns>
    internal static string DescribeStyle(Span span)
    {
        if (span.IsSet(TextElement.FontSizeProperty))
        {
            return $"{span.FontSize}";
        }

        if (span.IsSet(TextElement.FontFamilyProperty))
        {
            return span.FontFamily.Name.StartsWith("Consolas", StringComparison.Ordinal) ? "monospace" : span.FontFamily.Name;
        }

        if (span.IsSet(Inline.TextDecorationsProperty))
        {
            return $"{span.TextDecorations![0].Location}".ToLowerInvariant();
        }

        return span.FontWeight == FontWeight.Bold ? "bold" : $"{span.FontStyle}".ToLowerInvariant();
    }
}
