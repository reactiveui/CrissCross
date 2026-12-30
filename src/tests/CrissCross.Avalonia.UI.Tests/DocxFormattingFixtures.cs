// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using DocumentFormat.OpenXml.Packaging;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the docx formatting tests share.</summary>
internal static class DocxFormattingFixtures
{
    /// <summary>Writes a document, and reads the body that Word would open.</summary>
    /// <param name="html">The document.</param>
    /// <returns>The WordprocessingML of the body.</returns>
    internal static string ReadBody(string html)
    {
        using var stream = new MemoryStream(DocxDocumentConverter.ToDocx(html));
        using var document = WordprocessingDocument.Open(stream, false);
        return document.MainDocumentPart!.Document!.Body!.OuterXml;
    }
}
