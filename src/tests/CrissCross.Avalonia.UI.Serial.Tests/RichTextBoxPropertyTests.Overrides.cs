// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using Library = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using Library = CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxPropertyTests
{
    /// <summary>Checks a template with none of the expected parts can be applied again and again.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnApplyTemplate_CopesWithATemplateWithoutParts() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.RichTextBox
                {
                    Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<Library.RichTextBox>(static (_, _) => new global::Avalonia.Controls.Border()),
                };
                using var host = new ControlHost(control);
                control.Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<Library.RichTextBox>(static (_, _) => new global::Avalonia.Controls.Panel());
                control.Width = pick;
                control.ApplyTemplate();
                return control.IsLoaded && Math.Abs(control.Width - pick) < double.Epsilon;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet1() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.RichTextBox();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.RichTextBox.TextProperty,
                        static held => held.Text,
                        static (held, value) => held.Text = value,
                        $"value {pick}"),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.AcceptsReturnProperty,
                        static held => held.AcceptsReturn,
                        static (held, value) => held.AcceptsReturn = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.AcceptsTabProperty,
                        static held => held.AcceptsTab,
                        static (held, value) => held.AcceptsTab = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.IsReadOnlyProperty,
                        static held => held.IsReadOnly,
                        static (held, value) => held.IsReadOnly = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.IsTextSelectionEnabledProperty,
                        static held => held.IsTextSelectionEnabled,
                        static (held, value) => held.IsTextSelectionEnabled = value,
                        Registration.Flag(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet2() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.RichTextBox();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.RichTextBox.TextWrappingProperty,
                        static held => held.TextWrapping,
                        static (held, value) => held.TextWrapping = value,
                        Registration.Choice<TextWrapping>(pick)),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.HorizontalScrollBarVisibilityProperty,
                        static held => held.HorizontalScrollBarVisibility,
                        static (held, value) => held.HorizontalScrollBarVisibility = value,
                        Registration.Choice<ScrollBarVisibility>(pick)),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.VerticalScrollBarVisibilityProperty,
                        static held => held.VerticalScrollBarVisibility,
                        static (held, value) => held.VerticalScrollBarVisibility = value,
                        Registration.Choice<ScrollBarVisibility>(pick)),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.CaretBrushProperty,
                        static held => held.CaretBrush,
                        static (held, value) => held.CaretBrush = value,
                        Registration.Brush(pick)),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.SelectionBrushProperty,
                        static held => held.SelectionBrush,
                        static (held, value) => held.SelectionBrush = value,
                        Registration.Brush(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet3() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.RichTextBox();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.RichTextBox.WatermarkProperty,
                        static held => held.Watermark,
                        static (held, value) => held.Watermark = value,
                        $"value {pick}"),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.IsFormattingEnabledProperty,
                        static held => held.IsFormattingEnabled,
                        static (held, value) => held.IsFormattingEnabled = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.IsDocumentEnabledProperty,
                        static held => held.IsDocumentEnabled,
                        static (held, value) => held.IsDocumentEnabled = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.IsDragDropEnabledProperty,
                        static held => held.IsDragDropEnabled,
                        static (held, value) => held.IsDragDropEnabled = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.EditModeProperty,
                        static held => held.EditMode,
                        static (held, value) => held.EditMode = value,
                        Registration.Choice<Library.RichTextEditMode>(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet4() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.RichTextBox();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.RichTextBox.IsRichClipboardEnabledProperty,
                        static held => held.IsRichClipboardEnabled,
                        static (held, value) => held.IsRichClipboardEnabled = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.IsImagePasteEnabledProperty,
                        static held => held.IsImagePasteEnabled,
                        static (held, value) => held.IsImagePasteEnabled = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.IsImageDropEnabledProperty,
                        static held => held.IsImageDropEnabled,
                        static (held, value) => held.IsImageDropEnabled = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.MaxDroppedTextFileBytesProperty,
                        static held => held.MaxDroppedTextFileBytes,
                        static (held, value) => held.MaxDroppedTextFileBytes = value,
                        (long)pick),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.ResourceLimitsProperty,
                        static held => held.ResourceLimits,
                        static (held, value) => held.ResourceLimits = value,
                        Registration.Part<ControlResourceLimits>()));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet5() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.RichTextBox();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.RichTextBox.SelectionStartProperty,
                        static held => held.SelectionStart,
                        static (held, value) => held.SelectionStart = value,
                        0),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.SelectionEndProperty,
                        static held => held.SelectionEnd,
                        static (held, value) => held.SelectionEnd = value,
                        0),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.CaretIndexProperty,
                        static held => held.CaretIndex,
                        static (held, value) => held.CaretIndex = value,
                        0),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.IsPageLayoutEnabledProperty,
                        static held => held.IsPageLayoutEnabled,
                        static (held, value) => held.IsPageLayoutEnabled = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.PageSizeProperty,
                        static held => held.PageSize,
                        static (held, value) => held.PageSize = value,
                        new(pick, pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet6() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.RichTextBox();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.RichTextBox.PagePaddingProperty,
                        static held => held.PagePadding,
                        static (held, value) => held.PagePadding = value,
                        new(pick)),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.PageSpacingProperty,
                        static held => held.PageSpacing,
                        static (held, value) => held.PageSpacing = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.TrackChangesProperty,
                        static held => held.TrackChanges,
                        static (held, value) => held.TrackChanges = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.RichTextBox.RevisionAuthorProperty,
                        static held => held.RevisionAuthor,
                        static (held, value) => held.RevisionAuthor = value,
                        $"value {pick}"));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
