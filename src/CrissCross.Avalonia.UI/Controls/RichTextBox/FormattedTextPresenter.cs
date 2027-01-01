// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A control that displays formatted text using Inlines.</summary>
public partial class FormattedTextPresenter : global::Avalonia.Controls.TextBlock, ITypographyTextControl
{
    /// <summary>Property for <see cref="Document"/>.</summary>
    public static readonly StyledProperty<FlowDocument?> DocumentProperty = AvaloniaProperty.Register<
        FormattedTextPresenter,
        FlowDocument?
    >(nameof(Document));

    /// <summary>Property for <see cref="ResourceLimits"/>.</summary>
    public static readonly StyledProperty<ControlResourceLimits?> ResourceLimitsProperty =
        AvaloniaProperty.Register<FormattedTextPresenter, ControlResourceLimits?>(nameof(ResourceLimits));

    /// <summary>Property for <see cref="DefaultForeground"/>.</summary>
    public static readonly StyledProperty<IBrush?> DefaultForegroundProperty = AvaloniaProperty.Register<
        FormattedTextPresenter,
        IBrush?
    >(nameof(DefaultForeground));

    /// <summary>Property for <see cref="DefaultFontSize"/>.</summary>
    public static readonly StyledProperty<double> DefaultFontSizeProperty = AvaloniaProperty.Register<
        FormattedTextPresenter,
        double
    >(nameof(DefaultFontSize), 14);

    /// <summary>Property for <see cref="FontTypography"/>.</summary>
    public static readonly StyledProperty<FontTypography> FontTypographyProperty = TextBlock.FontTypographyProperty.AddOwner<FormattedTextPresenter>();

    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly StyledProperty<TextColor> AppearanceProperty = TextBlock.AppearanceProperty.AddOwner<FormattedTextPresenter>();

    /// <summary>The largest default image width, also used as the content width when no finite width is available.</summary>
    private const double DefaultImageMaxWidth = 640;

    /// <summary>The largest default image height.</summary>
    private const double DefaultImageMaxHeight = 480;

    /// <summary>Pixel tolerance used when comparing line geometry.</summary>
    private const double GeometryTolerance = 0.5;

    /// <summary>Default extent reserved for unavailable images.</summary>
    private const double MissingImageExtent = 32;

    /// <summary>Padding inside table cells.</summary>
    private const double CellPadding = 5;

    /// <summary>The properties that the content is built from. A run sets only what it would not inherit from the presenter.</summary>
    private static readonly AvaloniaProperty[] ContentProperties =
    [
        DocumentProperty, ResourceLimitsProperty, DefaultForegroundProperty, DefaultFontSizeProperty, ForegroundProperty, FontSizeProperty, FontFamilyProperty,
        FontWeightProperty, FontStyleProperty,
    ];

    /// <summary>Maps document ranges to the text formatter's ranges.</summary>
    private readonly List<RichLayoutRange> _layoutRanges = [];

    /// <summary>The values that change while the object is in use.</summary>
    private FormattedTextPresenterState _state = new() { ContentWidth = DefaultImageMaxWidth };

    /// <summary>Raised when a hyperlink is activated.</summary>
    public event EventHandler<RichTextHyperlinkEventArgs>? HyperlinkActivated;

    /// <summary>Gets or sets a value indicating whether <see cref="RemoteImageLoader"/> may load images from the web and from file servers. The default is <see langword="false"/>.</summary>
    public bool IsRemoteImageLoadingEnabled
    {
        get => _state.IsRemoteImageLoadingEnabled;
        set => _state = _state with { IsRemoteImageLoadingEnabled = value };
    }

    /// <summary>
    /// Gets or sets your loader for images on the web and on file servers. It is used only when <see cref="IsRemoteImageLoadingEnabled"/> is <see langword="true"/>.
    /// It is asked once for each address while the document shows it.
    /// An image is treated as unavailable if the loader returns <see langword="null"/> or throws.
    /// </summary>
    public Func<Uri, IImage?>? RemoteImageLoader { get; set; }

    /// <summary>Gets or sets the document to display.</summary>
    public FlowDocument? Document
    {
        get => GetValue(DocumentProperty);
        set => SetValue(DocumentProperty, value);
    }

    /// <summary>
    /// Gets or sets the limits of this presenter, or <see langword="null"/> to follow those of the document, and then
    /// <see cref="ControlResourceLimits.Default"/>. The presenter uses <see cref="ControlResourceLimits.MaximumImageBytes"/> and
    /// <see cref="ControlResourceLimits.MaximumImagePixels"/>.
    /// </summary>
    public ControlResourceLimits? ResourceLimits
    {
        get => GetValue(ResourceLimitsProperty);
        set => SetValue(ResourceLimitsProperty, value);
    }

    /// <summary>Gets or sets the brush for text that has no color of its own. If <see langword="null"/>, the control foreground is used.</summary>
    public IBrush? DefaultForeground
    {
        get => GetValue(DefaultForegroundProperty);
        set => SetValue(DefaultForegroundProperty, value);
    }

    /// <summary>Gets or sets the font size for text that has no size of its own, in device-independent pixels. The default is 14.</summary>
    public double DefaultFontSize
    {
        get => GetValue(DefaultFontSizeProperty);
        set => SetValue(DefaultFontSizeProperty, value);
    }

    /// <summary>Gets or sets the font typography.</summary>
    public FontTypography FontTypography
    {
        get => GetValue(FontTypographyProperty);
        set => SetValue(FontTypographyProperty, value);
    }

    /// <summary>Gets or sets the appearance.</summary>
    public TextColor Appearance
    {
        get => GetValue(AppearanceProperty);
        set => SetValue(AppearanceProperty, value);
    }

    /// <summary>Gets or sets a shared image resolver for composed page presenters.</summary>
    internal Func<string, IImage?>? ImageSourceLoader { get; set; }

    /// <summary>Gets or sets the answers of the presenter this one is part of, so that both ask your loader once.</summary>
    private RemoteImageCache? SharedRemoteImages { get; set; }

    /// <summary>Gets the answers this presenter reads: the shared ones, or its own.</summary>
    private RemoteImageCache RemoteImages => SharedRemoteImages ?? _state.OwnRemoteImages ?? CreateOwnRemoteImages();

    /// <summary>Gets the limits of an operation that starts now.</summary>
    private ControlResourceLimits Limits => ResourceLimits ?? Document?.ResourceLimits ?? ControlResourceLimits.Default;

    /// <summary>Updates the inline collection from the document.</summary>
    public void UpdateInlines()
    {
        var shown = Inlines ??= [];
        shown.Clear();
        _layoutRanges.Clear();
        _state = _state with { LayoutOffset = 0 };
        var nextBuiltFrom = Document?.Segments is { Count: > 0 } loaded ? loaded[0] : null;
        _state = _state with { BuiltFrom = nextBuiltFrom };

        if (!_state.IsParagraph)
        {
            TextAlignment = TextAlignment.Left;
        }

        var segments = TakeShownSegments();
        if (segments is null || segments.Count == 0)
        {
            return;
        }

        // The collection reports each addition, so everything is added at once.
        var inlines = new List<Inline>(segments.Count);
        if (_state.IsParagraph || !AppendAlignedParagraphs(inlines, segments))
        {
            for (var index = 0; index < segments.Count; index++)
            {
                var segment = segments[index];
                AppendSegment(inlines, segment);
            }
        }

        shown.AddRange(inlines);
    }

    /// <summary>Measures the formatted document, including inline images and tables.</summary>
    /// <param name="width">The available document width.</param>
    /// <returns>The measured document size.</returns>
    public Size MeasureDocument(double width)
    {
        Measure(new(Math.Max(1, width), double.PositiveInfinity));
        return DesiredSize;
    }

    /// <summary>Converts a formatter text index to a document offset.</summary>
    /// <param name="layoutIndex">The formatter index.</param>
    /// <returns>The document offset.</returns>
    public int GetDocumentOffset(int layoutIndex)
    {
        foreach (var range in _layoutRanges)
        {
            if (layoutIndex < range.LayoutStart + range.LayoutLength)
            {
                return range.DocumentStart + (range.LayoutLength == range.DocumentLength
                    ? Math.Clamp(layoutIndex - range.LayoutStart, 0, range.DocumentLength)
                    : 0);
            }
        }

        return _layoutRanges.Count > 0 ? _layoutRanges[^1].DocumentStart + _layoutRanges[^1].DocumentLength : 0;
    }

    /// <summary>Converts a document offset to a formatter text index.</summary>
    /// <param name="documentOffset">The document offset.</param>
    /// <returns>The formatter index.</returns>
    public int GetLayoutOffset(int documentOffset)
    {
        foreach (var range in _layoutRanges)
        {
            if (documentOffset < range.DocumentStart + range.DocumentLength)
            {
                return range.LayoutStart + (range.LayoutLength == range.DocumentLength
                    ? Math.Clamp(documentOffset - range.DocumentStart, 0, range.LayoutLength)
                    : 0);
            }
        }

        return _state.LayoutOffset;
    }

    /// <summary>Finds the document position under a point in this presenter's coordinates.</summary>
    /// <param name="point">The local point.</param>
    /// <returns>The document offset.</returns>
    public int GetDocumentPosition(Point point)
    {
        foreach (var range in _layoutRanges)
        {
            if (range.Child is FormattedTextPresenter paragraph)
            {
                var local = this.TranslatePoint(point, paragraph);
                if (local is { } paragraphPoint && paragraphPoint.Y >= 0 && paragraphPoint.Y < paragraph.Bounds.Height)
                {
                    return range.DocumentStart + paragraph.GetDocumentPosition(paragraphPoint);
                }
            }

            if (range.Child is not Grid grid || range.Table is not { } table)
            {
                continue;
            }

            var position = HitTestTable(point, grid, table);
            if (position.HasValue)
            {
                return range.DocumentStart + position.Value;
            }
        }

        var hit = TextLayout.HitTestPoint(point);
        return GetDocumentOffset(hit.TextPosition + (hit.IsTrailing ? 1 : 0));
    }

    /// <summary>Gets the caret rectangle for a document offset.</summary>
    /// <param name="documentOffset">The document offset.</param>
    /// <returns>A rectangle in presenter coordinates.</returns>
    public Rect GetDocumentCaretRect(int documentOffset)
    {
        foreach (var range in _layoutRanges)
        {
            if (GetParagraphCaretRect(range, documentOffset) is { } paragraphCaret)
            {
                return paragraphCaret;
            }

            if (range.Table is not { } table || range.Child is not Grid grid)
            {
                continue;
            }

            var rectangle = GetTableCaretRect(documentOffset - range.DocumentStart, grid, table);
            if (rectangle.HasValue)
            {
                return rectangle.Value;
            }
        }

        var result = TextLayout.HitTestTextPosition(GetLayoutOffset(documentOffset));
        return new(result.X, result.Y, 1, Math.Max(result.Height, DefaultFontSize));
    }

    /// <summary>Gets selection rectangles for a document range.</summary>
    /// <param name="start">The document start offset.</param>
    /// <param name="length">The range length.</param>
    /// <returns>The rectangles in presenter coordinates.</returns>
    public IReadOnlyList<Rect> GetDocumentRangeRectangles(int start, int length)
    {
        var rectangles = new List<Rect>();
        var end = Math.Min(GetDocumentOffset(_state.LayoutOffset), start + Math.Max(0, length));
        var first = Math.Max(_state.Window?.Start ?? 0, start);
        if (first >= end)
        {
            return rectangles;
        }

        // The right edge of one position is the left edge of the next, so each is hit tested once.
        var left = GetDocumentCaretRect(first);
        Rect right;
        for (var index = first; index < end; index++, left = right)
        {
            right = GetDocumentCaretRect(index + 1);
            var width = Math.Abs(right.Y - left.Y) < GeometryTolerance ? Math.Max(1, right.X - left.X) : Math.Max(1, Bounds.Width - left.X);
            var next = new Rect(left.X, left.Y, width, left.Height);
            if (rectangles.Count > 0 && Math.Abs(rectangles[^1].Y - next.Y) < GeometryTolerance
                && Math.Abs(rectangles[^1].Right - next.X) < GeometryTolerance)
            {
                rectangles[^1] = rectangles[^1].Union(next);
            }
            else
            {
                rectangles.Add(next);
            }
        }

        return rectangles;
    }

    /// <summary>Determines whether an error means only that an image cannot be loaded.</summary>
    /// <param name="exception">The error.</param>
    /// <returns><see langword="true"/> for a file, address or format error.</returns>
    internal static bool IsLoadFailure(Exception exception) =>
        exception is IOException or UnauthorizedAccessException or InvalidOperationException or NotSupportedException or ArgumentException;

    /// <summary>Loads an image through the built-in resolver without consulting a shared cache.</summary>
    /// <param name="source">The image source.</param>
    /// <returns>The decoded image or null when it cannot be loaded.</returns>
    internal IImage? LoadUncachedImage(string source) => TryLoadImage(source, out var image) ? image : null;

    /// <summary>Sets what to lay out before the document is assigned, so that the content is built once.</summary>
    /// <param name="width">The width the presenter will be measured with.</param>
    /// <param name="window">The paragraphs to lay out, or <see langword="null"/> for the whole document.</param>
    internal void Prepare(double width, SegmentWindow? window)
    {
        var nextContentWidth = Math.Max(1, width);
        _state = _state with { ContentWidth = nextContentWidth, Window = window };
    }

    /// <summary>Determines whether a document offset is laid out by this presenter.</summary>
    /// <param name="offset">The document offset.</param>
    /// <returns>Whether the presenter can place the offset.</returns>
    internal bool Covers(int offset) => _state.Window?.Covers(offset) ?? true;

    /// <summary>Flattens independently formatted paragraphs into measured editable lines.</summary>
    /// <returns>The measured lines in document order.</returns>
    internal List<DocumentPageLayout.MeasuredLine> GetMeasuredDocumentLines()
    {
        var result = new List<DocumentPageLayout.MeasuredLine>();
        var textLines = TextLayout.TextLines;
        for (var index = 0; index < textLines.Count; index++)
        {
            var line = textLines[index];
            var range = FindParagraphRange(line.FirstTextSourceIndex, line.Length);
            var end = GetDocumentOffset(line.FirstTextSourceIndex + line.Length);
            if (range is { Child: FormattedTextPresenter paragraph } paragraphRange)
            {
                AppendMeasuredParagraphLines(result, paragraph, paragraphRange.DocumentStart, end, line.Height);
            }
            else if (range is { Child: Grid grid, Table: { } table } tableRange)
            {
                AppendMeasuredTableRows(result, grid, table, tableRange.DocumentStart, end, line.Height);
            }
            else
            {
                result.Add(new(GetDocumentOffset(line.FirstTextSourceIndex), end, line.Height));
            }
        }

        return result;
    }

    /// <inheritdoc/>
    protected override Size MeasureOverride(Size availableSize)
    {
        var width = double.IsFinite(availableSize.Width) ? Math.Max(1, availableSize.Width) : DefaultImageMaxWidth;
        if (Math.Abs(_state.ContentWidth - width) > GeometryTolerance)
        {
            _state = _state with { ContentWidth = width };
            FitContentToWidth();
        }

        return base.MeasureOverride(availableSize);
    }

    /// <inheritdoc/>
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        if (e.Handled || e.InitialPressMouseButton != MouseButton.Left)
        {
            return;
        }

        base.OnPointerReleased(e);
        var offset = GetDocumentPosition(e.GetPosition(this));
        var segments = Document?.Segments ?? _state.InlineSegments;
        if (segments is null)
        {
            return;
        }

        ActivateHyperlink(segments, offset);
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentExceptionHelper.ThrowIfNull(change);
        base.OnPropertyChanged(change);

        if (Array.IndexOf(ContentProperties, change.Property) < 0)
        {
            return;
        }

        UpdateInlines();
    }

    /// <summary>Reserves a visible inline extent for an unavailable image.</summary>
    /// <param name="segment">The image metadata.</param>
    /// <returns>The placeholder control.</returns>
    private static Border CreateMissingImageElement(TextSegment segment)
    {
        var width = segment.ImageWidth ?? MissingImageExtent;
        var height = segment.ImageHeight ?? MissingImageExtent;
        return new Border { Width = width, Height = height, BorderBrush = Brushes.Gray, BorderThickness = new(1) };
    }

    /// <summary>Gets the narrowest a cell may be, which is never more than an equal share of its table.</summary>
    /// <param name="cell">The cell model.</param>
    /// <param name="table">The table model.</param>
    /// <param name="tableWidth">The width of the table.</param>
    /// <returns>The width.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double GetCellMinimumWidth(RichTextTableCell cell, RichTextTable table, double tableWidth) =>
        Math.Min(cell.Width ?? 0, tableWidth / Math.Max(1, table.ColumnCount));

    /// <summary>Loads an image from a Base64 data URI (an address that contains the image data).</summary>
    /// <param name="source">The image source.</param>
    /// <param name="maximumPixels">The most pixels an image may have.</param>
    /// <param name="bitmap">The loaded bitmap, or <see langword="null"/> if loading fails.</param>
    /// <returns><see langword="true"/> when the data URI was loaded.</returns>
    private static bool TryLoadDataUri(string source, long maximumPixels, out IImage? bitmap)
    {
        bitmap = null;
        if (!source.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var commaIndex = source.IndexOf(',');
        if (commaIndex < 0)
        {
            return false;
        }

        var metadata = source[..commaIndex];
        if (!metadata.Contains(";base64", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var payload = source[(commaIndex + 1)..].Trim();
        if (payload.Length == 0)
        {
            return false;
        }

        try
        {
            var normalizedPayload = Uri.UnescapeDataString(payload).Replace(" ", "+", StringComparison.Ordinal);
            var bytes = Convert.FromBase64String(normalizedPayload);
            if (!RichTextImageFiles.CanDecode(bytes, maximumPixels))
            {
                return false;
            }

            using var memory = new MemoryStream(bytes);
            bitmap = new Bitmap(memory);
            return true;
        }
        catch
        {
            bitmap = null;
            return false;
        }
    }

    /// <summary>Copies a stream into memory and decodes it as a bitmap.</summary>
    /// <param name="stream">The source stream.</param>
    /// <returns>The decoded bitmap.</returns>
    private static Bitmap CreateBitmapFromStream(Stream stream)
    {
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        buffer.Position = 0;
        return new(buffer);
    }

    /// <summary>Loads an image from a local file.</summary>
    /// <param name="path">The local image path.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The loaded image, or <see langword="null"/> when there is no regular file or it is over the limits.</returns>
    private static Bitmap? LoadImageFile(string path, ControlResourceLimits limits)
    {
        if (RichTextImageFiles.Read(path, limits.MaximumImageBytes) is not { } content || !RichTextImageFiles.CanDecode(content, limits.MaximumImagePixels))
        {
            return null;
        }

        using var stream = new MemoryStream(content, false);
        return new(stream);
    }

    /// <summary>Sets a property of a run unless it would inherit the same value.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="run">The run.</param>
    /// <param name="property">The property, which a run inherits.</param>
    /// <param name="value">The value.</param>
    /// <param name="inherited">The value of the presenter.</param>
    private static void SetIfDifferent<T>(Run run, StyledProperty<T> property, T value, T inherited)
    {
        if (EqualityComparer<T>.Default.Equals(value, inherited))
        {
            return;
        }

        _ = run.SetValue(property, value);
    }

    /// <summary>Replaces an atomic parent paragraph line with its actual wrapped text lines.</summary>
    /// <param name="result">The flattened measured lines.</param>
    /// <param name="paragraph">The independent paragraph presenter.</param>
    /// <param name="start">The paragraph document start.</param>
    /// <param name="end">The parent line document end including its paragraph break.</param>
    /// <param name="height">The parent formatter line height.</param>
    private static void AppendMeasuredParagraphLines(
        List<DocumentPageLayout.MeasuredLine> result,
        FormattedTextPresenter paragraph,
        int start,
        int end,
        double height)
    {
        var lines = paragraph.GetMeasuredDocumentLines();
        var remaining = height;
        var leading = Math.Max(0, height - paragraph.DesiredSize.Height);
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var last = index == lines.Count - 1;
            var lineHeight = last ? Math.Max(0, remaining) : line.Height + (index == 0 ? leading : 0);
            result.Add(new(start + line.Start, last ? end : start + line.End, lineHeight));
            remaining -= lineHeight;
        }
    }

    /// <summary>Creates an image or its measured placeholder.</summary>
    /// <param name="segment">The image segment.</param>
    /// <returns>The inline image control.</returns>
    private Control CreateImageChild(TextSegment segment)
    {
        var image = CreateImageElement(segment);
        return image is not null ? image : CreateMissingImageElement(segment);
    }

    /// <summary>Creates a sized image element for a document image segment.</summary>
    /// <param name="segment">The image segment.</param>
    /// <returns>The image element, or <see langword="null"/> when the source cannot be loaded.</returns>
    private Image? CreateImageElement(TextSegment segment)
    {
        if (string.IsNullOrWhiteSpace(segment.ImageSource))
        {
            return null;
        }

        var bitmap = ImageSourceLoader is null ? LoadUncachedImage(segment.ImageSource) : ImageSourceLoader(segment.ImageSource);
        if (bitmap is null)
        {
            return null;
        }

        var image = new Image
        {
            Source = bitmap,
            MaxWidth = GetImageMaximumWidth(),
            MaxHeight = DefaultImageMaxHeight,
            Stretch = Stretch.Uniform,
            StretchDirection = StretchDirection.DownOnly,
            HorizontalAlignment = segment.ImageAlignment,
        };

        if (segment.ImageWidth.HasValue)
        {
            image.Width = segment.ImageWidth.Value;
        }

        if (segment.ImageHeight.HasValue)
        {
            image.Height = segment.ImageHeight.Value;
        }

        if (
            !segment.ImageWidth.HasValue
            && !segment.ImageHeight.HasValue
            && bitmap.Size is { Width: > 0, Height: > 0 } naturalSize)
        {
            var scale = Math.Min(
                1,
                Math.Min(DefaultImageMaxWidth / naturalSize.Width, DefaultImageMaxHeight / naturalSize.Height));
            image.Width = naturalSize.Width * scale;
            image.Height = naturalSize.Height * scale;
        }

        return image;
    }

    /// <summary>Raises navigation for a hyperlink containing the released pointer position.</summary>
    /// <param name="segments">The displayed segments.</param>
    /// <param name="offset">The document position.</param>
    private void ActivateHyperlink(IReadOnlyList<TextSegment> segments, int offset)
    {
        for (var index = 0; index < segments.Count; index++)
        {
            var segment = segments[index];
            if (segment.HyperlinkNavigationUri is not { } uri || offset < segment.StartIndex || offset >= segment.EndIndex)
            {
                continue;
            }

            HyperlinkActivated?.Invoke(this, new RichTextHyperlinkEventArgs(uri, segment.HyperlinkTarget));
            return;
        }
    }

    /// <summary>Appends one segment to the inlines.</summary>
    /// <param name="inlines">The inlines being built.</param>
    /// <param name="segment">The segment to append.</param>
    private void AppendSegment(List<Inline> inlines, TextSegment segment)
    {
        var start = _state.LayoutOffset;
        if (segment.ListMarker is { } marker)
        {
            inlines.Add(new Run(marker));
            AddLayoutRange(segment, start, marker.Length);
            return;
        }

        if (segment.IsPageBreak)
        {
            inlines.Add(new Run("\n"));
            AddLayoutRange(segment, start, 1);
            return;
        }

        if (segment.Table is { } table)
        {
            var grid = CreateTableElement(table);
            inlines.Add(new InlineUIContainer(grid));
            _layoutRanges.Add(new(segment.StartIndex, segment.Length, start, 1, grid, table));
            _state = _state with { LayoutOffset = _state.LayoutOffset + 1 };
            return;
        }

        if (segment.IsParagraphBreak || segment.IsLineBreak)
        {
            inlines.Add(new Run(Environment.NewLine));
            AddLayoutRange(segment, start, Environment.NewLine.Length);
            return;
        }

        if (segment.IsImage)
        {
            var child = CreateImageChild(segment);
            inlines.Add(new InlineUIContainer(child));
            _layoutRanges.Add(new(segment.StartIndex, 1, start, 1, child, null));
            _state = _state with { LayoutOffset = _state.LayoutOffset + 1 };
            return;
        }

        if (!segment.HasRenderableText)
        {
            return;
        }

        inlines.Add(CreateRun(segment));
        AddLayoutRange(segment, start, segment.Text.Length);
    }

    /// <summary>Builds independently aligned paragraph children when their alignments differ.</summary>
    /// <param name="inlines">The inlines being built.</param>
    /// <param name="segments">The content segments.</param>
    /// <returns>Whether independent paragraph children were created.</returns>
    private bool AppendAlignedParagraphs(List<Inline> inlines, IReadOnlyList<TextSegment> segments)
    {
        var paragraphs = RichParagraphLayout.Create(segments);
        if (_state.Window is not { SeparateParagraphs: true } && !RichParagraphLayout.HasMixedAlignment(paragraphs))
        {
            // There is at least one segment, so there is at least one paragraph.
            TextAlignment = paragraphs[0].Alignment;
            return false;
        }

        foreach (var paragraph in paragraphs)
        {
            var child = CreateParagraphPresenter(paragraph);
            inlines.Add(new InlineUIContainer(child) { BaselineAlignment = BaselineAlignment.Bottom });
            var end = paragraph.ParagraphBreak?.EndIndex ?? paragraph.End;
            _layoutRanges.Add(new(paragraph.Start, end - paragraph.Start, _state.LayoutOffset, 1, child, null));
            _state = _state with { LayoutOffset = _state.LayoutOffset + 1 };
            if (paragraph.ParagraphBreak is { } paragraphBreak)
            {
                AppendSegment(inlines, paragraphBreak);
            }
        }

        return true;
    }

    /// <summary>Creates a child that formats one paragraph at the available document width.</summary>
    /// <param name="paragraph">The paragraph content.</param>
    /// <returns>The configured child presenter.</returns>
    private FormattedTextPresenter CreateParagraphPresenter(RichParagraphLayout.ParagraphContent paragraph)
    {
        var presenter = new FormattedTextPresenter
        {
            _state = new() { IsParagraph = true, ContentWidth = DefaultImageMaxWidth },
            SharedRemoteImages = RemoteImages,
            ResourceLimits = ResourceLimits,
            ImageSourceLoader = ImageSourceLoader,
            IsRemoteImageLoadingEnabled = IsRemoteImageLoadingEnabled,
            RemoteImageLoader = RemoteImageLoader,
            Width = _state.ContentWidth,
            DefaultForeground = DefaultForeground ?? Foreground,
            Foreground = DefaultForeground ?? Foreground,
            DefaultFontSize = DefaultFontSize,
            FontSize = FontSize,
            FontFamily = FontFamily,
            TextWrapping = TextWrapping,
            TextAlignment = paragraph.Alignment,
        };

        // The content is given last, because each of the properties above draws the content again when it is set.
        presenter._state = presenter._state with { InlineSegments = paragraph.CreateLocalSegments() };
        presenter.UpdateInlines();
        presenter.HyperlinkActivated += OnCellHyperlinkActivated;
        return presenter;
    }

    /// <summary>Finds the paragraph child occupying one parent formatter line.</summary>
    /// <param name="start">The formatter line start.</param>
    /// <param name="length">The formatter line length.</param>
    /// <returns>The child range when this line contains an independent paragraph.</returns>
    private RichLayoutRange? FindParagraphRange(int start, int length)
    {
        foreach (var range in _layoutRanges)
        {
            if (range.Child is FormattedTextPresenter or Grid && range.LayoutStart >= start && range.LayoutStart < start + length)
            {
                return range;
            }
        }

        return null;
    }

    /// <summary>Gets an independently aligned paragraph caret in parent coordinates.</summary>
    /// <param name="range">The paragraph's parent mapping.</param>
    /// <param name="documentOffset">The requested document offset.</param>
    /// <returns>The mapped caret when this paragraph owns the offset.</returns>
    private Rect? GetParagraphCaretRect(in RichLayoutRange range, int documentOffset)
    {
        var end = range.DocumentStart + range.DocumentLength;
        if (range.Child is not FormattedTextPresenter paragraph || documentOffset < range.DocumentStart || documentOffset > end)
        {
            return null;
        }

        if (documentOffset == end && range.LayoutStart + range.LayoutLength != _state.LayoutOffset)
        {
            return null;
        }

        var offset = Math.Min(documentOffset - range.DocumentStart, paragraph.GetDocumentOffset(paragraph._state.LayoutOffset));
        var caret = paragraph.GetDocumentCaretRect(offset);
        var origin = paragraph.TranslatePoint(caret.Position, this);

        // The paragraph is a child of this presenter, so its point can always be translated.
        return new Rect(origin!.Value, caret.Size);
    }

    /// <summary>Records the relationship between one segment and its formatter range.</summary>
    /// <param name="segment">The document segment.</param>
    /// <param name="start">The formatter start.</param>
    /// <param name="length">The formatter length.</param>
    private void AddLayoutRange(TextSegment segment, int start, int length)
    {
        _layoutRanges.Add(new(segment.StartIndex, segment.Length, start, length, null, null));
        _state = _state with { LayoutOffset = _state.LayoutOffset + length };
    }

    /// <summary>Builds a real grid with rich presenters in its spanning cells.</summary>
    /// <param name="table">The table model.</param>
    /// <returns>The table grid.</returns>
    private Grid CreateTableElement(RichTextTable table)
    {
        var grid = new Grid { Width = GetTableWidth(table) };
        for (var column = 0; column < table.ColumnCount; column++)
        {
            grid.ColumnDefinitions.Add(new(GridLength.Star));
        }

        for (var row = 0; row < table.RowCount; row++)
        {
            grid.RowDefinitions.Add(new(GridLength.Auto));
        }

        var cells = table.Cells;
        for (var index = 0; index < cells.Count; index++)
        {
            var cell = cells[index];
            var presenter = new FormattedTextPresenter
            {
                SharedRemoteImages = RemoteImages,
                ResourceLimits = ResourceLimits,
                DefaultForeground = DefaultForeground ?? Foreground,
                DefaultFontSize = DefaultFontSize,
                FontFamily = FontFamily,
                TextWrapping = TextWrapping.Wrap,
                IsRemoteImageLoadingEnabled = IsRemoteImageLoadingEnabled,
                RemoteImageLoader = RemoteImageLoader,
                ImageSourceLoader = ImageSourceLoader,
                VerticalAlignment = cell.ContentAlignment,
            };

            // The content is given last, because each of the properties above draws the content again when it is set.
            presenter._state = presenter._state with { InlineSegments = cell.Segments };
            presenter.UpdateInlines();
            presenter.HyperlinkActivated += OnCellHyperlinkActivated;

            var border = new Border
            {
                Child = presenter,
                Padding = cell.Padding ?? new(CellPadding),
                BorderThickness = cell.BorderThickness ?? new(GeometryTolerance),
                BorderBrush = cell.BorderBrush ?? Brushes.Gray,
                Background = cell.Background,
                MinWidth = GetCellMinimumWidth(cell, table, grid.Width),
            };
            Grid.SetRow(border, cell.Row);
            Grid.SetColumn(border, cell.Column);
            Grid.SetRowSpan(border, cell.RowSpan);
            Grid.SetColumnSpan(border, cell.ColumnSpan);
            grid.Children.Add(border);
        }

        return grid;
    }

    /// <summary>Finds a table cell position under the pointer.</summary>
    /// <param name="point">The point in this presenter's coordinates.</param>
    /// <param name="grid">The table grid.</param>
    /// <param name="table">The table model.</param>
    /// <returns>The offset within the table when a cell is hit.</returns>
    private int? HitTestTable(Point point, Grid grid, RichTextTable table)
    {
        for (var index = 0; index < grid.Children.Count; index++)
        {
            if (grid.Children[index] is not Border { Child: FormattedTextPresenter presenter } border)
            {
                continue;
            }

            var cellPoint = this.TranslatePoint(point, presenter);
            var borderPoint = this.TranslatePoint(point, border);
            if (cellPoint is { } cellLocal && borderPoint is { } borderLocal
                && new Rect(border.Bounds.Size).Contains(borderLocal))
            {
                return table.Cells[index].StartIndex + presenter.GetDocumentPosition(cellLocal);
            }
        }

        return null;
    }

    /// <summary>Gets a caret rectangle from a nested table cell.</summary>
    /// <param name="offset">The offset relative to the table.</param>
    /// <param name="grid">The table grid.</param>
    /// <param name="table">The table model.</param>
    /// <returns>The caret rectangle when the offset is in a cell.</returns>
    private Rect? GetTableCaretRect(int offset, Grid grid, RichTextTable table)
    {
        for (var index = 0; index < table.Cells.Count; index++)
        {
            var cell = table.Cells[index];
            var relative = offset - cell.StartIndex;
            if (relative < 0 || relative > cell.Length || grid.Children[index] is not Border { Child: FormattedTextPresenter presenter })
            {
                continue;
            }

            var rect = presenter.GetDocumentCaretRect(relative);
            var origin = presenter.TranslatePoint(rect.Position, this);
            if (origin.HasValue)
            {
                return new(origin.Value, rect.Size);
            }
        }

        return null;
    }

    /// <summary>Forwards link activation from a nested table cell.</summary>
    /// <param name="sender">The nested presenter.</param>
    /// <param name="args">The hyperlink activation.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnCellHyperlinkActivated(object? sender, RichTextHyperlinkEventArgs args) => HyperlinkActivated?.Invoke(this, args);

    /// <summary>
    /// Fits what was built for another width to the current one. Text wraps by itself, so only tables, images and separately
    /// aligned paragraphs change. A document loaded again since the content was built is built again.
    /// </summary>
    private void FitContentToWidth()
    {
        if (Document?.Segments is { } segments && !ReferenceEquals(_state.BuiltFrom, segments.Count > 0 ? segments[0] : null))
        {
            UpdateInlines();
            return;
        }

        foreach (var range in _layoutRanges)
        {
            if (range is { Child: Grid grid, Table: { } table })
            {
                FitTable(grid, table);
            }
            else if (range.Child is FormattedTextPresenter paragraph)
            {
                paragraph.Width = _state.ContentWidth;
            }
            else if (range.Child is Image image)
            {
                image.MaxWidth = GetImageMaximumWidth();
            }
        }
    }

    /// <summary>Gets the widest an image may be shown.</summary>
    /// <returns>The width.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private double GetImageMaximumWidth() => Math.Min(DefaultImageMaxWidth, _state.ContentWidth);

    /// <summary>Gets the width of a table, which is never more than the content width.</summary>
    /// <param name="table">The table model.</param>
    /// <returns>The width.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private double GetTableWidth(RichTextTable table) => Math.Min(table.Width ?? _state.ContentWidth, _state.ContentWidth);

    /// <summary>Gives a built table and its cells the widths of the current content width.</summary>
    /// <param name="grid">The table grid.</param>
    /// <param name="table">The table model.</param>
    private void FitTable(Grid grid, RichTextTable table)
    {
        grid.Width = GetTableWidth(table);
        for (var index = 0; index < grid.Children.Count; index++)
        {
            ((Border)grid.Children[index]).MinWidth = GetCellMinimumWidth(table.Cells[index], table, grid.Width);
        }
    }

    /// <summary>Makes a run of text, and sets only the formatting that differs from what it inherits from the presenter.</summary>
    /// <param name="segment">The text segment.</param>
    /// <returns>The run.</returns>
    private Run CreateRun(TextSegment segment)
    {
        var run = new Run(segment.Text);
        SetIfDifferent(run, FontWeightProperty, segment.FontWeight, FontWeight);
        SetIfDifferent(run, FontStyleProperty, segment.FontStyle, FontStyle);
        SetIfDifferent(run, FontSizeProperty, segment.FontSize ?? DefaultFontSize, FontSize);
        SetIfDifferent(run, FontFamilyProperty, segment.FontFamily ?? FontFamily, FontFamily);
        SetIfDifferent(run, ForegroundProperty, segment.Foreground ?? DefaultForeground ?? Foreground, Foreground);
        if (segment.TextDecorations is { } decorations)
        {
            run.TextDecorations = decorations;
        }

        if (segment.Background is not null)
        {
            run.Background = segment.Background;
        }

        return run;
    }

    /// <summary>Loads an image and catches the expected loading errors.</summary>
    /// <param name="source">The image source.</param>
    /// <param name="bitmap">The loaded image, or <see langword="null"/> if loading fails.</param>
    /// <returns><see langword="true"/> if the image loads; otherwise, <see langword="false"/>.</returns>
    private bool TryLoadImage(string source, out IImage? bitmap)
    {
        try
        {
            bitmap = LoadImage(source);
            return bitmap is not null;
        }
        catch (Exception exception) when (IsLoadFailure(exception))
        {
            bitmap = null;
            return false;
        }
    }

    /// <summary>Gets the text to show, and forgets the remote images it no longer has.</summary>
    /// <returns>The text, or <see langword="null"/> when there is none.</returns>
    private IReadOnlyList<TextSegment>? TakeShownSegments()
    {
        var segments = Document?.Segments ?? _state.InlineSegments;
        _state.OwnRemoteImages?.KeepOnly(segments);
        return segments is not null && _state.Window is { } window ? DocumentPageWindows.Take(segments, window.First, window.Count) : segments;
    }

    /// <summary>Loads one supported image source.</summary>
    /// <param name="source">The image source.</param>
    /// <returns>The loaded image, or <see langword="null"/> when no supported source exists.</returns>
    private IImage? LoadImage(string source)
    {
        var limits = Limits;
        if (TryLoadDataUri(source, limits.MaximumImagePixels, out var dataImage))
        {
            return dataImage;
        }

        if (LocalImagePath.Get(source) is { } path)
        {
            return LoadImageFile(path, limits);
        }

        if (!Uri.TryCreate(source, UriKind.Absolute, out var absolute))
        {
            return null;
        }

        if (absolute.IsFile || absolute.Scheme is "http" or "https")
        {
            return TryLoadRemoteImage(source, absolute, out var remoteImage) ? remoteImage : null;
        }

        using var assetStream = AssetLoader.Open(absolute);
        return CreateBitmapFromStream(assetStream);
    }

    /// <summary>Loads a remote image with <see cref="RemoteImageLoader"/>, if remote loading is enabled.</summary>
    /// <param name="source">The address as the document writes it.</param>
    /// <param name="uri">The web or file server address of the image.</param>
    /// <param name="bitmap">The loaded image, or <see langword="null"/> if loading is disabled or fails.</param>
    /// <returns><see langword="true"/> if the image loads; otherwise, <see langword="false"/>.</returns>
    private bool TryLoadRemoteImage(string source, Uri uri, out IImage? bitmap)
    {
        bitmap = !IsRemoteImageLoadingEnabled || RemoteImageLoader is not { } loader
            ? null
            : RemoteImages.Get(source, uri, loader, Limits.MaximumImagePixels);
        return bitmap is not null;
    }

    /// <summary>Makes the remote images of a presenter that is not part of another presenter, when they are first asked for.</summary>
    /// <returns>The remote images.</returns>
    private RemoteImageCache CreateOwnRemoteImages()
    {
        RemoteImageCache images = new();
        _state = _state with { OwnRemoteImages = images };
        return images;
    }

    /// <summary>Maps one document range to its formatter range and optional inline child.</summary>
    /// <param name="DocumentStart">The document start.</param>
    /// <param name="DocumentLength">The document length.</param>
    /// <param name="LayoutStart">The formatter start.</param>
    /// <param name="LayoutLength">The formatter length.</param>
    /// <param name="Child">The optional inline control.</param>
    /// <param name="Table">The optional table model.</param>
    private readonly record struct RichLayoutRange(int DocumentStart, int DocumentLength, int LayoutStart, int LayoutLength, Control? Child, RichTextTable? Table);

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct FormattedTextPresenterState
    {
        /// <summary>Gets the remote images this presenter has asked for, when it is not part of another presenter.</summary>
        public RemoteImageCache? OwnRemoteImages { get; init; }

        /// <summary>Gets the text formatter offset while the inlines are built.</summary>
        public int LayoutOffset { get; init; }

        /// <summary>Gets the current available content width.</summary>
        public double ContentWidth { get; init; }

        /// <summary>Gets the rich content of a presenter embedded in a table cell.</summary>
        public IReadOnlyList<TextSegment>? InlineSegments { get; init; }

        /// <summary>Gets a value indicating whether this presenter already owns one independently aligned paragraph.</summary>
        public bool IsParagraph { get; init; }

        /// <summary>Gets a value indicating whether the loader may load images from the web and from file servers.</summary>
        public bool IsRemoteImageLoadingEnabled { get; init; }

        /// <summary>Gets the first segment of the document the content was built from. Loading a document again replaces it.</summary>
        public TextSegment? BuiltFrom { get; init; }

        /// <summary>Gets the paragraphs this presenter lays out, or <see langword="null"/> for the whole document.</summary>
        public SegmentWindow? Window { get; init; }
    }
}
