// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box page interaction tests share.</summary>
internal static class RichTextBoxPageInteractionFixtures
{
    /// <summary>The first paragraph.</summary>
    internal const string First = "first line";

    /// <summary>The second paragraph.</summary>
    internal const string Second = "second line";

    /// <summary>A position in the first paragraph.</summary>
    internal const int Start = 2;

    /// <summary>A later position in the first paragraph.</summary>
    internal const int End = 7;

    /// <summary>The number of bytes in a pixel.</summary>
    internal const int BytesPerPixel = 4;

    /// <summary>The text of the document, with the line ending of the platform.</summary>
    internal static readonly string Words = $"{First}{Environment.NewLine}{Second}";

    /// <summary>Creates an editor with two paragraphs on a page.</summary>
    /// <returns>The editor.</returns>
    internal static RichTextBox CreateEditor()
    {
        const int PageSide = 300;
        var editor = new RichTextBox { IsPageLayoutEnabled = true, PageSize = new(PageSide, PageSide), Foreground = Brushes.Black };
        editor.SetHtml($"{First}<br>{Second}");
        return editor;
    }

    /// <summary>Finds the view that holds the pages.</summary>
    /// <param name="editor">The editor.</param>
    /// <returns>The view.</returns>
    /// <exception cref="InvalidOperationException">The editor has no pages.</exception>
    internal static PagedDocumentPresenter FindPages(RichTextBox editor)
    {
        foreach (var visual in editor.GetVisualDescendants())
        {
            if (visual is PagedDocumentPresenter pages)
            {
                return pages;
            }
        }

        throw new InvalidOperationException("The editor has no pages.");
    }

    /// <summary>Finds the point on the window where a letter starts.</summary>
    /// <param name="host">The window.</param>
    /// <param name="pages">The view that holds the pages.</param>
    /// <param name="offset">The position of the letter.</param>
    /// <returns>The point.</returns>
    internal static Point GetPoint(ControlHost host, PagedDocumentPresenter pages, int offset)
    {
        var caret = pages.GetDocumentCaretRect(offset);
        return host.GetPosition(pages, caret.X + 1, caret.Center.Y);
    }

    /// <summary>Presses and releases a key.</summary>
    /// <param name="host">The window.</param>
    /// <param name="key">The key.</param>
    /// <param name="modifiers">The keys held down with it.</param>
    internal static void Press(ControlHost host, PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        host.Window.KeyPressQwerty(key, modifiers);
        host.Window.KeyReleaseQwerty(key, modifiers);
    }

    /// <summary>Asks the editor for its input method client.</summary>
    /// <param name="editor">The editor.</param>
    /// <returns>The client.</returns>
    internal static TextInputMethodClient Request(RichTextBox editor)
    {
        var request = new TextInputMethodClientRequestedEventArgs { RoutedEvent = InputElement.TextInputMethodClientRequestedEvent };
        editor.RaiseEvent(request);
        return request.Client!;
    }

    /// <summary>Takes a picture of the window.</summary>
    /// <param name="host">The window.</param>
    /// <returns>The bytes of its pixels.</returns>
    internal static byte[] Capture(ControlHost host)
    {
        Dispatcher.UIThread.RunJobs();
        using var frame = host.Window.CaptureRenderedFrame()!;
        using var pixels = frame.Lock();
        var bytes = new byte[pixels.RowBytes * pixels.Size.Height];
        Marshal.Copy(pixels.Address, bytes, 0, bytes.Length);
        return bytes;
    }

    /// <summary>Counts the pixels that are pure red, whichever end of a pixel its red byte is at. Nothing else in the window is red or blue.</summary>
    /// <param name="pixels">The bytes of the pixels.</param>
    /// <returns>The number of pixels.</returns>
    internal static int CountRed(byte[] pixels)
    {
        const int LastColor = 2;
        var count = 0;
        for (var index = 0; index < pixels.Length; index += BytesPerPixel)
        {
            if (pixels[index + 1] == 0 && pixels[index] + pixels[index + LastColor] == byte.MaxValue && pixels[index] is 0 or byte.MaxValue)
            {
                count++;
            }
        }

        return count;
    }
}
