// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
using DocumentFormat.OpenXml.Wordprocessing;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the docx writer tests share.</summary>
internal static class DocxWriterFixtures
{
    /// <summary>The start of every WordprocessingML element that is kept inside HTML.</summary>
    internal const string WordNamespace = "xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"";

    /// <summary>Writes a document, and opens it as Word would.</summary>
    /// <param name="html">The document.</param>
    /// <returns>The Word document.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static WordprocessingDocument Write(string html) => WordprocessingDocument.Open(new MemoryStream(DocxDocumentConverter.ToDocx(html)), false);

    /// <summary>Finds everything Word's schema does not allow.</summary>
    /// <param name="document">The Word document.</param>
    /// <returns>The problems, one on each line.</returns>
    internal static string FindErrors(WordprocessingDocument document)
    {
        var text = new StringBuilder();
        foreach (var error in new OpenXmlValidator().Validate(document))
        {
            _ = text.AppendLine(error.Description);
        }

        return text.ToString();
    }

    /// <summary>Describes how a cell is merged with the cells above and below it.</summary>
    /// <param name="merge">The merge, or null when the cell stands alone.</param>
    /// <returns>R where a merge starts, C where it continues, and a dash for a cell that stands alone.</returns>
    internal static char DescribeMerge(VerticalMerge? merge)
    {
        if (merge is null)
        {
            return '-';
        }

        return merge.Val?.Value == MergedCellValues.Restart ? 'R' : 'C';
    }

    /// <summary>Creates lists inside lists, with text in the last.</summary>
    /// <param name="levels">The number of lists.</param>
    /// <returns>The HTML.</returns>
    internal static string NestList(int levels)
    {
        var text = new StringBuilder();
        for (var i = 0; i < levels; i++)
        {
            _ = text.Append("<ul><li>");
        }

        return text.Append('a').ToString();
    }
}
