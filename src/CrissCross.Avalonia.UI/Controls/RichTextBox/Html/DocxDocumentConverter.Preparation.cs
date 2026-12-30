// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Prepares document-wide annotation identities before story export.</summary>
internal static partial class DocxDocumentConverter
{
    /// <summary>Discovers editable annotation definitions.</summary>
    private sealed partial class PackageWriter
    {
        /// <summary>Discovers note definitions before their references are exported.</summary>
        /// <param name="body">The HTML body.</param>
        /// <exception cref="InvalidDataException">A note has no footnote or endnote kind, or no identifier of its own.</exception>
        internal void PrepareAnnotations(HtmlNode body)
        {
            PrepareRanges(body);
            foreach (var element in body.FindAll(new HtmlMatch(null, "data-note-kind")))
            {
                var kind = element.GetAttribute("data-note-kind");
                var identifier = element.GetAttribute(AnnotationIdentifier);
                if (kind is not ("footnote" or "endnote") || string.IsNullOrEmpty(identifier))
                {
                    throw new InvalidDataException("DOCX notes require a footnote or endnote kind and a nonempty identifier.");
                }

                var numeric = AssignNoteIdentifier(kind, element);
                if (!_notes.TryAdd(identifier, new(kind, numeric, element)))
                {
                    throw new InvalidDataException("DOCX note identifiers must be unique in the document.");
                }
            }
        }
    }
}
