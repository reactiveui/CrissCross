// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using System.Xml.Linq;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Reads and writes WordprocessingML packages without Office or reflection.</summary>
internal static partial class DocxDocumentConverter
{
    /// <summary>The bounded ZIP expansion buffer size.</summary>
    private const int PackageCopyBufferBytes = 81_920;

    /// <summary>The default page width in twips.</summary>
    private const int DefaultPageWidthTwips = 12_240;

    /// <summary>The default page height in twips.</summary>
    private const int DefaultPageHeightTwips = 15_840;

    /// <summary>The default page margin in twips.</summary>
    private const int DefaultPageMarginTwips = 1_440;

    /// <summary>The relationship type attribute in the package protocol.</summary>
    private const string RelationshipTypeAttribute = "Type";

    /// <summary>The WordprocessingML namespace.</summary>
    private static readonly XNamespace Word = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

    /// <summary>The Office relationship namespace.</summary>
    private static readonly XNamespace Office = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

    /// <summary>The package relationship namespace.</summary>
    private static readonly XNamespace Relationships = "http://schemas.openxmlformats.org/package/2006/relationships";

    /// <summary>The content types namespace.</summary>
    private static readonly XNamespace ContentTypes = "http://schemas.openxmlformats.org/package/2006/content-types";

    /// <summary>The DrawingML namespace.</summary>
    private static readonly XNamespace Drawing = "http://schemas.openxmlformats.org/drawingml/2006/main";

    /// <summary>The Word drawing namespace.</summary>
    private static readonly XNamespace WordDrawing = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing";

    /// <summary>The picture namespace.</summary>
    private static readonly XNamespace Picture = "http://schemas.openxmlformats.org/drawingml/2006/picture";

    /// <summary>
    /// The limits of the XML that attributes of the document carry. The document holds it already, so only the stack needed to walk it
    /// is checked.
    /// </summary>
    private static readonly ControlResourceLimits EmbeddedXmlLimits =
        new() { MaximumXmlPartBytes = long.MaxValue, MaximumXmlElements = int.MaxValue, MaximumXmlNestingDepth = int.MaxValue };

    /// <summary>Reads a DOCX stream with the default limits.</summary>
    /// <param name="source">The caller-owned DOCX stream.</param>
    /// <returns>The editable HTML document.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string ToHtml(Stream source) => ToHtml(source, ControlResourceLimits.Default);

    /// <summary>Reads a DOCX stream with a bound before allocating its complete package.</summary>
    /// <param name="source">The caller-owned DOCX stream.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The editable HTML document.</returns>
    /// <exception cref="InvalidDataException">The document is over a limit or damaged.</exception>
    internal static string ToHtml(Stream source, ControlResourceLimits limits)
    {
        ArgumentExceptionHelper.ThrowIfNull(source);
        using var package = new MemoryStream();
        var buffer = new byte[PackageCopyBufferBytes];
        var read = source.Read(buffer);
        while (read != 0)
        {
            if (package.Length + read > limits.MaximumPackageBytes)
            {
                throw new InvalidDataException("The DOCX package exceeds the import limit.");
            }

            package.Write(buffer.AsSpan(0, read));
            read = source.Read(buffer);
        }

        return ToHtml(package.ToArray(), limits);
    }

    /// <summary>Imports a package with the default limits.</summary>
    /// <param name="data">The DOCX ZIP package.</param>
    /// <returns>Editable HTML containing package metadata.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string ToHtml(byte[] data) => ToHtml(data, ControlResourceLimits.Default);

    /// <summary>Imports the main story and preserves untouched auxiliary parts.</summary>
    /// <param name="data">The DOCX ZIP package.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>Editable HTML containing package metadata.</returns>
    /// <exception cref="InvalidDataException">The document is over a limit, damaged or has no body.</exception>
    internal static string ToHtml(byte[] data, ControlResourceLimits limits)
    {
        ArgumentExceptionHelper.ThrowIfNull(data);
        var parts = ReadPackage(data, limits);
        var path = MainPart(parts);
        var document = ReadXml(parts[path], parts);
        var body = document.Root!.Element(Word + "body") ?? throw new InvalidDataException("The DOCX document has no WordprocessingML body.");
        var rels = ReadRelationships(parts, path);
        var styles = ReadStyleDefinitions(parts, path, rels);
        var output = new StringBuilder();
        ReadSections(body, output, parts, path, rels, styles);
        ReadDocumentNotes(output, parts, path, rels, styles);
        CheckOutput(output.Length, parts);

        _ = output.Append("<template data-docx-package=\"").Append(Convert.ToBase64String(data)).Append("\"></template>");
        return output.ToString();
    }

    /// <summary>Exports editable HTML with the default limits.</summary>
    /// <param name="html">The HTML fragment.</param>
    /// <returns>The DOCX ZIP package.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static byte[] ToDocx(string html) => ToDocx(html, ControlResourceLimits.Default);

    /// <summary>Exports editable HTML as an Office Open XML Word document.</summary>
    /// <param name="html">The HTML fragment.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The DOCX ZIP package.</returns>
    /// <exception cref="InvalidDataException">The document is over a limit or cannot be written.</exception>
    internal static byte[] ToDocx(string html, ControlResourceLimits limits)
    {
        ArgumentExceptionHelper.ThrowIfNull(html);

        // A parser puts a template that starts the markup in the head, so the markup is read as a body.
        var source = HtmlDocumentNormalizer.ParseBody(html, limits);
        var metadata = source.Owner!.FindFirst(new HtmlMatch("template", "data-docx-package"))?.GetAttribute("data-docx-package");
        var parts = metadata is null ? new DocxPackage(limits) : ReadPackage(Convert.FromBase64String(metadata), limits);
        var path = parts.Count == 0 ? "word/document.xml" : MainPart(parts);
        var writer = new PackageWriter(parts, path);
        writer.PrepareAnnotations(source);
        var body = new XElement(Word + "body");
        writer.WriteBlocks(source, body);

        if (body.FirstNode is null)
        {
            body.Add(new XElement(Word + "p"));
        }

        writer.Complete();

        FinalizeBodySections(body);
        var root = parts.TryGetValue(path, out var original)
            ? ReadXml(original, parts).Root!
            : new XElement(Word + "document", new XAttribute(XNamespace.Xmlns + "w", Word), new XAttribute(XNamespace.Xmlns + "r", Office));
        root.ReplaceNodes(body);
        parts[path] = XmlBytes(root);
        using var stream = new MemoryStream();
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, true))
        {
            foreach (var part in parts)
            {
                using var destination = zip.CreateEntry(part.Key, CompressionLevel.Optimal).Open();
                destination.Write(part.Value);
            }
        }

        return stream.ToArray();
    }

    /// <summary>Enforces actual ZIP expansion limits rather than trusting declared entry sizes.</summary>
    /// <param name="source">The compressed entry stream.</param>
    /// <param name="destination">The expanded entry destination.</param>
    /// <param name="expectedLength">The declared uncompressed size.</param>
    /// <exception cref="InvalidDataException">The entry is not as long as it declares.</exception>
    internal static void CopyPackagePart(Stream source, MemoryStream destination, long expectedLength)
    {
        var buffer = new byte[PackageCopyBufferBytes];
        var read = source.Read(buffer);
        while (read != 0)
        {
            if (destination.Length + read > expectedLength)
            {
                throw new InvalidDataException("The DOCX entry expands beyond its declared or allowed size.");
            }

            destination.Write(buffer.AsSpan(0, read));
            read = source.Read(buffer);
        }

        if (destination.Length == expectedLength)
        {
            return;
        }

        throw new InvalidDataException("The DOCX entry length does not match its package metadata.");
    }

    /// <summary>Places the final section properties at the end of the story.</summary>
    /// <param name="body">The exported story.</param>
    private static void FinalizeBodySections(XElement body)
    {
        XElement? last = null;
        foreach (var section in body.Elements(Word + "sectPr"))
        {
            last?.ReplaceWith(new XElement(Word + "p", new XElement(Word + "pPr", new XElement(last))));

            last = section;
        }

        last?.Remove();
        body.Add(last ?? CreateDefaultSection());
    }

    /// <summary>Creates default letter-size page geometry.</summary>
    /// <returns>The section properties.</returns>
    private static XElement CreateDefaultSection() => new(
        Word + "sectPr",
        new XElement(Word + "pgSz", new XAttribute(Word + "w", DefaultPageWidthTwips), new XAttribute(Word + "h", DefaultPageHeightTwips)),
        new XElement(
            Word + "pgMar",
            new XAttribute(Word + "top", DefaultPageMarginTwips),
            new XAttribute(Word + "bottom", DefaultPageMarginTwips),
            new XAttribute(Word + "left", DefaultPageMarginTwips),
            new XAttribute(Word + "right", DefaultPageMarginTwips)));

    /// <summary>Reads a bounded package, rejecting duplicate and unsafe part names.</summary>
    /// <param name="data">The package bytes.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The uncompressed parts.</returns>
    /// <exception cref="InvalidDataException">The package is over a limit or damaged.</exception>
    private static DocxPackage ReadPackage(byte[] data, ControlResourceLimits limits)
    {
        if (data.LongLength > limits.MaximumPackageBytes)
        {
            throw new InvalidDataException("The DOCX package exceeds the import limit.");
        }

        using var stream = new MemoryStream(data, false);
        using var zip = new ZipArchive(stream, ZipArchiveMode.Read);
        var parts = new DocxPackage(limits);
        long total = 0;
        foreach (var entry in zip.Entries)
        {
            if (entry.FullName.EndsWith('/'))
            {
                continue;
            }

            // The total never passes the limit, so the subtraction cannot overflow, whatever length an entry declares.
            if (entry.Length > limits.MaximumPackageBytes - total || IsUnsafePartName(entry.FullName) || parts.ContainsKey(entry.FullName))
            {
                throw new InvalidDataException("The DOCX package contains duplicate, unsafe, or oversized parts.");
            }

            total += entry.Length;
            using var source = entry.Open();
            using var destination = new MemoryStream();
            CopyPackagePart(source, destination, entry.Length);
            parts.Add(entry.FullName, destination.ToArray());
        }

        if (!parts.ContainsKey("[Content_Types].xml"))
        {
            throw new InvalidDataException("The DOCX package is missing its content types.");
        }

        ValidatePackage(parts);

        return parts;
    }

    /// <summary>Checks for absolute paths and traversal segments.</summary>
    /// <param name="name">The ZIP entry name.</param>
    /// <returns>Whether the entry name is unsafe.</returns>
    private static bool IsUnsafePartName(string name)
    {
        if (name.StartsWith('/') || name.Contains('\\'))
        {
            return true;
        }

        foreach (var segment in name.Split('/'))
        {
            if (segment is "." or "..")
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Rejects active Office content and external resources without accessing them.</summary>
    /// <param name="parts">The package entries.</param>
    /// <exception cref="InvalidDataException">Thrown when <c>types.Root?.Name != ContentTypes + "Types"</c>.</exception>
    /// <exception cref="NotSupportedException">Thrown when <c>IsActiveContentType(mime)</c>.</exception>
    private static void ValidatePackage(Dictionary<string, byte[]> parts)
    {
        var types = ReadXml(parts["[Content_Types].xml"], parts);
        if (types.Root!.Name != ContentTypes + "Types")
        {
            throw new InvalidDataException("The package content types namespace is invalid.");
        }

        foreach (var type in types.Root.Elements())
        {
            var mime = ((string?)type.Attribute("ContentType") ?? string.Empty).ToLowerInvariant();
            if (IsActiveContentType(mime))
            {
                throw new NotSupportedException("Macro, ActiveX, and embedded OLE content are not supported by the DOCX editor.");
            }
        }

        foreach (var part in parts)
        {
            if (!part.Key.EndsWith(".rels", StringComparison.Ordinal))
            {
                continue;
            }

            ValidateRelationships(part.Value, parts);
        }
    }

    /// <summary>Checks content types for active Office payloads.</summary>
    /// <param name="mime">The lowercase content type.</param>
    /// <returns>Whether the payload is active.</returns>
    private static bool IsActiveContentType(string mime) =>
        mime.Contains("macroenabled", StringComparison.Ordinal) || mime.Contains("vbaproject", StringComparison.Ordinal)
        || mime.Contains("activex", StringComparison.Ordinal) || mime.Contains("oleobject", StringComparison.Ordinal);

    /// <summary>Validates all relationships in one package part.</summary>
    /// <param name="bytes">The relationships XML.</param>
    /// <param name="parts">The package.</param>
    /// <exception cref="InvalidDataException">Thrown when <c>relationships.Root?.Name != Relationships + "Relationships"</c>.</exception>
    /// <exception cref="NotSupportedException">Thrown when <c>IsActiveRelationship(type)</c>.</exception>
    private static void ValidateRelationships(byte[] bytes, Dictionary<string, byte[]> parts)
    {
        var relationships = ReadXml(bytes, parts);
        if (relationships.Root!.Name != Relationships + "Relationships")
        {
            throw new InvalidDataException("The package relationships namespace is invalid.");
        }

        foreach (var relationship in relationships.Root.Elements())
        {
            var type = (string?)relationship.Attribute(RelationshipTypeAttribute) ?? string.Empty;
            if (IsActiveRelationship(type))
            {
                throw new NotSupportedException("Active embedded content and attached templates are not supported by the DOCX editor.");
            }

            if ((string?)relationship.Attribute("TargetMode") == "External" && !type.EndsWith("/hyperlink", StringComparison.Ordinal))
            {
                throw new NotSupportedException("External DOCX resources are not imported; embed images and document resources first.");
            }
        }
    }

    /// <summary>Checks relationship types for active embedded content.</summary>
    /// <param name="type">The relationship type.</param>
    /// <returns>Whether the relationship imports active content.</returns>
    private static bool IsActiveRelationship(string type) =>
        type.EndsWith("/oleObject", StringComparison.Ordinal) || type.EndsWith("/package", StringComparison.Ordinal)
        || type.EndsWith("/control", StringComparison.Ordinal) || type.EndsWith("/attachedTemplate", StringComparison.Ordinal)
        || type.EndsWith("/aFChunk", StringComparison.Ordinal);

    /// <summary>Loads XML whose shape has been checked, with DTD processing disabled.</summary>
    /// <param name="data">The XML bytes.</param>
    /// <returns>The parsed XML.</returns>
    private static XDocument ReadXml(byte[] data)
    {
        // Both callers have already read the whole of the XML while checking its shape, which is where bad XML is refused.
        using var stream = new MemoryStream(data, false);
        using var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        return XDocument.Load(reader, LoadOptions.PreserveWhitespace);
    }

    /// <summary>Encodes XML as UTF-8.</summary>
    /// <param name="element">The XML root.</param>
    /// <returns>The XML bytes.</returns>
    private static byte[] XmlBytes(XElement element)
    {
        OrderWordProperties(element);
        return Encoding.UTF8.GetBytes(new XDocument(new XDeclaration("1.0", "utf-8", "yes"), element).ToString(SaveOptions.DisableFormatting));
    }

    /// <summary>Locates the main story through the package root relationships.</summary>
    /// <param name="parts">The package parts.</param>
    /// <returns>The main document path.</returns>
    /// <exception cref="InvalidDataException">Thrown when <c>main?.External != false</c>.</exception>
    private static string MainPart(Dictionary<string, byte[]> parts)
    {
        var rels = ReadRelationships(parts, string.Empty);
        PackageRelationship? main = null;
        foreach (var relation in rels.Values)
        {
            if (!relation.Type.EndsWith("/officeDocument", StringComparison.Ordinal))
            {
                continue;
            }

            main = relation;
            break;
        }

        if (main?.External != false)
        {
            throw new InvalidDataException("The package has no internal Office document relationship.");
        }

        var path = ResolvePart(string.Empty, main.Value.Target);
        if (!parts.ContainsKey(path))
        {
            throw new InvalidDataException("The main DOCX document part is missing.");
        }

        return path;
    }

    /// <summary>Resolves a package-relative relationship without file system access.</summary>
    /// <param name="source">The owning part path.</param>
    /// <param name="target">The relationship target.</param>
    /// <returns>The normalized package part path.</returns>
    /// <exception cref="InvalidDataException">The target is not an address, or it points outside the package.</exception>
    private static string ResolvePart(string source, string target)
    {
        var baseUri = new Uri($"https://package.invalid/{source}", UriKind.Absolute);
        if (!Uri.TryCreate(baseUri, target, out var resolved) || resolved.Host != "package.invalid" || resolved.Query.Length != 0 || resolved.Fragment.Length != 0)
        {
            throw new InvalidDataException("An internal DOCX relationship points outside the package.");
        }

        return Uri.UnescapeDataString(resolved.AbsolutePath.TrimStart('/'));
    }

    /// <summary>Gets a part's relationships path.</summary>
    /// <param name="path">The owning part.</param>
    /// <returns>The relationships part.</returns>
    private static string RelationshipPath(string path)
    {
        var slash = path.LastIndexOf('/');
        return path.Length == 0 ? "_rels/.rels" : $"{path[..(slash + 1)]}_rels/{path[(slash + 1)..]}.rels";
    }

    /// <summary>Reads relationships keyed by identifier.</summary>
    /// <param name="parts">The package.</param>
    /// <param name="path">The owning part.</param>
    /// <returns>The relationship lookup.</returns>
    /// <exception cref="InvalidDataException">A relationship has no identifier, or shares one.</exception>
    private static Dictionary<string, PackageRelationship> ReadRelationships(Dictionary<string, byte[]> parts, string path)
    {
        var result = new Dictionary<string, PackageRelationship>(StringComparer.Ordinal);
        if (parts.TryGetValue(RelationshipPath(path), out var bytes))
        {
            foreach (var element in ReadXml(bytes, parts).Root!.Elements(Relationships + "Relationship"))
            {
                var id = (string?)element.Attribute("Id") ?? throw new InvalidDataException("A DOCX relationship has no identifier.");
                var relationship = new PackageRelationship(
                    (string?)element.Attribute(RelationshipTypeAttribute) ?? string.Empty,
                    (string?)element.Attribute("Target") ?? string.Empty,
                    (string?)element.Attribute("TargetMode") == "External");
                if (!result.TryAdd(id, relationship))
                {
                    throw new InvalidDataException("Two DOCX relationships have the same identifier.");
                }
            }
        }

        return result;
    }

    /// <summary>Gets a Word attribute value.</summary>
    /// <param name="element">The source element.</param>
    /// <param name="name">The attribute name.</param>
    /// <returns>The attribute value.</returns>
    private static string? Value(XElement? element, string name = "val") => (string?)element?.Attribute(Word + name);

    /// <summary>Serializes original XML into an inert HTML attribute.</summary>
    /// <param name="element">The original XML.</param>
    /// <returns>The encoded XML.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string EncodeXml(XElement element) => Convert.ToBase64String(Encoding.UTF8.GetBytes(element.ToString(SaveOptions.DisableFormatting)));

    /// <summary>Decodes preserved XML with the same import limits.</summary>
    /// <param name="encoded">The encoded XML.</param>
    /// <returns>The preserved element.</returns>
    /// <exception cref="FormatException">The text is not base64.</exception>
    /// <exception cref="InvalidDataException">The XML is damaged or over a limit.</exception>
    private static XElement DecodeXml(string encoded)
    {
        var data = Convert.FromBase64String(encoded);
        CheckXmlShape(data, EmbeddedXmlLimits);
        return ReadXml(data).Root!;
    }

    /// <summary>Represents one package relationship.</summary>
    /// <param name="Type">The relationship type.</param>
    /// <param name="Target">The target part or URI.</param>
    /// <param name="External">Whether the target is external.</param>
    private readonly record struct PackageRelationship(string Type, string Target, bool External);
}
