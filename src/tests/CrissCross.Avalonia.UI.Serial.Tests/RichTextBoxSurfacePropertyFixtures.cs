// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using Pointer = Avalonia.Input.Pointer;
using Size = Avalonia.Size;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box surface tests share.</summary>
internal static class RichTextBoxSurfacePropertyFixtures
{
    /// <summary>The number of values each property is given.</summary>
    internal const int Samples = 20;

    /// <summary>The number of words in the text that is formatted.</summary>
    internal const int WordCount = 3;

    /// <summary>The length of each word and the space after it.</summary>
    internal const int WordStride = 4;

    /// <summary>The length of each word.</summary>
    internal const int WordLength = 3;

    /// <summary>The number of formats that can be applied.</summary>
    internal const int Formats = 8;

    /// <summary>The smallest size set on a selection.</summary>
    internal const int SmallestSize = 6;

    /// <summary>The largest size set on a selection.</summary>
    internal const int LargestSize = 60;

    /// <summary>The largest page measure.</summary>
    internal const int Largest = 900;

    /// <summary>The smallest page measure.</summary>
    internal const int Smallest = 200;

    /// <summary>The number of paragraphs that fill more than one page.</summary>
    internal const int Many = 80;

    /// <summary>The text that is formatted.</summary>
    internal const string Words = "one two six";

    /// <summary>The font set on a selection.</summary>
    internal const string Font = "Consolas";

    /// <summary>Words of letters.</summary>
    internal static readonly Gen<string> Letters = Gen.String[Gen.Char['a', 'z'], 1, Formats];

    /// <summary>Applies one format to the selection.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="format">The format.</param>
    /// <param name="size">The font size.</param>
    /// <param name="colour">The colour.</param>
    /// <param name="isCommand">Whether to use the command rather than the method.</param>
    internal static void Format(RichTextBox editor, int format, double size, Color colour, bool isCommand)
    {
        Drawn<Action, System.Windows.Input.ICommand, object?>[] ways =
        [
            new(editor.ToggleBold, editor.ToggleBoldCommand, null),
            new(editor.ToggleItalic, editor.ToggleItalicCommand, null),
            new(editor.ToggleUnderline, editor.ToggleUnderlineCommand, null),
            new(editor.ToggleStrikethrough, editor.ToggleStrikethroughCommand, null),
            new(() => editor.SetSelectionFontFamily(Font), editor.SetFontFamilyCommand, Font),
            new(() => editor.SetSelectionFontSize(size), editor.SetFontSizeCommand, size),
            new(() => editor.SetSelectionForeground(colour), editor.SetForegroundCommand, colour),
            new(() => editor.SetSelectionHighlight(colour), editor.SetHighlightCommand, colour),
        ];
        var (method, command, parameter) = ways[format];
        if (isCommand)
        {
            if (command.CanExecute(parameter))
            {
                command.Execute(parameter);
            }
        }
        else
        {
            method();
        }
    }

    /// <summary>Determines whether a segment has a format.</summary>
    /// <param name="segment">The segment.</param>
    /// <param name="format">The format.</param>
    /// <param name="size">The font size.</param>
    /// <param name="colour">The colour.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    internal static bool Has(TextSegment segment, int format, double size, Color colour)
    {
        bool[] has =
        [
            segment.FontWeight == FontWeight.Bold,
            segment.FontStyle == FontStyle.Italic,
            Draws(segment, TextDecorationLocation.Underline),
            Draws(segment, TextDecorationLocation.Strikethrough),
            segment.FontFamily?.Name == Font,
            segment.FontSize is { } found && found.CompareTo(size) == 0,
            (segment.Foreground as ISolidColorBrush)?.Color == colour,
            (segment.Background as ISolidColorBrush)?.Color == colour,
        ];
        return has[format];
    }

    /// <summary>Determines whether a segment has a line of a kind.</summary>
    /// <param name="segment">The segment.</param>
    /// <param name="location">Where the line is.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    internal static bool Draws(TextSegment segment, TextDecorationLocation location)
    {
        foreach (var decoration in segment.TextDecorations ?? [])
        {
            if (decoration.Location == location)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Finds the segment that draws a character.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="index">The position of the character.</param>
    /// <returns>The segment.</returns>
    internal static TextSegment SegmentAt(RichTextBox editor, int index)
    {
        var passed = 0;
        foreach (var segment in editor.Document.Segments)
        {
            passed += segment.Text.Length;
            if (index < passed)
            {
                return segment;
            }
        }

        return editor.Document.Segments[^1];
    }

    /// <summary>Determines whether the menu item with a header is enabled.</summary>
    /// <param name="menu">The menu.</param>
    /// <param name="header">The header.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    internal static bool IsEnabled(global::Avalonia.Controls.ContextMenu menu, string header)
    {
        foreach (var item in menu.Items)
        {
            if (item is global::Avalonia.Controls.MenuItem menuItem && menuItem.Header?.ToString() == header)
            {
                return menuItem.IsEnabled;
            }
        }

        return false;
    }

    /// <summary>An editor that lets a test call what only a subclass can.</summary>
    [System.Diagnostics.DebuggerDisplay("ProbeEditor: {Changed.Count}")]
    internal sealed class ProbeEditor : RichTextBox
    {
        /// <summary>The pointer used for presses.</summary>
        private static readonly Pointer Mouse = new(Pointer.GetNextFreeId(), PointerType.Mouse, true);

        /// <summary>Gets the properties that have changed.</summary>
        internal HashSet<AvaloniaProperty> Changed { get; } = [];

        /// <summary>Gets a value indicating whether the template was applied.</summary>
        internal bool HasTemplate { get; private set; }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(RichTextBox);

        /// <summary>Gives the editor the focus.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void GiveFocus() => OnGotFocus(new(InputElement.GotFocusEvent));

        /// <summary>Types text.</summary>
        /// <param name="text">The text.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Type(string text) => OnTextInput(new() { RoutedEvent = InputElement.TextInputEvent, Source = this, Text = text });

        /// <summary>Presses a key.</summary>
        /// <param name="key">The key.</param>
        /// <param name="modifiers">The modifier keys.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Press(Key key, KeyModifiers modifiers) =>
            OnKeyDown(new() { RoutedEvent = InputElement.KeyDownEvent, Source = this, Key = key, KeyModifiers = modifiers });

        /// <summary>Gets the automation peer.</summary>
        /// <returns>The peer.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal AutomationPeer Peer() => OnCreateAutomationPeer();

        /// <summary>Gets the point, in the editor, of the start of a character.</summary>
        /// <param name="position">The position in the document.</param>
        /// <returns>The point.</returns>
        internal Point PointOf(int position)
        {
            var peer = (RichTextBoxAutomationPeer)Peer();
            var rectangle = peer.GetRange(Math.Min(position, Document.Length - 1), 1).GetBoundingRectangles()[0];
            var x = position < Document.Length ? rectangle.X + 1 : rectangle.Right - 1;
            return ((Visual)TopLevel.GetTopLevel(this)!).TranslatePoint(new(x, rectangle.Center.Y), this)!.Value;
        }

        /// <summary>Presses the left button.</summary>
        /// <param name="window">The window.</param>
        /// <param name="point">The point in the editor.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void PressPointer(global::Avalonia.Controls.Window window, Point point) => OnPointerPressed(new(
            this,
            Mouse,
            window,
            this.TranslatePoint(point, window)!.Value,
            0,
            new(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed),
            KeyModifiers.None));

        /// <summary>Moves the pointer with the button held.</summary>
        /// <param name="window">The window.</param>
        /// <param name="point">The point in the editor.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void MovePointer(global::Avalonia.Controls.Window window, Point point) => OnPointerMoved(new(
            InputElement.PointerMovedEvent,
            this,
            Mouse,
            window,
            this.TranslatePoint(point, window)!.Value,
            0,
            new(RawInputModifiers.LeftMouseButton, PointerUpdateKind.Other),
            KeyModifiers.None));

        /// <summary>Releases the left button.</summary>
        /// <param name="window">The window.</param>
        /// <param name="point">The point in the editor.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void ReleasePointer(global::Avalonia.Controls.Window window, Point point) => OnPointerReleased(new(
            this,
            Mouse,
            window,
            this.TranslatePoint(point, window)!.Value,
            0,
            new(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased),
            KeyModifiers.None,
            MouseButton.Left));

        /// <inheritdoc/>
        protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
        {
            HasTemplate = true;
            base.OnApplyTemplate(e);
        }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            _ = Changed?.Add(change.Property);
            base.OnPropertyChanged(change);
        }
    }
}
