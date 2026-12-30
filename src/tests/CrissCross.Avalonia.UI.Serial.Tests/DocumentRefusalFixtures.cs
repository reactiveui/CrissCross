// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.IO.Compression;
using System.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the document refusal tests share.</summary>
internal static class DocumentRefusalFixtures
{
    /// <summary>One mebibyte more than the largest package the converter reads.</summary>
    internal const int TooLarge = 65 * 1024 * 1024;

    /// <summary>The part that lists the content types.</summary>
    internal const string ContentTypesPart = "[Content_Types].xml";

    /// <summary>The relationships of the package.</summary>
    internal const string PackageRelationships = "_rels/.rels";

    /// <summary>Saves a small document and adds a part to it.</summary>
    /// <param name="name">The part name.</param>
    /// <param name="content">The part content.</param>
    /// <returns>The package.</returns>
    internal static byte[] Add(string name, byte[] content)
    {
        using var stream = Open();
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Update, true))
        {
            using var part = zip.CreateEntry(name).Open();
            part.Write(content);
        }

        return stream.ToArray();
    }

    /// <summary>Saves a small document and changes one of its parts.</summary>
    /// <param name="name">The part name.</param>
    /// <param name="change">Makes the new content from the old.</param>
    /// <returns>The package.</returns>
    internal static byte[] Replace(string name, Func<string, string> change)
    {
        using var stream = Open();
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Update, true))
        {
            var entry = zip.GetEntry(name)!;
            string text;
            using (var reader = new StreamReader(entry.Open()))
            {
                text = reader.ReadToEnd();
            }

            entry.Delete();
            using var part = zip.CreateEntry(name).Open();
            part.Write(Encoding.UTF8.GetBytes(change(text)));
        }

        return stream.ToArray();
    }

    /// <summary>Saves a small document to a stream that can grow.</summary>
    /// <returns>The stream.</returns>
    internal static MemoryStream Open()
    {
        var stream = new MemoryStream();
        stream.Write(DocxDocumentConverter.ToDocx("<p>a</p>"));
        return stream;
    }
}
