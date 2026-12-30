// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using BenchmarkDotNet.Attributes;
using CrissCross.Avalonia.UI.Controls;
using ScrollViewer = Avalonia.Controls.ScrollViewer;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Benchmarks;

/// <summary>Measures opening, typing in, scrolling, laying out, selecting and converting a document of about 50 KB.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("RichTextStateBenchmark")]
public class RichTextStateBenchmark
{
    /// <summary>The length of the document source.</summary>
    private const int SourceLength = 50 * 1024;

    /// <summary>The width and height of the windows.</summary>
    private const int Side = 600;

    /// <summary>The distance scrolled.</summary>
    private const int ScrollStep = 200;

    /// <summary>The smaller of the two page paddings.</summary>
    private const int PagePadding = 24;

    /// <summary>The number of characters selected.</summary>
    private const int SelectionLength = 200;

    /// <summary>The number of kinds of block in the document.</summary>
    private const int BlockKinds = 8;

    /// <summary>The kind of block that is a list.</summary>
    private const int ListBlock = 5;

    /// <summary>The kind of block that is a table.</summary>
    private const int TableBlock = 7;

    /// <summary>The document source.</summary>
    private string _html = string.Empty;

    /// <summary>The document as RTF.</summary>
    private byte[] _rtf = [];

    /// <summary>The document as a Word package.</summary>
    private byte[] _docx = [];

    /// <summary>The window of the editor that is typed in and selected in.</summary>
    private Window _editing = null!;

    /// <summary>The editor that is typed in and selected in.</summary>
    private RichTextBox _editor = null!;

    /// <summary>The window of the editor that is scrolled.</summary>
    private Window _reading = null!;

    /// <summary>The scrolling view of the read only editor.</summary>
    private ScrollViewer _scroll = null!;

    /// <summary>The window of the editor that shows pages.</summary>
    private Window _paged = null!;

    /// <summary>The editor that shows pages.</summary>
    private RichTextBox _pages = null!;

    /// <summary>The model that is edited without a screen.</summary>
    private RichTextDocument _document = null!;

    /// <summary>Whether the next call moves or grows the other way.</summary>
    private bool _odd;

    /// <summary>Shows the editors and makes the files.</summary>
    /// <returns>A task that completes when everything is ready.</returns>
    [GlobalSetup]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task SetupAsync() => HeadlessUi.RunAsync(() =>
    {
        _html = Make();
        _editor = new() { Text = _html, EditMode = RichTextEditMode.Edit };
        _editing = Show(_editor);
        _rtf = Save(_editor, RichTextDataFormat.Rtf);
        _docx = Save(_editor, RichTextDataFormat.Docx);
        _reading = Show(new RichTextBox { Text = _html, EditMode = RichTextEditMode.Display });
        _scroll = FindScrolling(_reading);
        _pages = new() { Text = _html, IsPageLayoutEnabled = true };
        _paged = Show(_pages);
        _document = new();
        _document.SetText(_html);
        _ = _editor.Focus();
        _editor.Select(SelectionLength, 0);
        var before = _editor.PlainText.Length;
        _editing.KeyTextInput("a");
        Dispatcher.UIThread.RunJobs();
        if (_editor.PlainText.Length == before + 1)
        {
            return;
        }

        throw new InvalidOperationException("The editor does not take typing.");
    });

    /// <summary>Opens the document in a new editor on screen.</summary>
    /// <returns>A task for the work.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task OpenAsync() => HeadlessUi.RunAsync(() => Show(new RichTextBox { Text = _html }).Close());

    /// <summary>Opens the document in a new editor on screen and types one character.</summary>
    /// <returns>A task for the work.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task OpenThenTypeAsync() => HeadlessUi.RunAsync(() =>
    {
        var editor = new RichTextBox { Text = _html, EditMode = RichTextEditMode.Edit };
        var window = Show(editor);
        _ = editor.Focus();
        editor.Select(SelectionLength, 0);
        window.KeyTextInput("a");
        Dispatcher.UIThread.RunJobs();
        window.Close();
    });

    /// <summary>Types one character and takes it out again.</summary>
    /// <returns>A task for the work.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task TypeAsync() => HeadlessUi.RunAsync(() =>
    {
        _ = _editor.Focus();
        _editor.Select(SelectionLength, 0);
        _editing.KeyTextInput("a");
        Dispatcher.UIThread.RunJobs();
        _editing.KeyPressQwerty(PhysicalKey.Backspace, RawInputModifiers.None);
        Dispatcher.UIThread.RunJobs();
    });

    /// <summary>Selects a run of text.</summary>
    /// <returns>A task for the work.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task SelectAsync() => HeadlessUi.RunAsync(() =>
    {
        _odd = !_odd;
        _editor.Select(_odd ? SelectionLength : SelectionLength + SelectionLength, SelectionLength);
        Dispatcher.UIThread.RunJobs();
    });

    /// <summary>Scrolls the read only editor.</summary>
    /// <returns>A task for the work.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ScrollAsync() => HeadlessUi.RunAsync(() =>
    {
        _odd = !_odd;
        _scroll.Offset = new(0, _odd ? ScrollStep : 0);
        Dispatcher.UIThread.RunJobs();
        _ = _reading.CaptureRenderedFrame();
    });

    /// <summary>Loads the model and types one character into it, without a screen.</summary>
    /// <returns>The length of the document.</returns>
    [Benchmark]
    public int LoadModelThenType()
    {
        var document = new RichTextDocument();
        document.SetText(_html);
        document.Replace(SelectionLength, 0, "a");
        return document.Length;
    }

    /// <summary>Types one character into the loaded model and takes it out again.</summary>
    /// <returns>The length of the document.</returns>
    [Benchmark]
    public int TypeInModel()
    {
        _document.Replace(SelectionLength, 0, "a");
        _document.Delete(SelectionLength, 1);
        return _document.Length;
    }

    /// <summary>Lays the pages out again with other padding.</summary>
    /// <returns>A task for the work.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task LayOutPagesAsync() => HeadlessUi.RunAsync(() =>
    {
        _odd = !_odd;
        _pages.PagePadding = new(_odd ? PagePadding + PagePadding : PagePadding);
        Dispatcher.UIThread.RunJobs();
        _ = _paged.CaptureRenderedFrame();
    });

    /// <summary>Writes the document as RTF.</summary>
    /// <returns>A task for the work.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task SaveRtfAsync() => HeadlessUi.RunAsync(() => _ = Save(_editor, RichTextDataFormat.Rtf));

    /// <summary>Writes the document as a Word package.</summary>
    /// <returns>A task for the work.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task SaveDocxAsync() => HeadlessUi.RunAsync(() => _ = Save(_editor, RichTextDataFormat.Docx));

    /// <summary>Reads the RTF file.</summary>
    /// <returns>A task for the work.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task LoadRtfAsync() => HeadlessUi.RunAsync(() => Load(_rtf, RichTextDataFormat.Rtf));

    /// <summary>Reads the Word package.</summary>
    /// <returns>A task for the work.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task LoadDocxAsync() => HeadlessUi.RunAsync(() => Load(_docx, RichTextDataFormat.Docx));

    /// <summary>Shows content in a new window and lays it out.</summary>
    /// <param name="content">The content.</param>
    /// <returns>The window.</returns>
    private static Window Show(Control content)
    {
        var window = new Window { Content = content, Width = Side, Height = Side };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    /// <summary>Finds the view in a window which can be scrolled.</summary>
    /// <param name="window">The window.</param>
    /// <returns>The view.</returns>
    /// <exception cref="InvalidOperationException">Nothing in the window can be scrolled.</exception>
    private static ScrollViewer FindScrolling(Window window)
    {
        foreach (var visual in window.GetVisualDescendants())
        {
            if (visual is ScrollViewer { IsEffectivelyVisible: true } viewer && viewer.Extent.Height > viewer.Viewport.Height)
            {
                return viewer;
            }
        }

        throw new InvalidOperationException("Nothing can be scrolled.");
    }

    /// <summary>Writes the document of an editor.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="format">The format.</param>
    /// <returns>The file.</returns>
    private static byte[] Save(RichTextBox editor, RichTextDataFormat format)
    {
        using var stream = new MemoryStream();
        editor.Save(stream, format);
        return stream.ToArray();
    }

    /// <summary>Reads a file into a new editor.</summary>
    /// <param name="file">The file.</param>
    /// <param name="format">The format.</param>
    private static void Load(byte[] file, RichTextDataFormat format)
    {
        using var stream = new MemoryStream(file, false);
        new RichTextBox().Load(stream, format);
    }

    /// <summary>Makes a document of headings, paragraphs, lists and tables.</summary>
    /// <returns>The source.</returns>
    private static string Make()
    {
        var builder = new StringBuilder(SourceLength + SourceLength);
        for (var index = 0; builder.Length < SourceLength; index++)
        {
            var number = index.ToString(CultureInfo.InvariantCulture);
            _ = (index % BlockKinds) switch
            {
                0 => builder.Append("<h2>Section ").Append(number).Append("</h2>"),
                ListBlock => builder.Append("<ul><li>First item &amp; detail</li><li>Second <em>item</em></li></ul>"),
                TableBlock => builder.Append("<table><tbody><tr><td>Cell ").Append(number).Append("</td><td>Value</td></tr></tbody></table>"),
                _ => builder.Append("<p style=\"text-align:left\">The quick brown fox jumps over the <strong>lazy</strong> dog, then reads <a href=\"https://example.com/")
                    .Append(number).Append("\">the notes</a> about pumps, valves and alarms on the plant floor.</p>\n"),
            };
        }

        return builder.ToString();
    }
}
