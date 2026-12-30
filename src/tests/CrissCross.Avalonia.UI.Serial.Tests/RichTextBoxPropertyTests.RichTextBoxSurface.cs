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
using static CrissCross.Avalonia.UI.Tests.RichTextBoxSurfacePropertyFixtures;
using Pointer = Avalonia.Input.Pointer;
using Size = Avalonia.Size;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxPropertyTests
{
    /// <summary>Checks each formatting command, by method and by command, formats the selected word and no other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FormattingCommands_FormatTheSelectedWord()
    {
        Gen.Select(Gen.Int[0, WordCount - 1], Gen.Int[0, Formats - 1], Gen.Int[SmallestSize, LargestSize], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (word, format, size, isCommand, isReadOnly) =>
            {
                var editor = new RichTextBox();
                editor.SetPlainText(RichTextBoxSurfacePropertyFixtures.Words);
                editor.Select(word * WordStride, WordLength);
                var formatted = new List<TextFormatType>();
                var changes = 0;
                editor.FormattingApplied += (_, e) => formatted.Add(e.FormatType);
                editor.TextChanged += (_, _) => changes++;
                editor.IsReadOnly = isReadOnly;
                var colour = Color.FromRgb((byte)size, 1, 1);
                Format(editor, format, size, colour, isCommand);
                if (isReadOnly || !editor.CanApplyFormatting)
                {
                    return isReadOnly && changes == 0 && formatted.Count == 0 && editor.Html == RichTextBoxSurfacePropertyFixtures.Words;
                }

                for (var index = 0; index < RichTextBoxSurfacePropertyFixtures.Words.Length; index++)
                {
                    var isSelected = index >= word * WordStride && index < (word * WordStride) + WordLength;
                    if (Has(SegmentAt(editor, index), format, size, colour) != isSelected)
                    {
                        return false;
                    }
                }

                return changes == 1 && editor.PlainText == RichTextBoxSurfacePropertyFixtures.Words;
            },
            iter: RichTextBoxSurfacePropertyFixtures.Samples * Formats,
            threads: 1);

        await Assert.That(new RichTextBox().ToggleBoldCommand.CanExecute(null)).IsTrue();
    }

    /// <summary>Checks a document saved to a stream and loaded from it again has the same text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task SavedDocument_LoadsWithTheSameText()
    {
        var formats = Gen.OneOf(
            Gen.Const(RichTextDataFormat.Html),
            Gen.Const(RichTextDataFormat.Rtf),
            Gen.Const(RichTextDataFormat.Docx),
            Gen.Const(RichTextDataFormat.PlainText));

        Gen.Select(Letters.Array[1, WordCount], formats, Gen.Bool, Drawn.Of).Sample(
            static (words, format, isShort) =>
            {
                var editor = new RichTextBox();
                var text = string.Join(' ', words);
                editor.SetPlainText(text);
                var copy = new RichTextBox();
                using var stream = new MemoryStream();
                if (isShort)
                {
                    editor.Save(stream);
                    var saved = stream.ToArray();
                    using var encoded = new MemoryStream();
                    editor.Save(encoded, Encoding.UTF8);
                    using var first = new MemoryStream(saved);
                    copy.Load(first);
                    var isLoaded = copy.PlainText == text;
                    copy.Clear();
                    using var second = new MemoryStream(saved);
                    copy.Load(second, Encoding.UTF8);
                    return isLoaded && copy.PlainText == text && encoded.ToArray().AsSpan().SequenceEqual(saved) && editor.ShouldSerializeDocument();
                }

                editor.Save(stream, format);
                using var written = new MemoryStream(stream.ToArray());
                copy.Load(written, format);
                return copy.PlainText.TrimEnd('\r', '\n') == text;
            },
            iter: RichTextBoxSurfacePropertyFixtures.Samples * WordCount,
            threads: 1);

        await Assert.That(new RichTextBox().ShouldSerializeDocument()).IsFalse();
    }

    /// <summary>Checks text cut or copied to the clipboard is what is pasted back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Task Clipboard_PastesWhatWasTaken() =>
        Gen.Select(Letters, Letters, Gen.Bool, Drawn.Of).SampleAsync(
            static async (first, second, isCut) =>
            {
                var clipboard = new RichTextMemoryClipboardAdapter();
                var editor = new RichTextBox { ClipboardAdapter = clipboard };
                editor.SetPlainText(first + second);
                editor.Select(0, first.Length);
                if (isCut)
                {
                    await editor.CutToClipboardAsync();
                }
                else
                {
                    await editor.CopyToClipboardAsync();
                }

                var left = editor.PlainText;
                editor.Select(editor.PlainText.Length, 0);
                await editor.PasteFromClipboardAsync();
                return clipboard.PlainText == first
                    && left == (isCut ? second : first + second)
                    && editor.PlainText == left + first;
            },
            iter: RichTextBoxSurfacePropertyFixtures.Samples,
            threads: 1);

    /// <summary>Checks each item of the context menu is enabled when the editor can do what it names.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ContextMenu_FollowsTheEditor()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (isReadOnly, isSelected, isEmpty) =>
            {
                var editor = new RichTextBox { ClipboardAdapter = new RichTextMemoryClipboardAdapter() };
                editor.SetPlainText(isEmpty ? string.Empty : RichTextBoxSurfacePropertyFixtures.Words);
                editor.Select(0, isSelected ? WordLength : 0);
                editor.IsReadOnly = isReadOnly;
                var menu = editor.EnsureContextMenu();
                editor.RefreshContextMenuState();
                var hasSelection = isSelected && !isEmpty;
                return ReferenceEquals(menu, editor.EnsureContextMenu())
                    && ReferenceEquals(menu, editor.ContextMenu)
                    && IsEnabled(menu, "Copy") == hasSelection
                    && IsEnabled(menu, "Cut") == (hasSelection && !isReadOnly)
                    && IsEnabled(menu, "Bold") == !isReadOnly
                    && IsEnabled(menu, "Select All") == !isEmpty;
            },
            iter: RichTextBoxSurfacePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new RichTextBox().ContextMenu).IsNull();
    }

    /// <summary>Checks the pages of a shown editor follow its page settings and the length of its text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Pages_FollowTheSettingsAndTheText()
    {
        Gen.Select(Gen.Int[Smallest, RichTextBoxSurfacePropertyFixtures.Largest], Gen.Int[Smallest, RichTextBoxSurfacePropertyFixtures.Largest], Gen.Int[0, Formats], Drawn.Of).Sample(
            static (width, height, measure) =>
            {
                var editor = new RichTextBox { IsPageLayoutEnabled = true };
                _ = editor.SetValue(RichTextBox.PageSizeProperty, new(width, height));
                _ = editor.SetValue(RichTextBox.PagePaddingProperty, new(measure));
                _ = editor.SetValue(RichTextBox.PageSpacingProperty, measure);
                using var host = new ControlHost(editor);
                editor.SetPlainText(RichTextBoxSurfacePropertyFixtures.Words);
                global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
                host.Window.UpdateLayout();
                var shortCount = editor.PageCount;
                editor.SetHtml(string.Concat(Enumerable.Repeat($"<p>{RichTextBoxSurfacePropertyFixtures.Words}</p>", Many)));
                global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
                host.Window.UpdateLayout();
                return editor.PageSize == new Size(width, height)
                    && editor.PagePadding == new Thickness(measure)
                    && editor.PageSpacing.CompareTo(measure) == 0
                    && shortCount == 1
                    && editor.PageCount > 1
                    && editor.GetValue(RichTextBox.PageCountProperty) == editor.PageCount;
            },
            iter: RichTextBoxSurfacePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new RichTextBox().PageCount).IsEqualTo(0);
    }

    /// <summary>Checks typing, keys and focus reach the document through the editor's input methods.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Input_ChangesTheDocument()
    {
        Gen.Select(Letters, Letters, Gen.Bool, Drawn.Of).Sample(
            static (first, typed, isReadOnly) =>
            {
                var editor = new ProbeEditor { IsPageLayoutEnabled = true, ResourceLimits = ControlResourceLimits.Default };
                using var host = new ControlHost(editor);
                editor.SetPlainText(first);
                editor.IsReadOnly = isReadOnly;
                editor.Select(first.Length, 0);
                editor.GiveFocus();
                editor.Type(typed);
                var expected = isReadOnly ? first : first + typed;
                var isTyped = editor.PlainText == expected;
                editor.Press(Key.A, KeyModifiers.Control);
                var isAll = editor.SelectionStart == 0 && editor.SelectionEnd == expected.Length;
                editor.Press(Key.Back, KeyModifiers.None);
                return isTyped
                    && isAll
                    && editor.PlainText == (isReadOnly ? first : string.Empty)
                    && editor.Changed.Contains(RichTextBox.IsReadOnlyProperty) == isReadOnly
                    && editor.HasTemplate
                    && ReferenceEquals(editor.ResourceLimits, ControlResourceLimits.Default)
                    && editor.GetValue(RichTextBox.ResourceLimitsProperty) is not null
                    && editor.Peer() is RichTextBoxAutomationPeer;
            },
            iter: RichTextBoxSurfacePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new RichTextBox().ResourceLimits).IsNull();
    }

    /// <summary>Checks the pointer places the caret at the position that the editor reports for the point.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Pointer_SelectsFromThePointItIsPressedAt()
    {
        Gen.Select(Gen.Int[0, RichTextBoxSurfacePropertyFixtures.Words.Length], Gen.Int[0, RichTextBoxSurfacePropertyFixtures.Words.Length], Drawn.Of).Sample(
            static (from, to) =>
            {
                var editor = new ProbeEditor { IsPageLayoutEnabled = true };
                using var host = new ControlHost(editor);
                editor.SetPlainText(RichTextBoxSurfacePropertyFixtures.Words);
                global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
                host.Window.UpdateLayout();
                var start = editor.PointOf(from);
                var end = editor.PointOf(to);
                if (editor.GetPositionFromPoint(start, snapToText: true) is not { } first || editor.GetPositionFromPoint(end, snapToText: true) is not { } last)
                {
                    return false;
                }

                editor.PressPointer(host.Window, start);
                editor.MovePointer(host.Window, end);
                editor.ReleasePointer(host.Window, end);

                // A drag keeps its direction: the selection starts where the button went down.
                return first.Offset == from
                    && last.Offset == to
                    && editor.SelectionStart == from
                    && editor.SelectionEnd == to;
            },
            iter: RichTextBoxSurfacePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new RichTextBox().GetPositionFromPoint(default, snapToText: false)?.Offset).IsEqualTo(0);
    }

    /// <summary>Checks a header or footer is written into the document.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PageRegion_IsKeptInTheDocument()
    {
        Gen.Select(Letters, Gen.Int[0, 3], Gen.Bool, Drawn.Of).Sample(
            static (text, form, isFooter) =>
            {
                var editor = new RichTextBox();
                editor.SetPlainText(RichTextBoxSurfacePropertyFixtures.Words);
                switch (form)
                {
                    case 0:
                        {
                            editor.SetPageRegion(text);
                            isFooter = false;
                            break;
                        }

                    case 1:
                        {
                            editor.SetPageRegion(text, isFooter);
                            break;
                        }

                    default:
                        {
                            editor.SetPageRegion(text, isFooter, null);
                            break;
                        }
                }

                return editor.Html!.Contains($">{text}</", StringComparison.Ordinal)
                    && editor.Html.Contains(isFooter ? "footer" : "header", StringComparison.OrdinalIgnoreCase);
            },
            iter: RichTextBoxSurfacePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(static () => new RichTextBox().SetPageRegion(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks the events of the editor are raised for what changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Events_FollowTheChanges()
    {
        Gen.Select(Letters, Gen.Int[0, RichTextBoxSurfacePropertyFixtures.Words.Length], Drawn.Of).Sample(
            static (text, position) =>
            {
                var editor = new RichTextBox();
                var texts = 0;
                var selections = 0;
                var formats = 0;
                editor.AddHandler(RichTextBox.TextChangedEvent, (_, _) => texts++);
                editor.AddHandler(RichTextBox.SelectionChangedEvent, (_, _) => selections++);
                editor.AddHandler(RichTextBox.FormattingAppliedEvent, (_, _) => formats++);
                editor.SetPlainText(text);
                var isChanged = texts == 1;
                editor.SetPlainText(text);
                var isSame = texts == 1;
                editor.Select(position, 1);
                var isSelected = selections > 0;
                editor.SelectAll();
                editor.ToggleItalic();
                return isChanged && isSame && isSelected && formats == 1;
            },
            iter: RichTextBoxSurfacePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(RichTextBox.TextChangedEvent.Name).IsEqualTo(nameof(RichTextBox.TextChanged));
    }
}
