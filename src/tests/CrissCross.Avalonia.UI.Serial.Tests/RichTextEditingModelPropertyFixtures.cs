// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text editing model tests share.</summary>
internal static class RichTextEditingModelPropertyFixtures
{
    /// <summary>The most letters typed at once, and the most edits.</summary>
    internal const int Most = 6;

    /// <summary>The furthest position asked for.</summary>
    internal const int Far = 20;

    /// <summary>The number of kinds of edit.</summary>
    internal const int Kinds = 7;

    /// <summary>The kind that appends.</summary>
    internal const int Append = 0;

    /// <summary>The kind that inserts.</summary>
    internal const int InsertKind = 1;

    /// <summary>The kind that deletes.</summary>
    internal const int DeleteKind = 2;

    /// <summary>The kind that replaces.</summary>
    internal const int ReplaceKind = 3;

    /// <summary>The kind that toggles a format.</summary>
    internal const int ToggleKind = 4;

    /// <summary>The kind that clears the formats of a range.</summary>
    internal const int ClearRangeKind = 5;

    /// <summary>Words of letters.</summary>
    internal static readonly Gen<string> Words = Gen.String[Gen.Char['a', 'z'], 1, Most];

    /// <summary>One edit.</summary>
    internal static readonly Gen<Drawn<int, int, int, string>> Edits =
        Gen.Select(Gen.Int[0, Kinds - 1], Gen.Int[0, Far], Gen.Int[0, Most], Words, Drawn.Of);

    /// <summary>Makes one edit in the document and in the model.</summary>
    /// <param name="document">The document.</param>
    /// <param name="model">The text before.</param>
    /// <param name="edit">The edit.</param>
    /// <returns>The text after.</returns>
    internal static string Apply(RichTextDocument document, string model, Drawn<int, int, int, string> edit)
    {
        var (kind, offset, length, text) = edit;
        var start = Math.Min(offset, model.Length);
        var removed = Math.Min(length, model.Length - start);
        switch (kind)
        {
            case Append:
                {
                    document.AppendText(text);
                    return model + text;
                }

            case InsertKind:
                {
                    document.Insert(offset, text);
                    return model.Insert(start, text);
                }

            case DeleteKind:
                {
                    document.Delete(offset, length);
                    return offset < model.Length ? model.Remove(offset, removed) : model;
                }

            case ReplaceKind:
                {
                    document.Replace(offset, length, text);
                    return model.Remove(start, removed).Insert(start, text);
                }

            case ToggleKind:
                {
                    _ = document.ToggleFormatting(start, removed, TextFormatType.Italic);
                    return model;
                }

            case ClearRangeKind:
                {
                    document.ClearFormatting(start, removed);
                    return model;
                }

            default:
                {
                    document.ClearFormatting();
                    return model;
                }
        }
    }

    /// <summary>Removes the elements from a piece of HTML that holds only letters.</summary>
    /// <param name="html">The HTML.</param>
    /// <returns>The letters.</returns>
    internal static string ReadLetters(string html)
    {
        var text = new StringBuilder();
        var isTag = false;
        foreach (var character in html)
        {
            isTag = character == '<' || (isTag && character != '>');
            if (!isTag && character != '>')
            {
                _ = text.Append(character);
            }
        }

        return text.ToString();
    }

    /// <summary>Gets the bold text of a document.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The text.</returns>
    internal static string BoldText(FlowDocument document)
    {
        var text = new StringBuilder();
        foreach (var segment in document.Segments)
        {
            if (segment.FontWeight == global::Avalonia.Media.FontWeight.Bold)
            {
                _ = text.Append(segment.Text);
            }
        }

        return text.ToString();
    }
}
