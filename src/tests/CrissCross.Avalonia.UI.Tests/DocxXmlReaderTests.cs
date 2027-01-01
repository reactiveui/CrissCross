// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Linq;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="DocxXmlReader"/>.</summary>
public sealed class DocxXmlReaderTests
{
    /// <summary>The bytes of the sample that is one byte too long.</summary>
    private const int ShortLimit = 3;

    /// <summary>Checks a part keeps its names, attributes and text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Part_KeepsItsContent()
    {
        XNamespace word = "urn:w";
        var root = Read("<w:p xmlns:w='urn:w' w:val='1' id='2'>a<w:r/>b<!--c--></w:p>");

        await Assert.That(root.Name).IsEqualTo(word + "p");
        await Assert.That((string?)root.Attribute(word + "val")).IsEqualTo("1");
        await Assert.That((string?)root.Attribute("id")).IsEqualTo("2");
        await Assert.That(root.ToString(SaveOptions.DisableFormatting)).IsEqualTo("<w:p xmlns:w=\"urn:w\" w:val=\"1\" id=\"2\">a<w:r />b<!--c--></w:p>");
    }

    /// <summary>Checks XML that is damaged, empty or has a document type is refused.</summary>
    /// <param name="xml">The XML.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("<a>")]
    [Arguments("<a></b>")]
    [Arguments("<!DOCTYPE a [<!ENTITY b 'c'>]><a>&b;</a>")]
    public async Task DamagedXml_IsRefused(string xml) => await Assert.That(() => Read(xml)).Throws<InvalidDataException>();

    /// <summary>Checks bytes that are not UTF-8 are refused when they are found only as the value of a text is read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DamagedText_IsRefused() =>
        await Assert.That(static () => DocxXmlReader.Read([.. "<a>1"u8, 0xEF, 0x9C, 0xD9, .. "y"u8], ControlResourceLimits.Default)).Throws<InvalidDataException>();

    /// <summary>Checks a part that is longer than the limit is refused before it is read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LongPart_IsRefused() =>
        await Assert.That(static () => DocxXmlReader.Read("<a/>"u8.ToArray(), new() { MaximumXmlPartBytes = ShortLimit })).Throws<InvalidDataException>();

    /// <summary>Reads XML with the default limits.</summary>
    /// <param name="xml">The XML.</param>
    /// <returns>The root.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static XElement Read(string xml) => DocxXmlReader.Read(Encoding.UTF8.GetBytes(xml), ControlResourceLimits.Default);
}
