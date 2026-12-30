// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box anywhere tests share.</summary>
internal static class RichTextBoxAnywherePropertyFixtures
{
    /// <summary>The number of editing sessions sampled.</summary>
    internal const int Samples = 600;

    /// <summary>The most operations in one session.</summary>
    internal const int Steps = 12;

    /// <summary>The largest argument of an operation.</summary>
    internal const int Largest = 40;

    /// <summary>A small limit on the characters a document holds, which some edits pass.</summary>
    internal const int SmallDocument = 400;

    /// <summary>A count of two.</summary>
    internal const int Pair = 2;

    /// <summary>A few names that operations share.</summary>
    internal const int Few = 3;

    /// <summary>How seldom an editor is made read only or unformattable.</summary>
    internal const int Rare = 5;

    /// <summary>The number of selection lengths.</summary>
    internal const int Lengths = 7;

    /// <summary>The smallest font size set.</summary>
    internal const int SmallestFont = 8;

    /// <summary>A section's sheet width.</summary>
    internal const int PageWidth = 300;

    /// <summary>A section's sheet height.</summary>
    internal const int PageHeight = 400;

    /// <summary>A section's margin.</summary>
    internal const int PageMargin = 20;

    /// <summary>Gets the operations a session is made from.</summary>
    internal static IReadOnlyList<Action<RichTextBox, int>> Operations =>
    [
        static (box, value) => box.Select(value, value % Lengths),
        static (box, value) => box.CaretIndex = value - Rare,
        static (box, value) =>
        {
            box.SelectionStart = value;
            box.SelectionEnd = value / Pair;
        },
        static (box, value) => box.ReplaceSelection($"w{value} "),
        static (box, _) => box.ReplaceSelection(string.Empty),
        static (box, value) => box.ReplaceSelectionWithHtml($"<b>h{value}</b>"),
        static (box, value) => box.AppendText($"\na{value}"),
        static (box, value) => box.AppendHtml($"<p>p{value}</p>"),
        static (box, value) => box.Text = $"<p>text {value}</p><p>more <i>here</i></p>",
        static (box, value) => box.SetHtml($"<ul><li>one {value}</li><li>two</li></ul>"),
        static (box, value) => box.SetPlainText($"plain {value}\nlines"),
        static (box, value) => box.SetMarkdown($"# head {value}"),
        static (box, _) => box.Clear(),
        static (box, _) => box.SelectAll(),
        static (box, _) => box.ToggleBold(),
        static (box, _) => box.ToggleItalic(),
        static (box, _) => box.ToggleUnderline(),
        static (box, _) => box.ToggleStrikethrough(),
        static (box, _) => box.ClearFormatting(),
        static (box, value) => box.SetSelectionFontFamily(int.IsEvenInteger(value) ? "Courier" : "Arial"),
        static (box, value) => box.SetSelectionFontSize(value + SmallestFont),
        static (box, _) => box.SetSelectionForeground(Colors.Red),
        static (box, _) => box.SetSelectionHighlight(Colors.Lime),
        static (box, value) => box.SetSelectionParagraphAlignment((TextAlignment)(value % Few)),
        static (box, _) => box.ToggleBulletedList(),
        static (box, _) => box.ToggleNumberedList(),
        static (box, _) => box.Undo(),
        static (box, _) => box.Redo(),
        static (box, _) => box.Copy(),
        static (box, _) => box.Cut(),
        static (box, _) => box.Paste(),
        static (box, value) => box.TryDropText($"d{value}"),
        static (box, value) => box.TryDropImage($"picture{value}.png"),
        static (box, _) => box.InsertPageBreak(),
        static (box, value) => box.InsertTable(1 + (value % Pair), Pair),
        static (box, value) => box.InsertHyperlink(new("https://example.com/"), int.IsEvenInteger(value) ? null : "link"),
        static (box, _) => box.EditHyperlink(new("https://example.org/")),
        static (box, value) => box.ApplyParagraphStyle($"Style{value % Few}", "color:blue"),
        static (box, value) => box.RestartNumbering(value + 1),
        static (box, value) => box.CreateSection($"s{value}", new(PageWidth, PageHeight), new(PageMargin)),
        static (box, value) => box.SetPageRegion($"region {value}", int.IsEvenInteger(value)),
        static (box, value) => box.AddBookmark($"mark{value % Few}"),
        static (box, value) => box.NavigateToBookmark($"mark{value % Few}"),
        static (box, value) => box.AddComment($"c{value % Few}", "me", "note"),
        static (box, value) => box.RemoveComment($"c{value % Few}"),
        static (box, value) => box.ReplaceSelectionWithRevision($"r{value % Few}", "me", "new"),
        static (box, value) => box.AcceptRevision($"r{value % Few}"),
        static (box, value) => box.RejectRevision($"r{value % Few}"),
        static (box, value) => box.InsertNote($"n{value % Few}", "foot", int.IsEvenInteger(value)),
        static (box, value) => box.SetNoteText($"n{value % Few}", "changed"),
        static (box, value) => box.IsReadOnly = value % Rare == 0,
        static (box, value) => box.IsFormattingEnabled = value % Rare != 0,
        static (box, value) => box.IsRichClipboardEnabled = int.IsEvenInteger(value),
        static (box, value) => box.IsImagePasteEnabled = int.IsEvenInteger(value),
        static (box, value) => box.IsDragDropEnabled = int.IsEvenInteger(value),
        static (box, value) => box.IsDocumentEnabled = int.IsEvenInteger(value),
        static (box, value) => box.AcceptsReturn = int.IsEvenInteger(value),
        static (box, value) => box.AcceptsTab = int.IsEvenInteger(value),
        static (box, value) => box.TextWrapping = (TextWrapping)(value % Pair),
        static (box, value) => box.CaretBrush = int.IsEvenInteger(value) ? Brushes.Red : null,
        static (box, value) => box.SelectionBrush = int.IsEvenInteger(value) ? Brushes.Red : null,
        static (box, value) => box.ResourceLimits = int.IsEvenInteger(value) ? null : ControlResourceLimits.Default with { MaximumDocumentCharacters = SmallDocument, MaximumUndoSteps = Pair },
    ];

    /// <summary>Makes an editor with its own clipboard, and its own font so that no theme decides what typed text looks like.</summary>
    /// <param name="pages">Whether it shows sheets.</param>
    /// <returns>The editor.</returns>
    internal static RichTextBox Create(bool pages) => new()
    {
        ClipboardAdapter = new RichTextMemoryClipboardAdapter(),
        IsPageLayoutEnabled = pages,
        FontFamily = FontFamily.Default,
        FontSize = SmallestFont,
        Foreground = Brushes.Black,
    };

    /// <summary>Applies one operation and says how it failed.</summary>
    /// <param name="box">The editor.</param>
    /// <param name="operation">The operation and its argument.</param>
    /// <returns>The kind of failure, or nothing.</returns>
    internal static Type? Apply(RichTextBox box, Drawn<int, int> operation)
    {
        try
        {
            Operations[operation.First](box, operation.Second);
            Dispatcher.UIThread.RunJobs();
            return null;
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or InvalidDataException or FormatException)
        {
            return exception.GetType();
        }
    }

    /// <summary>Writes what an editor holds.</summary>
    /// <param name="box">The editor.</param>
    /// <returns>The document, selection and history.</returns>
    internal static string Describe(RichTextBox box) =>
        $"{box.Document.Text}|{Math.Min(box.SelectionStart, box.SelectionEnd)}-{Math.Max(box.SelectionStart, box.SelectionEnd)}|{box.UndoCommand.CanExecute(null)}{box.RedoCommand.CanExecute(null)}";

    /// <summary>Runs one session in each form of the editor.</summary>
    /// <param name="session">The operations.</param>
    /// <returns><see langword="true"/> when the forms agree after each one.</returns>
    internal static bool Agrees(Drawn<int, int>[] session)
    {
        var apart = Create(false);
        var flow = Create(false);
        var sheets = Create(true);
        using var flowHost = new ControlHost(flow);
        using var sheetHost = new ControlHost(sheets);
        foreach (var operation in session)
        {
            var failure = Apply(apart, operation);
            if (Apply(flow, operation) != failure || Apply(sheets, operation) != failure)
            {
                return false;
            }

            var expected = Describe(apart);
            if (Describe(flow) != expected || Describe(sheets) != expected)
            {
                return false;
            }
        }

        return true;
    }
}
