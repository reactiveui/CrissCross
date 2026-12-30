// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI;
#else
namespace CrissCross.Avalonia.UI;
#endif

/// <summary>
/// The sizes that controls accept from documents, files and messages, which may come from outside the application.
/// Replace <see cref="Default"/> once at start-up to change them everywhere, or set the <c>ResourceLimits</c> property of one control.
/// </summary>
/// <remarks>
/// Every limit is positive. The largest value of its type lifts a limit. A depth limit that is raised is still bounded by the memory
/// of the thread that reads: content that the thread cannot walk is refused.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("ControlResourceLimits: package {MaximumPackageBytes} bytes, table {MaximumTableCells} cells")]
public sealed record ControlResourceLimits
{
    /// <summary>The default of <see cref="MaximumPackageBytes"/>.</summary>
    private const long DefaultPackageBytes = 64L * 1024 * 1024;

    /// <summary>The default of <see cref="MaximumXmlPartBytes"/>.</summary>
    private const long DefaultXmlPartBytes = 16L * 1024 * 1024;

    /// <summary>The default of <see cref="MaximumXmlElements"/>.</summary>
    private const int DefaultXmlElements = 500_000;

    /// <summary>The default of <see cref="MaximumXmlNestingDepth"/>.</summary>
    private const int DefaultXmlNestingDepth = 256;

    /// <summary>The default of <see cref="MaximumInlineNestingDepth"/>.</summary>
    private const int DefaultInlineNestingDepth = 128;

    /// <summary>The default of <see cref="MaximumStyleChainLength"/>.</summary>
    private const int DefaultStyleChainLength = 64;

    /// <summary>The default of <see cref="MaximumDrawings"/>.</summary>
    private const int DefaultDrawings = 1000;

    /// <summary>The default of <see cref="MaximumDocumentCharacters"/>.</summary>
    private const int DefaultDocumentCharacters = 64 * 1024 * 1024;

    /// <summary>The default of <see cref="MaximumImageBytes"/>.</summary>
    private const long DefaultImageBytes = 10L * 1024 * 1024;

    /// <summary>The default of <see cref="MaximumImagePixels"/>.</summary>
    private const long DefaultImagePixels = 40_000_000;

    /// <summary>The default of <see cref="MaximumUndoSteps"/>.</summary>
    private const int DefaultUndoSteps = 100;

    /// <summary>The default of <see cref="MaximumUndoBytes"/>.</summary>
    private const long DefaultUndoBytes = 64L * 1024 * 1024;

    /// <summary>The default of <see cref="MaximumTableCells"/>.</summary>
    private const int DefaultTableCells = 100_000;

    /// <summary>The default of <see cref="MaximumTableColumns"/>.</summary>
    private const int DefaultTableColumns = 1000;

    /// <summary>The default of <see cref="MaximumDocumentTableCells"/>.</summary>
    private const long DefaultDocumentTableCells = 1_000_000;

    /// <summary>The default of <see cref="MaximumHtmlNestingDepth"/>.</summary>
    private const int DefaultHtmlNestingDepth = 256;

    /// <summary>The default of <see cref="MaximumStylesheetCharacters"/>.</summary>
    private const int DefaultStylesheetCharacters = 256 * 1024;

    /// <summary>The default of <see cref="MaximumStylesheetRules"/>.</summary>
    private const int DefaultStylesheetRules = 4096;

    /// <summary>The default of <see cref="MaximumInlinedStyleCharacters"/>.</summary>
    private const int DefaultInlinedStyleCharacters = 8 * 1024 * 1024;

    /// <summary>The default of <see cref="MaximumRtfNestingDepth"/>.</summary>
    private const int DefaultRtfNestingDepth = 128;

    /// <summary>The default of <see cref="MaximumRtfTableDepth"/>.</summary>
    private const int DefaultRtfTableDepth = 64;

    /// <summary>The default of <see cref="MaximumFontNameLength"/>.</summary>
    private const int DefaultFontNameLength = 256;

    /// <summary>The default of <see cref="MaximumFonts"/>.</summary>
    private const int DefaultFonts = 4096;

    /// <summary>The default of <see cref="MaximumPastedImages"/>.</summary>
    private const int DefaultPastedImages = 200;

    /// <summary>The default of <see cref="MaximumPastedImageBytes"/>.</summary>
    private const long DefaultPastedImageBytes = 64L * 1024 * 1024;

    /// <summary>The default of <see cref="MaximumNestingDepth"/>.</summary>
    private const int DefaultNestingDepth = 64;

    /// <summary>The default of <see cref="MaximumTagLength"/>.</summary>
    private const int DefaultTagLength = 2048;

    /// <summary>The default of <see cref="MaximumQueuedMessages"/>.</summary>
    private const int DefaultQueuedMessages = 50;

    /// <summary>The default most bytes of one settings file: 4 MB.</summary>
    private const long DefaultSettingsFileBytes = 4L * 1024 * 1024;

    /// <summary>The default of <see cref="MaximumGaugeTicks"/>.</summary>
    private const int DefaultGaugeTicks = 10_000;

    /// <summary>Gets or sets the limits of every control that has none of its own.</summary>
    /// <exception cref="ArgumentNullException">The value is <see langword="null"/>.</exception>
    public static ControlResourceLimits Default
    {
        get;
        set
        {
            ArgumentExceptionHelper.ThrowIfNull(value);
            field = value;
        }
    } = new();

    /// <summary>Gets the largest DOCX package, in bytes, packed or expanded. The default is 64 MB. A larger one is refused with <see cref="InvalidDataException"/>.</summary>
    public long MaximumPackageBytes { get; init => field = Positive(value); } = DefaultPackageBytes;

    /// <summary>Gets the largest XML part of a DOCX package, in bytes. The default is 16 MB. A larger one is refused with <see cref="InvalidDataException"/>.</summary>
    public long MaximumXmlPartBytes { get; init => field = Positive(value); } = DefaultXmlPartBytes;

    /// <summary>Gets the most elements in one XML part of a DOCX package. The default is 500,000. A part with more is refused with <see cref="InvalidDataException"/>.</summary>
    public int MaximumXmlElements { get; init => field = Positive(value); } = DefaultXmlElements;

    /// <summary>Gets the deepest nesting of elements in an XML part of a DOCX package. The default is 256. A deeper part is refused with <see cref="InvalidDataException"/>.</summary>
    public int MaximumXmlNestingDepth { get; init => field = Positive(value); } = DefaultXmlNestingDepth;

    /// <summary>
    /// Gets the deepest nesting of hyperlinks, tracked changes and annotations in a DOCX paragraph. The default is 128. A deeper one is
    /// refused with <see cref="InvalidDataException"/>.
    /// </summary>
    public int MaximumInlineNestingDepth { get; init => field = Positive(value); } = DefaultInlineNestingDepth;

    /// <summary>Gets the longest chain of DOCX styles that are based on each other. The default is 64. A longer one is refused with <see cref="InvalidDataException"/>.</summary>
    public int MaximumStyleChainLength { get; init => field = Positive(value); } = DefaultStyleChainLength;

    /// <summary>Gets the most drawings in a DOCX document. The default is 1,000. A document with more is refused with <see cref="InvalidDataException"/>.</summary>
    public int MaximumDrawings { get; init => field = Positive(value); } = DefaultDrawings;

    /// <summary>
    /// Gets the most characters of HTML that a DOCX document is read as, not counting the package it keeps. The default is
    /// 67,108,864. A document that needs more is refused with <see cref="InvalidDataException"/>.
    /// </summary>
    public int MaximumDocumentCharacters { get; init => field = Positive(value); } = DefaultDocumentCharacters;

    /// <summary>Gets the largest image file, in bytes, that is read from a path or a dropped file. The default is 10 MB. A larger one is not shown or embedded.</summary>
    public long MaximumImageBytes { get; init => field = Positive(value); } = DefaultImageBytes;

    /// <summary>Gets the most pixels of an image that is decoded. The default is 40,000,000. A larger one is not shown.</summary>
    public long MaximumImagePixels { get; init => field = Positive(value); } = DefaultImagePixels;

    /// <summary>Gets the most undo steps that are kept. The default is 100. The oldest step is dropped.</summary>
    public int MaximumUndoSteps { get; init => field = Positive(value); } = DefaultUndoSteps;

    /// <summary>Gets the most memory, in bytes, that the undo and redo steps hold. The default is 64 MB. The oldest steps are dropped.</summary>
    public long MaximumUndoBytes { get; init => field = Positive(value); } = DefaultUndoBytes;

    /// <summary>
    /// Gets the most grid cells of one table, counting every cell that a span covers. The default is 100,000. A larger table is refused
    /// with <see cref="InvalidDataException"/>.
    /// </summary>
    public int MaximumTableCells { get; init => field = Positive(value); } = DefaultTableCells;

    /// <summary>Gets the most columns of a table. The default is 1,000. A wider table is refused.</summary>
    public int MaximumTableColumns { get; init => field = Positive(value); } = DefaultTableColumns;

    /// <summary>Gets the most grid cells of all the tables of one document. The default is 1,000,000. A document with more is refused with <see cref="InvalidDataException"/>.</summary>
    public long MaximumDocumentTableCells { get; init => field = Positive(value); } = DefaultDocumentTableCells;

    /// <summary>Gets the deepest nesting of HTML elements. The default is 256. A deeper document is refused with <see cref="InvalidDataException"/>.</summary>
    public int MaximumHtmlNestingDepth { get; init => field = Positive(value); } = DefaultHtmlNestingDepth;

    /// <summary>Gets the most characters of all the stylesheets of a document. The default is 262,144. A document with more is refused with <see cref="InvalidDataException"/>.</summary>
    public int MaximumStylesheetCharacters { get; init => field = Positive(value); } = DefaultStylesheetCharacters;

    /// <summary>Gets the most stylesheet rules of a document. The default is 4,096. A document with more is refused with <see cref="InvalidDataException"/>.</summary>
    public int MaximumStylesheetRules { get; init => field = Positive(value); } = DefaultStylesheetRules;

    /// <summary>
    /// Gets the most characters that stylesheets add to the elements of a document. The default is 8,388,608. A document that needs
    /// more is refused with <see cref="InvalidDataException"/>.
    /// </summary>
    public int MaximumInlinedStyleCharacters { get; init => field = Positive(value); } = DefaultInlinedStyleCharacters;

    /// <summary>Gets the deepest nesting of RTF groups. The default is 128. A deeper document is refused with <see cref="FormatException"/>.</summary>
    public int MaximumRtfNestingDepth { get; init => field = Positive(value); } = DefaultRtfNestingDepth;

    /// <summary>Gets the deepest nesting of RTF tables. The default is 64. A deeper document is refused with <see cref="FormatException"/>.</summary>
    public int MaximumRtfTableDepth { get; init => field = Positive(value); } = DefaultRtfTableDepth;

    /// <summary>Gets the longest font name in an RTF document, in characters. The default is 256. A longer one is refused with <see cref="FormatException"/>.</summary>
    public int MaximumFontNameLength { get; init => field = Positive(value); } = DefaultFontNameLength;

    /// <summary>Gets the most fonts in an RTF font table. The default is 4,096. A table with more is refused with <see cref="FormatException"/>.</summary>
    public int MaximumFonts { get; init => field = Positive(value); } = DefaultFonts;

    /// <summary>Gets the most local images that one copy or paste embeds. The default is 200. Further images keep their paths.</summary>
    public int MaximumPastedImages { get; init => field = Positive(value); } = DefaultPastedImages;

    /// <summary>Gets the most image bytes that one copy or paste embeds. The default is 64 MB. Further images keep their paths.</summary>
    public long MaximumPastedImageBytes { get; init => field = Positive(value); } = DefaultPastedImageBytes;

    /// <summary>Gets the deepest nesting of BBCode tags. The default is 64. A tag that would go deeper is shown as text.</summary>
    public int MaximumNestingDepth { get; init => field = Positive(value); } = DefaultNestingDepth;

    /// <summary>Gets the longest BBCode tag, in characters with its brackets. The default is 2,048. Longer text is not a tag.</summary>
    public int MaximumTagLength { get; init => field = Positive(value); } = DefaultTagLength;

    /// <summary>Gets the most snackbar messages that wait to be shown. The default is 50. The one that has waited longest is dropped.</summary>
    public int MaximumQueuedMessages { get; init => field = Positive(value); } = DefaultQueuedMessages;

    /// <summary>
    /// Gets the most bytes of one settings file that <c>JsonFileStore</c> reads or writes. The default is 4 MB. Settings that would make
    /// a larger file are not saved, and the file stays as it was. A file that is already larger is not read, the same as a damaged one.
    /// </summary>
    public long MaximumSettingsFileBytes { get; init => field = Positive(value); } = DefaultSettingsFileBytes;

    /// <summary>Gets the most tick marks a circular gauge draws on its dial. The default is 10,000. The rest of the dial is left without ticks.</summary>
    public int MaximumGaugeTicks { get; init => field = Positive(value); } = DefaultGaugeTicks;

    /// <summary>Checks the value of a limit.</summary>
    /// <param name="value">The limit.</param>
    /// <returns>The same value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The limit is zero or negative.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int Positive(int value)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegativeOrZero(value);
        return value;
    }

    /// <summary>Checks the value of a large limit.</summary>
    /// <param name="value">The limit.</param>
    /// <returns>The same value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The limit is zero or negative.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static long Positive(long value)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegativeOrZero(value);
        return value;
    }
}
