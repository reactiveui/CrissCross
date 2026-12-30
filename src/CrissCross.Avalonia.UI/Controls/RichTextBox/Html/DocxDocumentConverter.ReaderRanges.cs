// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Linq;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Projects crossing Word ranges into balanced editable inline wrappers.</summary>
internal static partial class DocxDocumentConverter
{
    /// <summary>The number of boundaries in a complete annotation range.</summary>
    private const int AnnotationBoundaryCount = 2;

    /// <summary>Finds the independent Word story containing a paragraph.</summary>
    /// <param name="paragraph">The paragraph.</param>
    /// <returns>The story container.</returns>
    private static XElement FindAnnotationStory(XElement paragraph)
    {
        foreach (var ancestor in paragraph.Ancestors())
        {
            if (ancestor.Name.Namespace == Word && ancestor.Name.LocalName is "body" or "hdr" or "ftr" or "footnote" or "endnote")
            {
                return ancestor;
            }
        }

        // A paragraph is read as the child of another element.
        return paragraph.Parent!;
    }

    /// <summary>Indexes complete, uniquely paired ranges within one story.</summary>
    /// <param name="story">The story container.</param>
    /// <returns>The boundaries safe to project.</returns>
    private static HashSet<XElement> FindCompleteAnnotationRanges(XElement story)
    {
        Dictionary<string, List<XElement>> boundaries = [with(StringComparer.Ordinal)];
        foreach (var element in story.Descendants())
        {
            var key = AnnotationRangeKey(element);
            if (key is null || element.Parent!.Name != Word + "p")
            {
                continue;
            }

            ref var markers = ref CollectionsMarshal.GetValueRefOrAddDefault(boundaries, key, out _);
            markers ??= [];
            markers.Add(element);
        }

        HashSet<XElement> complete = [];
        foreach (var markers in boundaries.Values)
        {
            if (markers.Count != AnnotationBoundaryCount || !IsValidAnnotationStart(markers[0]) || IsAnnotationRangeStart(markers[1]))
            {
                continue;
            }

            _ = complete.Add(markers[0]);
            _ = complete.Add(markers[1]);
        }

        return complete;
    }

    /// <summary>Gets the identity of a supported range boundary.</summary>
    /// <param name="element">The possible boundary.</param>
    /// <returns>The range identity, or null for another element.</returns>
    private static string? AnnotationRangeKey(XElement element) =>
        element.Name.Namespace == Word && Value(element, AnnotationIdentifier) is { Length: > 0 } identifier
            ? element.Name.LocalName switch
            {
                "bookmarkStart" or "bookmarkEnd" => $"bookmark:{identifier}",
                "commentRangeStart" or "commentRangeEnd" => $"comment:{identifier}",
                _ => null,
            }
            : null;

    /// <summary>Identifies a supported range start.</summary>
    /// <param name="element">The boundary.</param>
    /// <returns>Whether the boundary starts a range.</returns>
    private static bool IsAnnotationRangeStart(XElement element) => element.Name.LocalName is "bookmarkStart" or "commentRangeStart";

    /// <summary>Checks that a start has the metadata required by its editable contract.</summary>
    /// <param name="element">The possible start.</param>
    /// <returns>Whether the start is supported.</returns>
    private static bool IsValidAnnotationStart(XElement element) =>
        IsAnnotationRangeStart(element)
        && (element.Name.LocalName != AnnotationBookmarkStart || Value(element, "name") is { Length: > 0 });

    /// <summary>Updates active ranges for a complete boundary.</summary>
    /// <param name="element">The possible boundary.</param>
    /// <param name="complete">The complete boundaries.</param>
    /// <param name="active">The active starts.</param>
    /// <returns>Whether the boundary was handled.</returns>
    private static bool UpdateAnnotationRange(
        XElement element,
        HashSet<XElement> complete,
        Dictionary<string, XElement> active)
    {
        if (!complete.Contains(element) || AnnotationRangeKey(element) is not { } key)
        {
            return false;
        }

        if (IsAnnotationRangeStart(element))
        {
            active[key] = element;
        }
        else
        {
            _ = active.Remove(key);
        }

        return true;
    }

    /// <summary>Gets the ranges of the story that holds a paragraph, indexing the story the first time.</summary>
    /// <param name="paragraph">The paragraph.</param>
    /// <param name="parts">The package.</param>
    /// <returns>The ranges.</returns>
    private static AnnotationStory GetAnnotationStory(XElement paragraph, Dictionary<string, byte[]> parts)
    {
        var story = FindAnnotationStory(paragraph);
        ref var ranges = ref CollectionsMarshal.GetValueRefOrAddDefault(((DocxPackage)parts).Stories, story, out _);
        ranges ??= new([.. story.Descendants()], FindCompleteAnnotationRanges(story), LimitsOf(parts).MaximumInlineNestingDepth);
        return ranges;
    }

    /// <summary>Writes balanced wrappers for the active range starts.</summary>
    /// <param name="active">The active starts.</param>
    /// <param name="output">The HTML destination.</param>
    /// <param name="parts">The package.</param>
    /// <param name="path">The story path.</param>
    /// <param name="rels">The story relationships.</param>
    /// <returns>The closing tags in reverse nesting order.</returns>
    private static Stack<string> OpenAnnotationRanges(
        Dictionary<string, XElement> active,
        StringBuilder output,
        Dictionary<string, byte[]> parts,
        string path,
        Dictionary<string, PackageRelationship> rels)
    {
        var closing = new Stack<string>();
        foreach (var marker in active.Values)
        {
            if (marker.Name.LocalName == AnnotationBookmarkStart)
            {
                _ = output.Append("<span");
                Attribute(output, "data-bookmark", Value(marker, "name"));
                closing.Push("</span>");
            }
            else
            {
                ReadCommentStart(marker, output, parts, path, rels);
                closing.Push("</mark>");
            }

            _ = output.Append('>');
        }

        return closing;
    }

    /// <summary>The ranges of one story, followed forward as its paragraphs are read.</summary>
    /// <param name="elements">The elements of the story in document order.</param>
    /// <param name="complete">The boundaries of complete ranges.</param>
    /// <param name="maximumOpen">The most ranges that may be open at once.</param>
    private sealed class AnnotationStory(XElement[] elements, HashSet<XElement> complete, int maximumOpen)
    {
        /// <summary>The ranges open before the next element.</summary>
        private readonly Dictionary<string, XElement> _active = [with(StringComparer.Ordinal)];

        /// <summary>The position of the next element to follow.</summary>
        private int _next;

        /// <summary>Gets the boundaries of complete ranges.</summary>
        internal HashSet<XElement> Complete => complete;

        /// <summary>Gets the ranges open at the start of a paragraph. Paragraphs are asked for in document order.</summary>
        /// <param name="paragraph">The paragraph, which is in the story.</param>
        /// <returns>A copy of the open ranges.</returns>
        /// <exception cref="InvalidDataException">More ranges are open than are accepted.</exception>
        internal Dictionary<string, XElement> ActiveAt(XElement paragraph)
        {
            while (!ReferenceEquals(elements[_next], paragraph))
            {
                _ = UpdateAnnotationRange(elements[_next], complete, _active);
                _next++;
            }

            if (_active.Count > maximumOpen)
            {
                throw new InvalidDataException("The DOCX document has more comments and bookmarks open at once than the editor accepts.");
            }

            return new(_active, StringComparer.Ordinal);
        }
    }
}
