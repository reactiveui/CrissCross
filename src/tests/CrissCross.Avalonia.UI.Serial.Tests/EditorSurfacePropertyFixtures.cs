// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using RichTextBox = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using RichTextBox = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif
using Button = Avalonia.Controls.Button;
using TopLevel = Avalonia.Controls.TopLevel;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the editor surface tests share.</summary>
internal static class EditorSurfacePropertyFixtures
{
    /// <summary>The number of samples of the properties which show a window.</summary>
    internal const int Samples = 30;

    /// <summary>The smallest font size.</summary>
    internal const int SmallestSize = 8;

    /// <summary>The largest font size.</summary>
    internal const int LargestSize = 40;

    /// <summary>The number of ways of formatting.</summary>
    internal const int Ways = 12;

    /// <summary>The ribbon button that inserts a page break.</summary>
    internal const string PageBreak = "Page break";

    /// <summary>Words of one to six letters.</summary>
    internal static readonly Gen<string> Word = Gen.String[Gen.Char['a', 'z'], 1, 6];

    /// <summary>Finds the segment drawing a position.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="index">The position.</param>
    /// <returns>The segment.</returns>
    internal static TextSegment SegmentAt(RichTextBox editor, int index)
    {
        foreach (var segment in editor.Document.Segments)
        {
            if (index >= segment.StartIndex && index < segment.EndIndex)
            {
                return segment;
            }
        }

        return editor.Document.Segments[^1];
    }

    /// <summary>Formats the second of two words.</summary>
    /// <param name="first">The word left alone.</param>
    /// <param name="second">The word formatted.</param>
    /// <param name="way">The way of formatting.</param>
    /// <param name="size">A font size.</param>
    /// <param name="argb">A colour.</param>
    /// <returns><see langword="true"/> when only the second changed.</returns>
    internal static bool Formats(string first, string second, int way, int size, uint argb)
    {
        var editor = new ExposedEditor();
        using ControlHost host = new(editor);
        editor.SetPlainText($"{first} {second}");
        var selections = 0;
        editor.SelectionChanged += (_, _) => selections++;
        editor.Select(first.Length + 1, second.Length);
        var colour = Color.FromUInt32(argb | 0xFF000000U);
        var isRun = Apply(editor, way, size, colour);
        var changed = SegmentAt(editor, first.Length + 1);
        var kept = SegmentAt(editor, 0);
        var isText = editor.Document.PlainText == (way == Ways - 1 ? $"{first} new" : $"{first} {second}");
        return Every.One(
            isRun && isText && IsApplied(changed, way, size, colour),
            !kept.IsBold && !kept.IsUnderline && !kept.IsStrikethrough,
            kept.FontSize is null && kept.Foreground is null && kept.Background is null,
            selections > 0,
            editor.Templates == 1 && editor.Changes > 0);
    }

    /// <summary>Applies one way of formatting.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="way">The way.</param>
    /// <param name="size">A font size.</param>
    /// <param name="colour">A colour.</param>
    /// <returns><see langword="true"/> once applied.</returns>
    internal static bool Apply(RichTextBox editor, int way, int size, Color colour)
    {
        Action[] ways =
        [
            editor.ToggleBold,
            editor.ToggleUnderline,
            editor.ToggleStrikethrough,
            () => editor.SetSelectionFontFamily("Consolas"),
            () => editor.SetSelectionFontSize(size),
            () => editor.SetSelectionForeground(colour),
            () => editor.SetSelectionHighlight(colour),
            () => editor.ToggleBoldCommand.Execute(null),
            () => editor.ToggleItalicCommand.Execute(null),
            () => editor.ToggleUnderlineCommand.Execute(null),
            () => editor.ToggleStrikethroughCommand.Execute(null),
            () => editor.ReplaceSelectionWithHtml("new"),
        ];
        return Every.Ran(ways[way]);
    }

    /// <summary>Compares a segment with what a way of formatting should leave.</summary>
    /// <param name="segment">The segment.</param>
    /// <param name="way">The way.</param>
    /// <param name="size">The font size asked for.</param>
    /// <param name="colour">The colour asked for.</param>
    /// <returns><see langword="true"/> when it matches.</returns>
    internal static bool IsApplied(TextSegment segment, int way, int size, Color colour)
    {
        Func<bool>[] checks =
        [
            () => segment.IsBold,
            () => segment.IsUnderline,
            () => segment.IsStrikethrough,
            () => segment.FontFamily?.Name == "Consolas",
            () => segment.FontSize is { } held && Math.Abs(held - size) < 1,
            () => (segment.Foreground as ISolidColorBrush)?.Color == colour,
            () => (segment.Background as ISolidColorBrush)?.Color == colour,
            () => segment.IsBold,
            () => segment.IsItalic,
            () => segment.IsUnderline,
            () => segment.IsStrikethrough,
            () => segment.Text.Contains("new", StringComparison.Ordinal),
        ];
        return checks[way]();
    }

    /// <summary>Reads and changes a document through its peer.</summary>
    /// <param name="first">The first word.</param>
    /// <param name="second">The second word.</param>
    /// <param name="isReadOnly">Whether the editor is read-only.</param>
    /// <param name="limit">The longest text asked for.</param>
    /// <returns><see langword="true"/> when the peer agrees with the editor.</returns>
    internal static bool Describes(string first, string second, bool isReadOnly, int limit)
    {
        var text = $"{first} {second}";
        var editor = new RichTextBox { Watermark = second };
        editor.SetPlainText(text);
        using ControlHost host = new(editor);
        var peer = new RichTextBoxAutomationPeer(editor);
        var moves = 0;
        peer.TextSelectionChanged += (_, _) => moves++;
        editor.IsReadOnly = isReadOnly;
        var whole = peer.DocumentRange;
        var isDescribed = Every.One(
            peer.IsReadOnly == isReadOnly && peer.Value == text,
            whole.Start == 0 && whole.End == text.Length,
            whole.GetText() == text && whole.GetText(limit) == (limit < 0 ? text : text[..Math.Min(limit, text.Length)]),
            peer.GetAutomationControlType() == AutomationControlType.Edit,
            peer.GetClassName() == nameof(RichTextBox) && peer.GetPlaceholderText() == second,
            peer.GetChildren().Count == 1);
        var word = peer.GetRange(first.Length + 1, second.Length);
        word.Select();
        word.ScrollIntoView();
        word.ScrollIntoView(false);
        var selection = peer.SelectionRange;
        var rectangle = word.GetBoundingRectangles()[0];
        Visual root = TopLevel.GetTopLevel(editor)!;
        var local = root.TranslatePoint(new(rectangle.X + 1, rectangle.Center.Y), editor)!.Value;
        var found = peer.RangeFromPoint(new(rectangle.X + 1, rectangle.Center.Y));
        var isSelected = Every.One(selection.GetText() == second, editor.SelectedText == second, moves > 0, local.X >= 0);
        return isDescribed && isSelected && found.Start == found.End && Writes(peer, editor, first, isReadOnly);
    }

    /// <summary>Sets the whole value through the peer.</summary>
    /// <param name="peer">The peer.</param>
    /// <param name="editor">The editor.</param>
    /// <param name="value">The new value.</param>
    /// <param name="isReadOnly">Whether writing should be refused.</param>
    /// <returns><see langword="true"/> when written or refused.</returns>
    internal static bool Writes(RichTextBoxAutomationPeer peer, RichTextBox editor, string value, bool isReadOnly)
    {
        try
        {
            peer.SetValue(value);
        }
        catch (InvalidOperationException)
        {
            return isReadOnly;
        }

        return !isReadOnly && editor.Document.PlainText == value && peer.Value == value;
    }

    /// <summary>Shows a ribbon and changes what its editor allows.</summary>
    /// <param name="isReadOnly">Whether the editor starts read-only.</param>
    /// <param name="isLater">The value set while shown.</param>
    /// <returns><see langword="true"/> when the buttons follow.</returns>
    internal static bool Offers(bool isReadOnly, bool isLater)
    {
        var editor = new RichTextBox { IsReadOnly = isReadOnly };
        var ribbon = new RichTextEditorRibbon { Editor = editor };
        using ControlHost host = new(ribbon);
        var wasOffered = IsOffered(ribbon, PageBreak) == !isReadOnly;
        editor.IsReadOnly = isLater;
        var isFollowed = IsOffered(ribbon, PageBreak) == !isLater;
        var isDetached = host.Detach(ribbon);
        editor.IsReadOnly = !isLater;

        // Out of the window it no longer listens, and attaching again reads the editor afresh.
        var isLeft = IsOffered(ribbon, PageBreak) == !isLater;
        var isAttached = host.Attach(ribbon);
        return Every.One(wasOffered, isFollowed, isDetached && isAttached, isLeft, IsOffered(ribbon, PageBreak) == isLater);
    }

    /// <summary>Determines whether a ribbon button is enabled.</summary>
    /// <param name="ribbon">The ribbon.</param>
    /// <param name="label">The button's label.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    internal static bool IsOffered(RichTextEditorRibbon ribbon, string label)
    {
        foreach (var child in global::Avalonia.LogicalTree.LogicalExtensions.GetLogicalDescendants(ribbon))
        {
            if (child is Button button && Equals(button.Content, label))
            {
                return button.IsEnabled;
            }
        }

        return false;
    }

    /// <summary>An editor which counts its templates and changes, and shows how it launches links.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedEditor: {Templates}")]
    internal sealed class ExposedEditor : RichTextBox
    {
        /// <summary>Gets the templates applied.</summary>
        internal int Templates { get; private set; }

        /// <summary>Gets the changes of property.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(RichTextBox);

        /// <summary>Asks the editor itself to launch an address.</summary>
        /// <param name="address">The address.</param>
        /// <returns>Whether it was launched.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal Task<bool> Launch(Uri address) => base.LaunchHyperlinkAsync(address);

        /// <inheritdoc/>
        protected override Task<bool> LaunchHyperlinkAsync(Uri address) => Task.FromResult(false);

        /// <inheritdoc/>
        protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
        {
            if (e is not null)
            {
                Templates++;
            }

            base.OnApplyTemplate(e!);
        }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == SelectionStartProperty || change.Property == SelectionEndProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }
}
