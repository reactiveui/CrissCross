// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Xml;
using System.Xml.Linq;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Reads the XML of a package once, refusing more elements or deeper ones than are accepted before they are kept. A document type is
/// never read.
/// </summary>
internal static class DocxXmlReader
{
    /// <summary>The settings, which each reader copies what it needs from.</summary>
    private static readonly XmlReaderSettings Settings = new() { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };

    /// <summary>Reads XML and all of its white space.</summary>
    /// <param name="data">The XML.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The root element.</returns>
    /// <exception cref="InvalidDataException">The XML is damaged or over a limit.</exception>
    internal static XElement Read(byte[] data, ControlResourceLimits limits)
    {
        if (data.LongLength > limits.MaximumXmlPartBytes)
        {
            throw new InvalidDataException("A DOCX part is larger than the editor accepts.");
        }

        using var stream = new MemoryStream(data, false);
        using var reader = XmlReader.Create(stream, Settings);
        try
        {
            return ReadTree(reader, limits);
        }
        catch (XmlException exception)
        {
            throw new InvalidDataException("The DOCX package contains XML that cannot be read.", exception);
        }
    }

    /// <summary>Reads every node into a tree.</summary>
    /// <param name="reader">The reader, which can find damage when a node is read and when its value is.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The root element.</returns>
    private static XElement ReadTree(XmlReader reader, ControlResourceLimits limits)
    {
        // An element is added to its parent when it ends. Adding a node looks at every element above it, and there are none by then.
        var open = new List<XElement>();
        XElement? root = null;
        var elements = 0;
        var deepest = 0;
        while (reader.Read())
        {
            if (reader.NodeType == XmlNodeType.Element)
            {
                elements++;
                deepest = CheckShape(elements, reader.Depth, deepest, limits);
                open.Add(ReadElement(reader));
                root ??= open[0];
                if (!reader.IsEmptyElement)
                {
                    continue;
                }

                Close(open);
            }
            else if (reader.NodeType == XmlNodeType.EndElement)
            {
                // An element with an end tag and no content is written back with its end tag.
                open[^1].Add(string.Empty);
                Close(open);
            }
            else if (open.Count > 0)
            {
                open[^1].Add(ReadContent(reader));
            }
        }

        // The reader refuses XML that has no root element.
        return root!;
    }

    /// <summary>Refuses an element that is over a limit.</summary>
    /// <param name="elements">The number of elements, with this one.</param>
    /// <param name="depth">The number of elements around it.</param>
    /// <param name="deepest">The greatest depth so far.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The greatest depth.</returns>
    /// <exception cref="InvalidDataException">The element is over a limit, or deeper than the thread can walk.</exception>
    private static int CheckShape(int elements, int depth, int deepest, ControlResourceLimits limits)
    {
        if (elements > limits.MaximumXmlElements || depth >= limits.MaximumXmlNestingDepth)
        {
            throw new InvalidDataException("A DOCX part has more, or more deeply nested, elements than the editor accepts.");
        }

        if (depth <= deepest)
        {
            return deepest;
        }

        if (DepthGuard.IsStep(depth))
        {
            DepthGuard.Ensure(depth);
        }

        return depth;
    }

    /// <summary>Reads the name and attributes of an element.</summary>
    /// <param name="reader">The reader, which stays at the element.</param>
    /// <returns>The element without its content.</returns>
    private static XElement ReadElement(XmlReader reader)
    {
        var element = new XElement(XName.Get(reader.LocalName, reader.NamespaceURI));
        while (reader.MoveToNextAttribute())
        {
            // The declaration of the default namespace has a namespace of its own to the reader, and none in the tree.
            element.Add(new XAttribute(reader.Prefix.Length == 0 ? reader.LocalName : XName.Get(reader.LocalName, reader.NamespaceURI), reader.Value));
        }

        _ = reader.MoveToElement();
        return element;
    }

    /// <summary>Reads the text, comment or instruction inside an element.</summary>
    /// <param name="reader">The reader.</param>
    /// <returns>The text, which is joined to the text before it, or a node.</returns>
    private static object ReadContent(XmlReader reader) => reader.NodeType switch
    {
        XmlNodeType.CDATA => new XCData(reader.Value),
        XmlNodeType.Comment => new XComment(reader.Value),
        XmlNodeType.ProcessingInstruction => new XProcessingInstruction(reader.Name, reader.Value),
        _ => reader.Value,
    };

    /// <summary>Puts the innermost open element in its parent.</summary>
    /// <param name="open">The open elements, outermost first.</param>
    private static void Close(List<XElement> open)
    {
        var last = open.Count - 1;
        if (last > 0)
        {
            open[last - 1].Add(open[last]);
        }

        open.RemoveAt(last);
    }
}
