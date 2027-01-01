// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the flow document edit tests share.</summary>
internal static class FlowDocumentEditPropertyFixtures
{
    /// <summary>The number of documents each property is given.</summary>
    internal const int Samples = 100;

    /// <summary>The most edits made to one document.</summary>
    internal const int MostEdits = 8;

    /// <summary>The furthest into the text an edit starts.</summary>
    internal const int FurthestStart = 60;

    /// <summary>The most characters an edit covers.</summary>
    internal const int LongestRange = 6;

    /// <summary>The width of the editor's window.</summary>
    internal const int Width = 400;

    /// <summary>The height of the editor's window.</summary>
    internal const int Height = 300;

    /// <summary>Pieces that make documents with formatting, pictures, tables, lists and page breaks.</summary>
    internal static readonly Gen<string> Sources = Gen.OneOf(
        "ab",
        " cd ",
        "<p>ef</p>",
        "<b>gh</b>",
        "<u>ij</u>",
        "<s><i>kl</i></s>",
        "<br>",
        "&amp;",
        "<img src=\"picture.png\" width=\"3\">",
        "<table><tr><td>mn</td><td>op</td></tr></table>",
        "<ul><li>qr</li><li>st</li></ul>",
        "<hr style=\"page-break-after:always\">",
        "<p style=\"text-align:center\">uv</p>",
        "<a href=\"https://example.com/\">wx</a>",
        "</td></tr>",
        "\n").Array[0, 8].Select(string.Concat);

    /// <summary>One edit: its kind, and where in the text it acts.</summary>
    internal static readonly Gen<Drawn<int, int, int, string>> Edits = Gen.Select(
        Gen.Int[0, EditorEdits.Count - 1],
        Gen.Int[0, FurthestStart],
        Gen.Int[0, LongestRange],
        Gen.Char["xy z<&"].Array[0, 3].Select(static letters => new string(letters)),
        Drawn.Of);

    /// <summary>Gets the kinds of edit an editor is given.</summary>
    internal static IReadOnlyList<Action<RichTextBox, Drawn<int, int, int, string>>> EditorEdits =>
    [
        static (editor, edit) => Type(editor, edit.Fourth, edit.Third),
        static (editor, _) => editor.ToggleBold(),
        static (editor, _) => editor.ToggleUnderline(),
        static (editor, _) => editor.ToggleStrikethrough(),
        static (editor, _) => editor.Undo(),
        static (editor, _) => editor.Redo(),
        static (editor, _) => editor.ReplaceSelectionWithHtml("<img src=\"other.png\">"),
        static (editor, _) => editor.ReplaceSelectionWithHtml("<table><tr><td>y</td></tr></table>"),
        static (editor, _) => editor.ReplaceSelectionWithHtml("<hr style=\"page-break-after:always\">"),
        static (editor, _) => editor.ToggleBulletedList(),
        static (editor, _) => editor.ClearFormatting(),
        static (editor, edit) => editor.ReplaceSelection(edit.Fourth),
    ];

    /// <summary>Makes one edit of an editor.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="edit">The edit.</param>
    internal static void Apply(RichTextBox editor, Drawn<int, int, int, string> edit)
    {
        var length = editor.Document.Length;
        var start = Math.Min(edit.Second, length);
        editor.Select(start, Math.Min(edit.Third, length - start));
        EditorEdits[edit.First](editor, edit);
    }

    /// <summary>Puts text in place of part of what the editing box holds, as typing does.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="text">The typed text.</param>
    /// <param name="removed">The number of characters typed over.</param>
    internal static void Type(RichTextBox editor, string text, int removed)
    {
        var box = EditingBox(editor);
        var old = box.Text ?? string.Empty;
        var start = Math.Min(editor.SelectionStart, old.Length);
        box.Text = old.Remove(start, Math.Min(removed, old.Length - start)).Insert(start, text);

        // The box reports its change later.
        global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Finds the box the editor takes typing in.</summary>
    /// <param name="editor">The editor.</param>
    /// <returns>The box.</returns>
    /// <exception cref="InvalidOperationException">The editor has no box.</exception>
    internal static global::Avalonia.Controls.TextBox EditingBox(RichTextBox editor)
    {
        foreach (var visual in editor.GetVisualDescendants())
        {
            if (visual is global::Avalonia.Controls.TextBox { Name: "PART_TextBox" } box)
            {
                return box;
            }
        }

        throw new InvalidOperationException("The editor has no editing box.");
    }

    /// <summary>Makes the content match new text by the public edits, one delete at a time.</summary>
    /// <param name="document">The document.</param>
    /// <param name="wanted">The new text.</param>
    internal static void StepByStep(FlowDocument document, string wanted)
    {
        var old = document.PlainText;
        if (old == wanted)
        {
            return;
        }

        var change = RichTextEditingShim.CalculateReplacement(old, wanted);
        var encoded = HtmlClipboardUtilities.EncodePlainText(change.Text);
        if (change.Start == 0 && change.Length == old.Length)
        {
            document.SetText(encoded);
            return;
        }

        for (var index = change.Length - 1; index >= 0;)
        {
            // One delete can take more drawn text than it was asked for, and leave the next place past the end.
            var previous = document.Length;
            if (change.Start + index < previous)
            {
                document.Delete(change.Start + index, 1);
            }

            index -= Math.Max(1, previous - document.Length);
        }

        if (change.Text.Length != 0)
        {
            document.Insert(Math.Min(change.Start, document.Length), encoded);
        }
    }

    /// <summary>Makes a document from nothing.</summary>
    /// <param name="source">The source.</param>
    /// <returns>The document.</returns>
    internal static FlowDocument Create(string source)
    {
        var document = new FlowDocument();
        document.SetText(source);
        return document;
    }

    /// <summary>Writes out everything the blocks of a document hold.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The description.</returns>
    internal static string Describe(FlowDocument document)
    {
        var description = new StringBuilder();
        foreach (var block in document.Blocks)
        {
            var paragraph = (FlowDocument.Paragraph)block;
            _ = description.Append(CultureInfo.InvariantCulture, $"[{paragraph.TextAlignment} {paragraph.Margin}");
            foreach (var inline in paragraph.Inlines)
            {
                var content = inline switch
                {
                    FlowDocument.RunInline run => run.Text,
                    FlowDocument.ImageInline image => $"{image.Source} {image.Width} {image.Height} {image.Alignment}",
                    _ => "line break",
                };
                _ = description.Append(
                    CultureInfo.InvariantCulture,
                    $"({inline.GetType().Name} {content} {inline.FontWeight} {inline.FontStyle} {inline.FontFamily?.Name} {inline.FontSize} {inline.Foreground} {inline.Background}");
                foreach (var decoration in inline.TextDecorations)
                {
                    _ = description.Append(CultureInfo.InvariantCulture, $" {decoration.Location}");
                }

                _ = description.Append(')');
            }

            _ = description.Append(']');
        }

        return description.ToString();
    }
}
