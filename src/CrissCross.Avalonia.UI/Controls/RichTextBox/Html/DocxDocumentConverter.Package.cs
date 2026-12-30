// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Linq;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Keeps what is read once from a package, and keeps reading within its limits.</summary>
internal static partial class DocxDocumentConverter
{
    /// <summary>Refuses HTML that has grown past its limit.</summary>
    /// <param name="length">The number of characters.</param>
    /// <param name="parts">The package being read.</param>
    /// <exception cref="InvalidDataException">The document is over the limit.</exception>
    private static void CheckOutput(long length, Dictionary<string, byte[]> parts)
    {
        if (length <= LimitsOf(parts).MaximumDocumentCharacters)
        {
            return;
        }

        throw new InvalidDataException("The DOCX document expands beyond the size the editor accepts.");
    }

    /// <summary>Gets the limits that a package is read or written with.</summary>
    /// <param name="parts">The package.</param>
    /// <returns>The limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ControlResourceLimits LimitsOf(Dictionary<string, byte[]> parts) => ((DocxPackage)parts).Limits;

    /// <summary>Reads one XML part of a package, within its limits.</summary>
    /// <param name="data">The XML.</param>
    /// <param name="parts">The package.</param>
    /// <returns>The parsed XML.</returns>
    private static XDocument ReadXml(byte[] data, Dictionary<string, byte[]> parts)
    {
        CheckXmlShape(data, LimitsOf(parts));
        return ReadXml(data);
    }

    /// <summary>Refuses XML with more elements, or deeper ones, than are accepted, before any of it is kept in memory.</summary>
    /// <param name="data">The XML.</param>
    /// <param name="limits">The limits.</param>
    /// <exception cref="InvalidDataException">The XML is over a limit.</exception>
    private static void CheckXmlShape(byte[] data, ControlResourceLimits limits)
    {
        if (data.LongLength > limits.MaximumXmlPartBytes)
        {
            throw new InvalidDataException("A DOCX part is larger than the editor accepts.");
        }

        using var stream = new MemoryStream(data, false);
        using var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        var elements = 0;
        var deepest = 0;
        while (ReadNext(reader))
        {
            if (reader.NodeType != XmlNodeType.Element)
            {
                continue;
            }

            elements++;
            if (elements > limits.MaximumXmlElements || reader.Depth >= limits.MaximumXmlNestingDepth)
            {
                throw new InvalidDataException("A DOCX part has more, or more deeply nested, elements than the editor accepts.");
            }

            if (reader.Depth <= deepest)
            {
                continue;
            }

            deepest = reader.Depth;
            if (DepthGuard.IsStep(deepest))
            {
                DepthGuard.Ensure(deepest);
            }
        }
    }

    /// <summary>Reads the next node of XML that may be damaged.</summary>
    /// <param name="reader">The reader.</param>
    /// <returns><see langword="false"/> at the end.</returns>
    /// <exception cref="InvalidDataException">The XML is damaged or has a DTD.</exception>
    private static bool ReadNext(XmlReader reader)
    {
        try
        {
            return reader.Read();
        }
        catch (XmlException exception)
        {
            throw new InvalidDataException("The DOCX package contains XML that cannot be read.", exception);
        }
    }

    /// <summary>Indexes the children of one name by their identifiers.</summary>
    /// <param name="parent">The parent.</param>
    /// <param name="name">The child element name.</param>
    /// <param name="attribute">The identifier attribute.</param>
    /// <returns>The first child for each identifier.</returns>
    private static Dictionary<string, XElement> IndexChildren(XElement parent, XName name, string attribute)
    {
        Dictionary<string, XElement> index = [with(StringComparer.Ordinal)];
        foreach (var child in parent.Elements(name))
        {
            if (Value(child, attribute) is { } identifier)
            {
                _ = index.TryAdd(identifier, child);
            }
        }

        return index;
    }

    /// <summary>The named styles of a package, with the limits they are read within.</summary>
    /// <param name="limits">The limits of this operation.</param>
    private sealed class DocxStyles(ControlResourceLimits limits) : Dictionary<string, XElement>(StringComparer.Ordinal)
    {
        /// <summary>Gets the limits of this operation.</summary>
        internal ControlResourceLimits Limits => limits;
    }

    /// <summary>The parts of a package, with what has been read from them.</summary>
    private sealed class DocxPackage : Dictionary<string, byte[]>
    {
        /// <summary>The parsed root of each part that was asked for.</summary>
        private readonly Dictionary<string, XElement?> _roots = [with(StringComparer.Ordinal)];

        /// <summary>The first element of each name with each value of its identifier, for each parent.</summary>
        private readonly Dictionary<DocxChildKey, Dictionary<string, XElement>> _identified = [];

        /// <summary>The logical revision identifier for each native one.</summary>
        private Dictionary<string, string>? _revisionIdentities;

        /// <summary>Initializes a new instance of the <see cref="DocxPackage"/> class.</summary>
        /// <param name="limits">The limits of this operation.</param>
        internal DocxPackage(ControlResourceLimits limits)
            : base(StringComparer.Ordinal) => Limits = limits;

        /// <summary>Gets the limits of this operation.</summary>
        internal ControlResourceLimits Limits { get; }

        /// <summary>Gets or sets the number of drawings that have been read as pictures.</summary>
        internal int Drawings { get; set; }

        /// <summary>Gets the address of each picture part that has been encoded.</summary>
        internal Dictionary<string, string> ImageSources { get; } = [with(StringComparer.Ordinal)];

        /// <summary>Gets the ranges of each story.</summary>
        internal Dictionary<XElement, AnnotationStory> Stories { get; } = [];

        /// <summary>Gets the logical revision identifier for each native one, indexing them the first time.</summary>
        /// <returns>The identities.</returns>
        internal Dictionary<string, string> GetRevisionIdentities() => _revisionIdentities ??= ReadRevisionIdentities(Root(RevisionIdentifiersPart)!);

        /// <summary>Gets the root of a part, parsing it the first time.</summary>
        /// <param name="path">The part.</param>
        /// <returns>The root, or <see langword="null"/> when the package has no such part.</returns>
        internal XElement? Root(string path)
        {
            ref var root = ref CollectionsMarshal.GetValueRefOrAddDefault(_roots, path, out var isKnown);
            if (!isKnown)
            {
                root = TryGetValue(path, out var bytes) ? ReadXml(bytes, this).Root : null;
            }

            return root;
        }

        /// <summary>Finds a child element by its identifier, indexing the children the first time.</summary>
        /// <param name="parent">The parent.</param>
        /// <param name="name">The child element name.</param>
        /// <param name="attribute">The identifier attribute.</param>
        /// <param name="value">The identifier.</param>
        /// <returns>The first such child, or <see langword="null"/>.</returns>
        internal XElement? Find(XElement? parent, XName name, string attribute, string? value)
        {
            if (parent is null || value is null)
            {
                return null;
            }

            ref var index = ref CollectionsMarshal.GetValueRefOrAddDefault(_identified, new(parent, name), out _);
            index ??= IndexChildren(parent, name, attribute);
            return index.GetValueOrDefault(value);
        }
    }
}
