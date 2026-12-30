// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Writes a tree node by node, so that two trees can be compared and a test can name the tree it expects.</summary>
internal static class HtmlTreeText
{
    /// <summary>Writes a tree on one line: elements with what they hold in brackets, text in quotes and comments after a bang.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The description.</returns>
    internal static string Write(HtmlNode node)
    {
        var text = new StringBuilder();
        Append(node, text);
        return text.ToString();
    }

    /// <summary>Joins the names of some elements with commas.</summary>
    /// <param name="elements">The elements.</param>
    /// <returns>The names.</returns>
    internal static string Names(IEnumerable<HtmlNode> elements)
    {
        var text = new StringBuilder();
        foreach (var element in elements)
        {
            _ = text.Append(text.Length == 0 ? string.Empty : ",").Append(element.LocalName);
        }

        return text.ToString();
    }

    /// <summary>Appends one node. The trees of the tests are shallow.</summary>
    /// <param name="node">The node.</param>
    /// <param name="text">The destination.</param>
    private static void Append(HtmlNode node, StringBuilder text)
    {
        switch (node.Kind)
        {
            case HtmlNodeKind.Text:
            {
                _ = text.Append('"').Append(node.Data).Append('"');
                return;
            }

            case HtmlNodeKind.Comment:
            {
                _ = text.Append('!').Append(node.Data);
                return;
            }

            case HtmlNodeKind.DocumentType:
            {
                _ = text.Append("doctype ").Append(node.LocalName);
                return;
            }

            case HtmlNodeKind.Element:
            {
                var space = node.Namespace switch { HtmlNamespaceKind.Svg => "svg:", HtmlNamespaceKind.MathMl => "math:", _ => string.Empty };
                _ = text.Append(space).Append(node.LocalName);
                foreach (var attribute in node.Attributes)
                {
                    _ = text.Append(' ').Append(attribute.Name).Append('=').Append(attribute.Value);
                }

                break;
            }

            default:
            {
                // A document or a fragment is only what it holds.
                break;
            }
        }

        _ = text.Append('(');
        var separator = string.Empty;
        foreach (var child in (node.TemplateContent ?? node).ChildNodes)
        {
            _ = text.Append(separator);
            separator = ",";
            Append(child, text);
        }

        _ = text.Append(')');
    }
}
