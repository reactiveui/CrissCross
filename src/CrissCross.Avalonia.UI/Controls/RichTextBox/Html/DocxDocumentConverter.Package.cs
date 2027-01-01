// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Linq;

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
    /// <returns>The root element.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static XElement ReadXml(byte[] data, Dictionary<string, byte[]> parts) => DocxXmlReader.Read(data, LimitsOf(parts));

    /// <summary>Encodes XML as UTF-8, with its Word properties in the order of their schema.</summary>
    /// <param name="element">The XML root.</param>
    /// <param name="parts">The package.</param>
    /// <returns>The XML bytes.</returns>
    private static byte[] XmlBytes(XElement element, Dictionary<string, byte[]> parts)
    {
        OrderWordProperties(element);
        return ((DocxPackage)parts).Xml.Write(element).ToArray();
    }

    /// <summary>Decodes preserved XML with the same import limits.</summary>
    /// <param name="encoded">The encoded XML.</param>
    /// <returns>The preserved element.</returns>
    /// <exception cref="FormatException">The text is not base64.</exception>
    /// <exception cref="InvalidDataException">The XML is damaged or over a limit.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static XElement DecodeXml(string encoded) => DocxXmlReader.Read(Convert.FromBase64String(encoded), EmbeddedXmlLimits);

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

        /// <summary>Gets the CSS of each paragraph style that has been used, with the defaults of the document before it.</summary>
        internal Dictionary<string, string> ParagraphCss { get; } = [with(StringComparer.Ordinal)];

        /// <summary>Gets the CSS of each run style that has been used.</summary>
        internal Dictionary<string, string> RunCss { get; } = [with(StringComparer.Ordinal)];
    }

    /// <summary>The parts of a package, with what has been read from them.</summary>
    private sealed class DocxPackage : Dictionary<string, byte[]>, IDisposable
    {
        /// <summary>The parsed root of each part that was asked for.</summary>
        private readonly Dictionary<string, XElement?> _roots = [with(StringComparer.Ordinal)];

        /// <summary>The first element of each name with each value of its identifier, for each parent.</summary>
        private readonly Dictionary<DocxChildKey, Dictionary<string, XElement>> _identified = [];

        /// <summary>The preserved properties that have been decoded. Many elements of a document have the same ones.</summary>
        private readonly Dictionary<string, XElement> _properties = [with(StringComparer.Ordinal)];

        /// <summary>The logical revision identifier for each native one.</summary>
        private Dictionary<string, string>? _revisionIdentities;

        /// <summary>The writer, made when the first element is written.</summary>
        private DocxXmlWriter? _xml;

        /// <summary>Initializes a new instance of the <see cref="DocxPackage"/> class.</summary>
        /// <param name="limits">The limits of this operation.</param>
        internal DocxPackage(ControlResourceLimits limits)
            : base(StringComparer.Ordinal) => Limits = limits;

        /// <summary>Gets the limits of this operation.</summary>
        internal ControlResourceLimits Limits { get; }

        /// <summary>Gets the writer that every element of the conversion is written with.</summary>
        internal DocxXmlWriter Xml => _xml ??= new();

        /// <summary>Gets a buffer for the CSS of one element, which is written out before the next element is read.</summary>
        internal StringBuilder Css { get; } = new();

        /// <summary>Gets or sets the number of drawings that have been read as pictures.</summary>
        internal int Drawings { get; set; }

        /// <summary>Gets the address of each picture part that has been encoded.</summary>
        internal Dictionary<string, string> ImageSources { get; } = [with(StringComparer.Ordinal)];

        /// <summary>Gets the ranges of each story.</summary>
        internal Dictionary<XElement, AnnotationStory> Stories { get; } = [];

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => _xml?.Dispose();

        /// <summary>Gets preserved properties, decoding them the first time.</summary>
        /// <param name="encoded">The encoded XML.</param>
        /// <returns>The properties, which are shared and must be copied before they are changed or put in a document.</returns>
        /// <exception cref="FormatException">The text is not base64.</exception>
        /// <exception cref="InvalidDataException">The XML is damaged or over a limit.</exception>
        internal XElement GetProperties(string encoded)
        {
            ref var properties = ref CollectionsMarshal.GetValueRefOrAddDefault(_properties, encoded, out _);
            return properties ??= DecodeXml(encoded);
        }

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
                root = TryGetValue(path, out var bytes) ? ReadXml(bytes, this) : null;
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
