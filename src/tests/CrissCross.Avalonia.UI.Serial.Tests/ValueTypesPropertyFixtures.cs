// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using Border = Avalonia.Controls.Border;
using Button = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the value types tests share.</summary>
internal static class ValueTypesPropertyFixtures
{
    /// <summary>The largest limit generated.</summary>
    internal const int Largest = 100;

    /// <summary>The documented default of MaximumPackageBytes.</summary>
    internal const int DefaultMaximumPackageBytes = 67_108_864;

    /// <summary>The documented default of MaximumXmlPartBytes.</summary>
    internal const int DefaultMaximumXmlPartBytes = 16_777_216;

    /// <summary>The documented default of MaximumXmlElements.</summary>
    internal const int DefaultMaximumXmlElements = 500_000;

    /// <summary>The documented default of MaximumXmlNestingDepth.</summary>
    internal const int DefaultMaximumXmlNestingDepth = 256;

    /// <summary>The documented default of MaximumInlineNestingDepth.</summary>
    internal const int DefaultMaximumInlineNestingDepth = 128;

    /// <summary>The documented default of MaximumStyleChainLength.</summary>
    internal const int DefaultMaximumStyleChainLength = 64;

    /// <summary>The documented default of MaximumDrawings.</summary>
    internal const int DefaultMaximumDrawings = 1000;

    /// <summary>The documented default of MaximumDocumentCharacters.</summary>
    internal const int DefaultMaximumDocumentCharacters = 67_108_864;

    /// <summary>The documented default of MaximumImageBytes.</summary>
    internal const int DefaultMaximumImageBytes = 10_485_760;

    /// <summary>The documented default of MaximumImagePixels.</summary>
    internal const int DefaultMaximumImagePixels = 40_000_000;

    /// <summary>The documented default of MaximumPastedImages.</summary>
    internal const int DefaultMaximumPastedImages = 200;

    /// <summary>The documented default of MaximumPastedImageBytes.</summary>
    internal const int DefaultMaximumPastedImageBytes = 67_108_864;

    /// <summary>The documented default of MaximumHtmlNestingDepth.</summary>
    internal const int DefaultMaximumHtmlNestingDepth = 256;

    /// <summary>The documented default of MaximumStylesheetCharacters.</summary>
    internal const int DefaultMaximumStylesheetCharacters = 262_144;

    /// <summary>The documented default of MaximumStylesheetRules.</summary>
    internal const int DefaultMaximumStylesheetRules = 4096;

    /// <summary>The documented default of MaximumInlinedStyleCharacters.</summary>
    internal const int DefaultMaximumInlinedStyleCharacters = 8_388_608;

    /// <summary>The documented default of MaximumRtfNestingDepth.</summary>
    internal const int DefaultMaximumRtfNestingDepth = 128;

    /// <summary>The documented default of MaximumRtfTableDepth.</summary>
    internal const int DefaultMaximumRtfTableDepth = 64;

    /// <summary>The documented default of MaximumFontNameLength.</summary>
    internal const int DefaultMaximumFontNameLength = 256;

    /// <summary>The documented default of MaximumFonts.</summary>
    internal const int DefaultMaximumFonts = 4096;

    /// <summary>The documented default of MaximumNestingDepth.</summary>
    internal const int DefaultMaximumNestingDepth = 64;

    /// <summary>The documented default of MaximumTagLength.</summary>
    internal const int DefaultMaximumTagLength = 2048;

    /// <summary>The documented default of MaximumUndoSteps.</summary>
    internal const int DefaultMaximumUndoSteps = 100;

    /// <summary>The documented default of MaximumUndoBytes.</summary>
    internal const int DefaultMaximumUndoBytes = 67_108_864;

    /// <summary>The documented default of MaximumTableCells.</summary>
    internal const int DefaultMaximumTableCells = 100_000;

    /// <summary>The documented default of MaximumTableColumns.</summary>
    internal const int DefaultMaximumTableColumns = 1000;

    /// <summary>The documented default of MaximumDocumentTableCells.</summary>
    internal const int DefaultMaximumDocumentTableCells = 1_000_000;

    /// <summary>The documented default of MaximumQueuedMessages.</summary>
    internal const int DefaultMaximumQueuedMessages = 50;

    /// <summary>Determines whether two lists of numbers are the same, NaN included.</summary>
    /// <param name="found">The numbers found.</param>
    /// <param name="expected">The numbers expected.</param>
    /// <returns><see langword="true"/> when they are.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Same(ReadOnlySpan<double> found, ReadOnlySpan<double> expected) => found.SequenceEqual(expected);

    /// <summary>Determines whether theme data holds its theme and accent.</summary>
    /// <param name="number">Chooses the accent.</param>
    /// <param name="isDark">Whether the theme is dark.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    internal static bool HoldsTheme(int number, bool isDark)
    {
        var theme = isDark ? ApplicationTheme.Dark : ApplicationTheme.Light;
        var accent = Color.FromUInt32((uint)number);
        var changed = new ThemeChangedEventArgs(theme, accent);
        return changed.CurrentTheme == theme && changed.AccentColor == accent;
    }

    /// <summary>Gets each limit with its documented default and how to read and change it.</summary>
    /// <returns>The rows.</returns>
    internal static Limit[] Defaults() => [.. Documents(), .. Markup(), .. Editing()];

    /// <summary>Gets the limits of packages and pictures.</summary>
    /// <returns>Those limits.</returns>
    internal static Limit[] Documents() =>
    [
        new("MaximumPackageBytes", DefaultMaximumPackageBytes, static l => l.MaximumPackageBytes, static (l, v) => l with { MaximumPackageBytes = v }),
        new("MaximumXmlPartBytes", DefaultMaximumXmlPartBytes, static l => l.MaximumXmlPartBytes, static (l, v) => l with { MaximumXmlPartBytes = v }),
        new("MaximumXmlElements", DefaultMaximumXmlElements, static l => l.MaximumXmlElements, static (l, v) => l with { MaximumXmlElements = v }),
        new("MaximumXmlNestingDepth", DefaultMaximumXmlNestingDepth, static l => l.MaximumXmlNestingDepth, static (l, v) => l with { MaximumXmlNestingDepth = v }),
        new("MaximumInlineNestingDepth", DefaultMaximumInlineNestingDepth, static l => l.MaximumInlineNestingDepth, static (l, v) => l with { MaximumInlineNestingDepth = v }),
        new("MaximumStyleChainLength", DefaultMaximumStyleChainLength, static l => l.MaximumStyleChainLength, static (l, v) => l with { MaximumStyleChainLength = v }),
        new("MaximumDrawings", DefaultMaximumDrawings, static l => l.MaximumDrawings, static (l, v) => l with { MaximumDrawings = v }),
        new("MaximumDocumentCharacters", DefaultMaximumDocumentCharacters, static l => l.MaximumDocumentCharacters, static (l, v) => l with { MaximumDocumentCharacters = v }),
        new("MaximumImageBytes", DefaultMaximumImageBytes, static l => l.MaximumImageBytes, static (l, v) => l with { MaximumImageBytes = v }),
        new("MaximumImagePixels", DefaultMaximumImagePixels, static l => l.MaximumImagePixels, static (l, v) => l with { MaximumImagePixels = v }),
        new("MaximumPastedImages", DefaultMaximumPastedImages, static l => l.MaximumPastedImages, static (l, v) => l with { MaximumPastedImages = v }),
        new("MaximumPastedImageBytes", DefaultMaximumPastedImageBytes, static l => l.MaximumPastedImageBytes, static (l, v) => l with { MaximumPastedImageBytes = v }),
    ];

    /// <summary>Gets the limits of markup.</summary>
    /// <returns>Those limits.</returns>
    internal static Limit[] Markup() =>
    [
        new("MaximumHtmlNestingDepth", DefaultMaximumHtmlNestingDepth, static l => l.MaximumHtmlNestingDepth, static (l, v) => l with { MaximumHtmlNestingDepth = v }),
        new("MaximumStylesheetCharacters", DefaultMaximumStylesheetCharacters, static l => l.MaximumStylesheetCharacters, static (l, v) => l with { MaximumStylesheetCharacters = v }),
        new("MaximumStylesheetRules", DefaultMaximumStylesheetRules, static l => l.MaximumStylesheetRules, static (l, v) => l with { MaximumStylesheetRules = v }),
        new("MaximumInlinedStyleCharacters", DefaultMaximumInlinedStyleCharacters, static l => l.MaximumInlinedStyleCharacters, static (l, v) => l with { MaximumInlinedStyleCharacters = v }),
        new("MaximumRtfNestingDepth", DefaultMaximumRtfNestingDepth, static l => l.MaximumRtfNestingDepth, static (l, v) => l with { MaximumRtfNestingDepth = v }),
        new("MaximumRtfTableDepth", DefaultMaximumRtfTableDepth, static l => l.MaximumRtfTableDepth, static (l, v) => l with { MaximumRtfTableDepth = v }),
        new("MaximumFontNameLength", DefaultMaximumFontNameLength, static l => l.MaximumFontNameLength, static (l, v) => l with { MaximumFontNameLength = v }),
        new("MaximumFonts", DefaultMaximumFonts, static l => l.MaximumFonts, static (l, v) => l with { MaximumFonts = v }),
        new("MaximumNestingDepth", DefaultMaximumNestingDepth, static l => l.MaximumNestingDepth, static (l, v) => l with { MaximumNestingDepth = v }),
        new("MaximumTagLength", DefaultMaximumTagLength, static l => l.MaximumTagLength, static (l, v) => l with { MaximumTagLength = v }),
    ];

    /// <summary>Gets the limits of editing.</summary>
    /// <returns>Those limits.</returns>
    internal static Limit[] Editing() =>
    [
        new("MaximumUndoSteps", DefaultMaximumUndoSteps, static l => l.MaximumUndoSteps, static (l, v) => l with { MaximumUndoSteps = v }),
        new("MaximumUndoBytes", DefaultMaximumUndoBytes, static l => l.MaximumUndoBytes, static (l, v) => l with { MaximumUndoBytes = v }),
        new("MaximumTableCells", DefaultMaximumTableCells, static l => l.MaximumTableCells, static (l, v) => l with { MaximumTableCells = v }),
        new("MaximumTableColumns", DefaultMaximumTableColumns, static l => l.MaximumTableColumns, static (l, v) => l with { MaximumTableColumns = v }),
        new("MaximumDocumentTableCells", DefaultMaximumDocumentTableCells, static l => l.MaximumDocumentTableCells, static (l, v) => l with { MaximumDocumentTableCells = v }),
        new("MaximumQueuedMessages", DefaultMaximumQueuedMessages, static l => l.MaximumQueuedMessages, static (l, v) => l with { MaximumQueuedMessages = v }),
    ];

    /// <summary>One limit.</summary>
    /// <param name="Name">The property name.</param>
    /// <param name="Default">The documented default.</param>
    /// <param name="Read">Reads it.</param>
    /// <param name="Change">Copies the limits with another value.</param>
    [System.Diagnostics.DebuggerDisplay("Limit: {Name}")]
    internal sealed record Limit(
        string Name,
        long Default,
        Func<ControlResourceLimits, long> Read,
        Func<ControlResourceLimits, int, ControlResourceLimits> Change);
}
