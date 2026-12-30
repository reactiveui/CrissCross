// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box refusal tests share.</summary>
internal static class RichTextBoxRefusalPropertyFixtures
{
    /// <summary>The number of editing sessions sampled.</summary>
    internal const int Samples = 60;

    /// <summary>The most table cells the document may hold.</summary>
    internal const int Most = 100;

    /// <summary>The most cells added.</summary>
    internal const int Longest = 140;

    /// <summary>Tries each way of adding a table with too many cells.</summary>
    /// <param name="cells">The number of cells added.</param>
    /// <param name="shown">Whether the editor is on screen.</param>
    /// <returns><see langword="true"/> when the document keeps its text each time.</returns>
    internal static bool Refused(int cells, bool shown)
    {
        var added = $"<table><tr>{string.Concat(Enumerable.Repeat("<td>x</td>", cells))}</tr></table>";
        var box = new RichTextBox
        {
            Text = "<p>kept</p>",
            ResourceLimits = ControlResourceLimits.Default with { MaximumTableCells = Most },
            ClipboardAdapter = new RichTextMemoryClipboardAdapter { HtmlText = added },
            IsDragDropEnabled = true,
        };
        using var host = shown ? new ControlHost(box) : null;
        var kept = box.Document.Text;

        box.Paste();
        var isKept = box.Document.Text == kept;
        box.Text = added;
        isKept &= box.Document.Text == kept && box.Text == kept;
        return isKept && (!shown || RefusesTyping(box, added));
    }

    /// <summary>Types into a document which a lowered limit now refuses.</summary>
    /// <param name="box">The editor on screen.</param>
    /// <param name="table">A table within the default limits.</param>
    /// <returns><see langword="true"/> when the document and the text box are put back.</returns>
    internal static bool RefusesTyping(RichTextBox box, string table)
    {
        box.ResourceLimits = null;
        box.Text = table;
        box.ResourceLimits = ControlResourceLimits.Default with { MaximumTableCells = Most };
        var kept = box.Document.Text;
        Dispatcher.UIThread.RunJobs();
        foreach (var visual in box.GetVisualDescendants())
        {
            if (visual is not global::Avalonia.Controls.TextBox typing)
            {
                continue;
            }

            var before = typing.Text;
            typing.Text = $"y{before}";
            Dispatcher.UIThread.RunJobs();
            return box.Document.Text == kept && typing.Text == before;
        }

        return false;
    }
}
