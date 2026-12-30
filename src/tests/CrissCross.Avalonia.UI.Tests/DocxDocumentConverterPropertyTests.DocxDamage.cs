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
using static CrissCross.Avalonia.UI.Tests.DocxDamagePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DocxDocumentConverter</c>.</summary>
public sealed partial class DocxDocumentConverterPropertyTests
{
    /// <summary>Checks a real document with damaged parts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DamagedParts_AreReadOrRefused()
    {
        var parts = await ReadPartsAsync(await ReadSampleAsync());
        var values = Gen.OneOf(
            Gen.OneOf(string.Empty, " ", "x", "-1", "0", "1.5", "NaN", "2147483648", "99999999999999999999", "auto", "nil", "#", "50%", "true"),
            Gen.OneOf("http://[", "../../x", "//host/x", "/word/document.xml", "word/document.xml?x", "External", "decimal", "%1.%2.", "heading 1", "PAGE", "rId1"));
        List<int> documents = [];
        for (var index = 0; index < parts.Count; index++)
        {
            if (parts[index].First.EndsWith(".xml", StringComparison.Ordinal) || parts[index].First.EndsWith(".rels", StringComparison.Ordinal))
            {
                documents.Add(index);
            }
        }

        var change = Gen.Select(
            Gen.OneOf(documents.ToArray()),
            Gen.Int[0, AnyNode],
            Gen.OneOf(Gen.Const(DamageKind.SetAttribute), Gen.Enum<DamageKind>()),
            values,
            static (part, node, kind, value) => new Change(part, node, kind, value));
        await Assert.That(() => change.Array[1, MostChanges].Sample(changes => OpenOrRefuse(WriteParts(parts, changes)), iter: DocxDamagePropertyFixtures.Iterations)).ThrowsNothing();
    }

    /// <summary>Checks a real document with changed bytes and a missing end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DamagedBytes_AreReadOrRefused()
    {
        var sample = await ReadSampleAsync();
        var edits = Gen.Select(Gen.Int[0, sample.Length - 1], Gen.Byte, Drawn.Of).Array[0, MostChanges];
        var lengths = Gen.OneOf(Gen.Const(sample.Length), Gen.Int[0, sample.Length]);
        await Assert.That(() => Gen.Select(edits, lengths, Drawn.Of).Sample(
            (changes, length) =>
            {
                var bytes = sample.AsSpan().ToArray();
                foreach (var (position, value) in changes)
                {
                    bytes[position] = value;
                }

                OpenOrRefuse(bytes[..length]);
            },
            iter: DocxDamagePropertyFixtures.Iterations)).ThrowsNothing();
    }
}
