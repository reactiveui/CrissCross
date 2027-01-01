// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Contains the display, drag and drop and hit testing members of <see cref="RichTextBox"/>.</summary>
public partial class RichTextBox
{
    /// <summary>Refreshes the document in the formatted and paged views, then updates the display mode.</summary>
    private void UpdateFormattedPresenter()
    {
        if (_state.FormattedPresenter is null)
        {
            return;
        }

        Document.RefreshIfChanged();

        // Assigning another document builds the content at once. The same document is built again only when it is shown.
        var nextIsFormattedViewStale = ReferenceEquals(_state.FormattedPresenter.Document, Document);
        _state = _state with { IsFormattedViewStale = nextIsFormattedViewStale };
        _state.FormattedPresenter.Document = Document;
        if (_state.ImageOverlay is not null)
        {
            _state.ImageOverlay.Children.Clear();
            _state.ImageOverlay.IsVisible = false;
        }

        if (_state.PagedPresenter is not null)
        {
            _state.PagedPresenter.Document = Document;
            _state.PagedPresenter.PageSize = PageSize;
            _state.PagedPresenter.PagePadding = PagePadding;
            _state.PagedPresenter.PageSpacing = PageSpacing;
            _state.PagedPresenter.DefaultFontSize = FontSize;
            _state.PagedPresenter.DefaultFontFamily = FontFamily;
            _state.PagedPresenter.RefreshDocument();
            UpdatePageSelection();
        }

        UpdateDisplayMode();
    }

    /// <summary>Shows the view that matches the layout setting, edit mode and focus, and brings the formatted view up to date if it is shown.</summary>
    private void UpdateDisplayMode()
    {
        ShowViews();
        if (!_state.IsFormattedViewStale || IsPageLayoutEnabled || _state.FormattedPresenter is not { IsVisible: true } presenter)
        {
            return;
        }

        _state = _state with { IsFormattedViewStale = false };
        presenter.UpdateInlines();
    }

    /// <summary>Shows the paged view, the editing view or the formatted view to match the layout setting, edit mode and focus.</summary>
    private void ShowViews()
    {
        if (_state.PageScrollViewer is not null)
        {
            _state.PageScrollViewer.IsVisible = IsPageLayoutEnabled;
        }

        if (IsPageLayoutEnabled && _state.PagedPresenter is not null)
        {
            if (_state.EditingTextBox is not null)
            {
                _state.EditingTextBox.IsVisible = false;
            }

            if (_state.DisplayScrollViewer is not null)
            {
                _state.DisplayScrollViewer.IsVisible = false;
            }

            UpdatePageSelection();
            return;
        }

        _state.DisplayScrollViewer?.SetCurrentValue(IsVisibleProperty, true);
        if (_state.EditingTextBox is null || _state.FormattedPresenter is null)
        {
            return;
        }

        var showEditing = ShouldShowEditingSurface();
        var showRichEditingSurface = showEditing && ContainsImageSegment();
        UpdateEditingSurface(showEditing, showRichEditingSurface);
        UpdateFormattedSurface(showEditing, showRichEditingSurface);
    }

    /// <summary>Determines whether the current document contains an image segment.</summary>
    /// <returns><see langword="true"/> when the document contains an image.</returns>
    private bool ContainsImageSegment()
    {
        var segments = Document.Segments;
        for (var index = 0; index < segments.Count; index++)
        {
            var segment = segments[index];
            if (segment.IsImage)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Applies state to the editable text surface.</summary>
    /// <param name="showEditing">Whether editing is active.</param>
    /// <param name="showRichEditingSurface">Whether formatted content overlays the editor.</param>
    private void UpdateEditingSurface(bool showEditing, bool showRichEditingSurface)
    {
        // Both surfaces are updated only when the template has a text box and a presenter.
        _state.EditingTextBox!.IsVisible = showEditing;
        _state.EditingTextBox.IsHitTestVisible = showEditing;
        _state.EditingTextBox.Opacity = showEditing ? 1 : 0;
        _state.EditingTextBox.Foreground = showRichEditingSurface ? Brushes.Transparent : Foreground;
    }

    /// <summary>Applies state to the formatted text and image surfaces.</summary>
    /// <param name="showEditing">Whether editing is active.</param>
    /// <param name="showRichEditingSurface">Whether formatted content overlays the editor.</param>
    private void UpdateFormattedSurface(bool showEditing, bool showRichEditingSurface)
    {
        _state.FormattedPresenter!.IsVisible = !showEditing || showRichEditingSurface;
        _state.FormattedPresenter.IsHitTestVisible = !showEditing && IsDocumentEnabled;
        _state.ImageOverlay?.SetCurrentValue(IsVisibleProperty, false);
        _state.DisplayScrollViewer?.SetCurrentValue(IsHitTestVisibleProperty, !showEditing && IsDocumentEnabled);
    }

    /// <summary>Determines whether the composed text input surface should be active.</summary>
    /// <returns><see langword="true"/> when the editing surface should be shown.</returns>
    private bool ShouldShowEditingSurface() =>
        EditMode switch
        {
            RichTextEditMode.Edit => true,
            RichTextEditMode.Display => false,
            _ => _state.EditingTextBox!.IsFocused || IsFocused,
        };

    /// <summary>Shows whether the dragged data can be dropped. An event that is already handled is ignored.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The drag event data.</param>
    private void OnDragOver(object? sender, DragEventArgs e)
    {
        if (e.Handled)
        {
            return;
        }

        e.DragEffects = CanAcceptDropData(e.DataTransfer) ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    /// <summary>Moves the caret to the drop point and inserts the dropped data.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The drag event data.</param>
    private async void OnDrop(object? sender, DragEventArgs e)
    {
        if (e.Handled)
        {
            return;
        }

        // The event goes on to the parents as soon as this method waits for a file.
        e.Handled = true;
        if (!CanAcceptDropData(e.DataTransfer))
        {
            e.DragEffects = DragDropEffects.None;
            return;
        }

        e.DragEffects = DragDropEffects.Copy;
        MoveSelectionToDropPoint(e.GetPosition(this));
        if (await TryInsertDropDataAsync(e.DataTransfer))
        {
            return;
        }

        e.DragEffects = DragDropEffects.None;
    }

    /// <summary>Determines whether the editor can accept dragged data.</summary>
    /// <param name="dataTransfer">The dragged data.</param>
    /// <returns><see langword="true"/> for text, a supported text file, or a supported image when image drop is enabled, and the control can be edited.</returns>
    private bool CanAcceptDropData(IDataTransfer dataTransfer)
    {
        if (!IsDragDropEnabled || IsReadOnlyInternal)
        {
            return false;
        }

        // A drag only asks whether there is text, so it is not read here.
        if (!string.IsNullOrWhiteSpace(dataTransfer.TryGetText()))
        {
            return true;
        }

        foreach (var file in dataTransfer.TryGetFiles() ?? [])
        {
            if (file is not IStorageFile)
            {
                continue;
            }

            var path = RichTextHelpers.GetStorageItemPath(file);
            if (RichTextHelpers.IsSupportedImagePath(path) ? IsImageDropEnabled : RichTextHelpers.IsSupportedTextFilePath(path))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Inserts dropped files, or dropped text when there are no files.</summary>
    /// <param name="dataTransfer">The dropped data.</param>
    /// <returns>A task that gives <see langword="true"/> when at least one item was inserted.</returns>
    private async Task<bool> TryInsertDropDataAsync(IDataTransfer dataTransfer)
    {
        var files = dataTransfer.TryGetFiles();
        if (files is { Length: > 0 })
        {
            var inserted = false;
            foreach (var file in files)
            {
                if (file is IStorageFile storageFile && await TryDropStorageFileAsync(storageFile).ConfigureAwait(true))
                {
                    inserted = true;
                }
            }

            return inserted;
        }

        return TryDropText(dataTransfer.TryGetText());
    }

    /// <summary>Inserts a dropped image file or UTF-8 text file. A text file larger than <see cref="MaxDroppedTextFileBytes"/> is rejected.</summary>
    /// <param name="file">The dropped file.</param>
    /// <returns>A task that gives <see langword="true"/> when the content was inserted.</returns>
    private async Task<bool> TryDropStorageFileAsync(IStorageFile file)
    {
        var path = RichTextHelpers.GetStorageItemPath(file);
        if (RichTextHelpers.IsSupportedImagePath(path))
        {
            var imageSource = await RichTextHelpers.TryCreateImageSourceAsync(file, Limits.MaximumImageBytes).ConfigureAwait(true);
            return !string.IsNullOrWhiteSpace(imageSource) && TryDropImage(imageSource);
        }

        if (!RichTextHelpers.IsSupportedTextFilePath(path))
        {
            return false;
        }

        var text = await RichTextHelpers.TryReadTextAsync(
            async () => (await file.GetBasicPropertiesAsync().ConfigureAwait(true)).Size,
            file.OpenReadAsync,
            MaxDroppedTextFileBytes).ConfigureAwait(true);
        return text is not null && TryDropText(text);
    }

    /// <summary>Moves the caret to the document position nearest a drop point.</summary>
    /// <param name="point">The drop point in control coordinates.</param>
    private void MoveSelectionToDropPoint(Point point)
    {
        // Snapping to text always finds a position.
        Select(GetPositionFromPoint(point, snapToText: true)!.Offset, 0);
    }

    /// <summary>Tries to find the document position at a point by using the text layout that is on screen.</summary>
    /// <param name="point">The point in control coordinates.</param>
    /// <param name="offset">The document position. Use it only when the method returns <see langword="true"/>.</param>
    /// <returns><see langword="true"/> when a position was found.</returns>
    private bool TryGetRenderedDocumentOffsetFromPoint(Point point, out int offset)
    {
        offset = 0;
        if (GetShownTextView() is not { } view || this.TranslatePoint(point, view) is not { } local)
        {
            return false;
        }

        offset = Math.Clamp(RichTextViewGeometry.GetPosition(view, local), 0, Document.Length);
        return view is PagedDocumentPresenter || new Rect(view.Bounds.Size).Contains(local);
    }

    /// <summary>Finds the view that shows the text now. The other views may hold an old layout.</summary>
    /// <returns>The view, or <see langword="null"/> before the control is shown.</returns>
    private Control? GetShownTextView()
    {
        if (IsPageLayoutEnabled && _state.PagedPresenter is not null)
        {
            return _state.PagedPresenter;
        }

        if (_state.EditingTextBox is not { IsVisible: true })
        {
            return _state.FormattedPresenter;
        }

        foreach (var visual in _state.EditingTextBox.GetVisualDescendants())
        {
            if (visual is TextPresenter presenter)
            {
                return presenter;
            }
        }

        return null;
    }

    /// <summary>Gets the area used to test whether a point is on the content.</summary>
    /// <returns>The bounds of the view that shows the text, in control coordinates. Without a view, the control size or an estimate.</returns>
    private Rect GetTextHitTestBounds()
    {
        if (GetShownTextView() is { } view && view.TranslatePoint(default, this) is { } origin)
        {
            return new(origin, view.Bounds.Size);
        }

        var letter = RichTextViewGeometry.EstimateLetterSize(FontSize);
        return new(
            0,
            0,
            Bounds.Width > 0 ? Bounds.Width : Math.Max(1, Document.Length) * letter.Width,
            Bounds.Height > 0 ? Bounds.Height : letter.Height);
    }
}
