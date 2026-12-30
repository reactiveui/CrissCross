// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif
using NativeMenuItem = Avalonia.Controls.MenuItem;
using NativeTextBlock = Avalonia.Controls.TextBlock;
using NativeTextBox = Avalonia.Controls.TextBox;
using NativeTextPresenter = Avalonia.Controls.Presenters.TextPresenter;
using NativeWindow = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box hyperlink tests share.</summary>
public static class RichTextBoxHyperlinkFixtures
{
    /// <summary>The original hyperlink fixture.</summary>
    internal const string OriginalHtml = "<a href='https://example.com/old' target='_blank'><b>First</b><i> second</i></a> tail";

    /// <summary>The revised navigation address.</summary>
    internal const string NewAddress = "https://example.com/new?a=1&b=2";

    /// <summary>The original navigation address.</summary>
    internal const string OriginalAddress = "https://example.com/old";

    /// <summary>The open command header.</summary>
    internal const string OpenHeader = "Open Hyperlink";

    /// <summary>The reversed selection anchor.</summary>
    internal const int SelectionAnchor = 4;

    /// <summary>The fraction of a character's height used for hit testing.</summary>
    internal const double HalfHeight = 0.5;

    /// <summary>The validation message item index.</summary>
    internal const int StatusItemIndex = 2;

    /// <summary>The test window width.</summary>
    internal const double WindowWidth = 600;

    /// <summary>The test window height.</summary>
    internal const double WindowHeight = 400;

    /// <summary>The horizontal point inside a character.</summary>
    internal const double CharacterInset = 2;

    /// <summary>The displacement that must be treated as a drag.</summary>
    internal const double DragDistance = 20;

    /// <summary>Gets addresses a hyperlink cannot take.</summary>
    /// <returns>The addresses.</returns>
    public static IEnumerable<string> UnsupportedAddresses() => ["javascript:alert(1)", TestAddresses.ForFile("program.exe"), "relative/path"];

    /// <summary>Finds a required menu command.</summary>
    /// <param name="items">The menu hierarchy.</param>
    /// <param name="header">The command label.</param>
    /// <returns>The command item.</returns>
    /// <exception cref="InvalidOperationException">The menu has no item with this header.</exception>
    internal static NativeMenuItem FindMenuItem(IEnumerable<object?> items, string header)
    {
        foreach (var item in items)
        {
            if (item is NativeMenuItem menuItem && Equals(menuItem.Header, header))
            {
                return menuItem;
            }
        }

        throw new InvalidOperationException($"Missing menu item: {header}");
    }

    /// <summary>Finds the composed read-only input surface.</summary>
    /// <param name="editor">The rendered editor.</param>
    /// <returns>The first formatted presenter.</returns>
    /// <exception cref="InvalidOperationException">The editor has no formatted text presenter.</exception>
    internal static FormattedTextPresenter GetFormattedPresenter(Editor editor)
    {
        foreach (var child in editor.GetVisualDescendants())
        {
            if (child is FormattedTextPresenter presenter)
            {
                return presenter;
            }
        }

        throw new InvalidOperationException("No formatted presenter was found.");
    }

    /// <summary>Locates the first link character using the rendered document geometry.</summary>
    /// <param name="editor">The rendered editor.</param>
    /// <param name="paged">Whether to use the paged presenter.</param>
    /// <returns>The point in editor coordinates.</returns>
    /// <exception cref="InvalidOperationException">The editor has no document input presenter.</exception>
    internal static Point GetLinkPoint(Editor editor, bool paged)
    {
        foreach (var child in editor.GetVisualDescendants())
        {
            if (paged && child is PagedDocumentPresenter pages)
            {
                var caret = pages.GetDocumentCaretRect(0);
                return pages.TranslatePoint(new(caret.X + CharacterInset, caret.Y + (caret.Height * HalfHeight)), editor)!.Value;
            }

            if (!paged && child is FormattedTextPresenter formatted)
            {
                var caret = formatted.GetDocumentCaretRect(0);
                return formatted.TranslatePoint(new(caret.X + CharacterInset, caret.Y + (caret.Height * HalfHeight)), editor)!.Value;
            }

            if (!paged && child is NativeTextPresenter text)
            {
                var caret = text.TextLayout.HitTestTextPosition(0);
                return text.TranslatePoint(new(caret.X + CharacterInset, caret.Y + (caret.Height * HalfHeight)), editor)!.Value;
            }
        }

        throw new InvalidOperationException("No document input presenter was found.");
    }

    /// <summary>Raises a deterministic routed pointer gesture.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="point">The press position.</param>
    /// <param name="modifiers">The key modifiers.</param>
    /// <param name="movement">The release displacement.</param>
    /// <param name="inputSource">The composed control receiving input.</param>
    internal static void Click(Editor editor, Point point, KeyModifiers modifiers, double movement, Control? inputSource = null)
    {
        inputSource ??= editor;
        var pointer = new Pointer(1, PointerType.Mouse, true);
        inputSource.RaiseEvent(new PointerPressedEventArgs(
            inputSource,
            pointer,
            editor,
            point,
            0,
            new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed),
            modifiers));
        inputSource.RaiseEvent(new PointerReleasedEventArgs(
            inputSource,
            pointer,
            editor,
            new(point.X + movement, point.Y),
            0,
            new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased),
            modifiers,
            MouseButton.Left));
    }

    /// <summary>Fails to open every address.</summary>
    /// <param name="problem">The failure.</param>
    internal sealed class FailingEditor(Exception problem) : Editor
    {
        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(Editor);

        /// <inheritdoc/>
        protected override Task<bool> LaunchHyperlinkAsync(Uri address) => Task.FromException<bool>(problem);
    }

    /// <summary>Records platform launch requests without opening a browser during tests.</summary>
    internal sealed class RecordingEditor : Editor
    {
        /// <summary>Gets or sets the last launched address.</summary>
        public Uri? LaunchedAddress { get; set; }

        /// <summary>Gets the number of platform launch requests.</summary>
        public int LaunchCount { get; private set; }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(Editor);

        /// <inheritdoc/>
        protected override Task<bool> LaunchHyperlinkAsync(Uri address)
        {
            LaunchedAddress = address;
            LaunchCount++;
            return Task.FromResult(true);
        }
    }
}
