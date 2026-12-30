// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box seldom view tests share.</summary>
internal static class RichTextBoxSeldomViewPropertyFixtures
{
    /// <summary>The number of documents drawn.</summary>
    internal const int Samples = 40;

    /// <summary>The width and height of a window.</summary>
    internal const int Side = 300;

    /// <summary>The distance between clicks.</summary>
    internal const int Step = 7;

    /// <summary>The greatest number of pieces in a document.</summary>
    internal const int Pieces = 4;

    /// <summary>The name of the formatted view in an editor's template.</summary>
    internal const string Presenter = "PART_FormattedPresenter";

    /// <summary>A picture of one pixel.</summary>
    internal const string OnePixel = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhWpKpgAAAABJRU5ErkJggg==";

    /// <summary>What can happen to an editor's views.</summary>
    internal enum ViewStep
    {
        /// <summary>Show the editing view.</summary>
        Edit = 0,

        /// <summary>Show the display view.</summary>
        Display = 1,

        /// <summary>Replace the words.</summary>
        Write = 2,

        /// <summary>Turn page layout on or off.</summary>
        Pages = 3,
    }

    /// <summary>Gets the pieces documents are made of.</summary>
    internal static IReadOnlyList<string> Blocks =>
    [
        "<section data-section-id='a'></section>",
        "<section data-section-id='b'><p>b</p></section>",
        "<table><tr><td></td></tr></table>",
        "<table><tr><td><a href='https://example.com/'>cell link</a></td></tr></table>",
        "<p><a href='https://example.com/'>link link link link</a></p>",
        "<p></p>",
        "<img src='missing.png' alt='&#xF0FFF;'>",
        "<p>a</p><template data-page-region='header'><p>bare</p></template>",
        "<xmp>x&#xF0FFF;</xmp><textarea>t</textarea><noscript>n</noscript><iframe>i</iframe><svg><![CDATA[c]]></svg>",
    ];

    /// <summary>Draws a document on pages with the caret at every place.</summary>
    /// <param name="html">The document.</param>
    internal static void DrawPages(string html)
    {
        var document = new FlowDocument();
        document.SetText(html);
        var pages = new PagedDocumentPresenter { Document = document, Width = Side, Height = Side, ShowCaret = true, Background = Brushes.White };
        var window = new Window { Content = pages, Width = Side, Height = Side };
        window.Show();
        try
        {
            window.UpdateLayout();
            for (var offset = 0; offset <= document.Length; offset++)
            {
                pages.CaretIndex = offset;
                _ = pages.GetInputMethodCursorRectangle();
                _ = window.CaptureRenderedFrame();
            }
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Reads the words of a view's runs.</summary>
    /// <param name="presenter">The view.</param>
    /// <returns>The words, without the breaks at the end.</returns>
    internal static string ReadRuns(FormattedTextPresenter presenter)
    {
        var words = new System.Text.StringBuilder();
        foreach (var inline in presenter.Inlines!)
        {
            if (inline is global::Avalonia.Controls.Documents.Run run)
            {
                _ = words.Append(run.Text);
            }
        }

        return words.ToString().TrimEnd();
    }

    /// <summary>Finds the formatted view of an editor on screen.</summary>
    /// <param name="editor">The editor.</param>
    /// <returns>The formatted view.</returns>
    /// <exception cref="InvalidOperationException">The template has no formatted view.</exception>
    internal static FormattedTextPresenter FindFormattedView(RichTextBox editor)
    {
        foreach (var visual in editor.GetVisualDescendants())
        {
            if (visual is FormattedTextPresenter { Name: Presenter } found)
            {
                return found;
            }
        }

        throw new InvalidOperationException("The editor has no formatted view.");
    }

    /// <summary>Draws one document in each view, asks for every caret and clicks all over it.</summary>
    /// <param name="html">The document.</param>
    internal static void Draw(string html)
    {
        var document = new FlowDocument();
        document.SetText(html);
        DrawPages(html);
        Show(new PagedDocumentPresenter { Document = document, Width = Side, Height = Side, Background = Brushes.White }, static _ => { });
        Show(new FormattedTextPresenter { Document = document, Width = Side, Height = Side, Background = Brushes.White }, static _ => { });
        Show(new FormattedTextPresenter { Width = Side, Height = Side, Background = Brushes.White }, static _ => { });
    }

    /// <summary>Puts a web address in the text field of a ribbon.</summary>
    /// <param name="ribbon">The ribbon.</param>
    internal static void TypeAddress(RichTextEditorRibbon ribbon)
    {
        foreach (var visual in ribbon.GetVisualDescendants())
        {
            if (visual is global::Avalonia.Controls.TextBox field)
            {
                field.Text = "https://example.com/";
            }
        }
    }

    /// <summary>Raises a click on each button of a ribbon with a label.</summary>
    /// <param name="ribbon">The ribbon.</param>
    /// <param name="label">The label.</param>
    internal static void Press(RichTextEditorRibbon ribbon, string label)
    {
        foreach (var visual in ribbon.GetVisualDescendants())
        {
            if (visual is global::Avalonia.Controls.Button button && label.Equals(button.Content))
            {
                button.RaiseEvent(new(global::Avalonia.Controls.Button.ClickEvent));
            }
        }

        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Shows a view, uses it and clicks all over it with nothing listening for links.</summary>
    /// <param name="control">The view.</param>
    /// <param name="use">What to do with it.</param>
    internal static void Show(global::Avalonia.Controls.Control control, Action<Window> use)
    {
        var window = new Window { Content = control, Width = Side, Height = Side };
        window.Show();
        try
        {
            window.UpdateLayout();
            _ = window.CaptureRenderedFrame();
            use(window);
            for (var x = 1; x < Side / Pieces; x += Step)
            {
                for (var y = 1; y < Side / Pieces; y += Step)
                {
                    window.MouseDown(new(x, y), MouseButton.Left);
                    window.MouseUp(new(x, y), MouseButton.Left);
                }
            }
        }
        finally
        {
            window.Close();
        }
    }
}
