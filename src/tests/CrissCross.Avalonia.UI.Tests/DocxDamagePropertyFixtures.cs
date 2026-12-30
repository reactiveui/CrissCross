// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.IO.Compression;
using System.Xml.Linq;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the docx damage tests share.</summary>
internal static class DocxDamagePropertyFixtures
{
    /// <summary>The number of damaged documents to open.</summary>
    internal const int Iterations = 300;

    /// <summary>The most changes in one document.</summary>
    internal const int MostChanges = 4;

    /// <summary>A number that is larger than any list of nodes.</summary>
    internal const int AnyNode = 100_000;

    /// <summary>The ways to damage a part.</summary>
    internal enum DamageKind
    {
        /// <summary>Sets the value of an attribute.</summary>
        SetAttribute = 0,

        /// <summary>Removes an attribute.</summary>
        RemoveAttribute = 1,

        /// <summary>Removes an element.</summary>
        RemoveElement = 2,

        /// <summary>Puts a copy of an element after it.</summary>
        RepeatElement = 3,

        /// <summary>Moves an element into the element before it.</summary>
        NestElement = 4,

        /// <summary>Sets the text of an element.</summary>
        SetText = 5,

        /// <summary>Cuts the end off a part.</summary>
        CutPart = 6,

        /// <summary>Removes a part.</summary>
        RemovePart = 7,
    }

    /// <summary>Opens a document and saves it again. Any exception that does not refuse the document escapes.</summary>
    /// <param name="package">The document.</param>
    internal static void OpenOrRefuse(byte[] package)
    {
        string html;
        try
        {
            html = DocxDocumentConverter.ToHtml(package);
        }
        catch (Exception error) when (error is InvalidDataException or NotSupportedException)
        {
            return;
        }

        try
        {
            _ = DocxDocumentConverter.ToDocx(html);
        }
        catch (Exception error) when (error is InvalidDataException or NotSupportedException or FormatException)
        {
            // The document can be read and edited, but not written as a Word document.
        }
    }

    /// <summary>Reads the sample that was saved by Word.</summary>
    /// <returns>The document.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static Task<byte[]> ReadSampleAsync() => File.ReadAllBytesAsync(Path.Combine(AppContext.BaseDirectory, "Fixtures", "WordNativeSample.docx"));

    /// <summary>Reads the parts of a document.</summary>
    /// <param name="package">The document.</param>
    /// <returns>The names and bytes of the parts.</returns>
    internal static async Task<List<Drawn<string, byte[]>>> ReadPartsAsync(byte[] package)
    {
        var parts = new List<Drawn<string, byte[]>>();
        await using var zip = new ZipArchive(new MemoryStream(package), ZipArchiveMode.Read);
        foreach (var entry in zip.Entries)
        {
            await using var source = await entry.OpenAsync();
            await using var data = new MemoryStream();
            await source.CopyToAsync(data);
            parts.Add(Drawn.Of(entry.FullName, data.ToArray()));
        }

        return parts;
    }

    /// <summary>Writes a document with damaged parts.</summary>
    /// <param name="parts">The parts of the document.</param>
    /// <param name="changes">The damage.</param>
    /// <returns>The document.</returns>
    internal static byte[] WriteParts(List<Drawn<string, byte[]>> parts, Change[] changes)
    {
        using var stream = new MemoryStream();
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            for (var index = 0; index < parts.Count; index++)
            {
                if (Damage(parts[index].Second, Array.FindAll(changes, change => change.Part == index)) is not { } data)
                {
                    continue;
                }

                using var entry = zip.CreateEntry(parts[index].First, CompressionLevel.NoCompression).Open();
                entry.Write(data);
            }
        }

        return stream.ToArray();
    }

    /// <summary>Damages one part.</summary>
    /// <param name="data">The part.</param>
    /// <param name="changes">The damage.</param>
    /// <returns>The damaged part, or <see langword="null"/> when it is removed.</returns>
    internal static byte[]? Damage(byte[] data, Change[] changes)
    {
        if (changes.Length == 0)
        {
            return data;
        }

        if (Array.Exists(changes, static change => change.Kind == DamageKind.RemovePart))
        {
            return null;
        }

        using var source = new MemoryStream(data);
        var document = XDocument.Load(source);
        foreach (var change in changes)
        {
            List<XElement> elements = [.. document.Descendants()];
            DamageElement(elements[change.Node % elements.Count], elements, change);
        }

        using var result = new MemoryStream();
        document.Save(result);
        var cut = Array.Find(changes, static change => change.Kind == DamageKind.CutPart);
        return cut is null ? result.ToArray() : result.ToArray()[..(cut.Node % (int)result.Length)];
    }

    /// <summary>Damages one element.</summary>
    /// <param name="element">The element.</param>
    /// <param name="elements">Every element in the part.</param>
    /// <param name="change">The damage.</param>
    internal static void DamageElement(XElement element, List<XElement> elements, Change change)
    {
        switch (change.Kind)
        {
            case DamageKind.SetAttribute or DamageKind.RemoveAttribute:
            {
                DamageAttribute(elements, change);
                break;
            }

            case DamageKind.SetText:
            {
                element.Value = change.Value;
                break;
            }

            case DamageKind.RepeatElement when element.Parent is not null:
            {
                element.AddAfterSelf(new XElement(element));
                break;
            }

            case DamageKind.RemoveElement when element.Parent is not null:
            {
                element.Remove();
                break;
            }

            case DamageKind.NestElement when element.PreviousNode is XElement previous:
            {
                element.Remove();
                previous.Add(element);
                break;
            }

            default:
            {
                // The other kinds change the whole part, or need a neighbor that this element does not have.
                break;
            }
        }
    }

    /// <summary>Sets or removes one attribute. It is picked from every attribute, because most elements have none.</summary>
    /// <param name="elements">Every element in the part.</param>
    /// <param name="change">The damage.</param>
    internal static void DamageAttribute(List<XElement> elements, Change change)
    {
        List<XAttribute> attributes = [];
        foreach (var element in elements)
        {
            foreach (var attribute in element.Attributes())
            {
                // A document with another value of xml:space cannot be written.
                if (!attribute.IsNamespaceDeclaration && attribute.Name.Namespace != XNamespace.Xml)
                {
                    attributes.Add(attribute);
                }
            }
        }

        if (attributes.Count == 0)
        {
            return;
        }

        // Setting an attribute to null removes it.
        var damaged = attributes[change.Node % attributes.Count];
        damaged.Parent!.SetAttributeValue(damaged.Name, change.Kind == DamageKind.SetAttribute ? change.Value : null);
    }

    /// <summary>One change to a part.</summary>
    /// <param name="Part">The position of the part.</param>
    /// <param name="Node">A number that picks the element, the attribute or the length.</param>
    /// <param name="Kind">The kind of damage.</param>
    /// <param name="Value">The new value.</param>
    internal sealed record Change(int Part, int Node, DamageKind Kind, string Value);
}
