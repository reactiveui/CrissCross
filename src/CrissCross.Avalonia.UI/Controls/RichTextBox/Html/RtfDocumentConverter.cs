// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Converts the supported rich document interchange formats.</summary>
internal static class RtfDocumentConverter
{
    /// <summary>Reads RTF as HTML, retaining document content and basic formatting.</summary>
    /// <param name="rtf">The RTF document.</param>
    /// <returns>The HTML document fragment.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string ToHtml(string rtf) => ToHtml(rtf, ControlResourceLimits.Default);

    /// <summary>Reads RTF as HTML within the limits.</summary>
    /// <param name="rtf">The RTF document.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The HTML document fragment.</returns>
    /// <exception cref="FormatException">The document is damaged or over a limit.</exception>
    internal static string ToHtml(string rtf, ControlResourceLimits limits)
    {
        ArgumentExceptionHelper.ThrowIfNull(rtf);
        return new RtfContentParser(rtf, limits).Read();
    }

    /// <summary>Reads RTF from outside the application within the limits.</summary>
    /// <param name="rtf">The RTF document.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The HTML document fragment, or null when the RTF cannot be read.</returns>
    internal static string? TryToHtml(string rtf, ControlResourceLimits limits)
    {
        try
        {
            return ToHtml(rtf, limits);
        }
        catch (Exception exception) when (exception is FormatException or NotSupportedException)
        {
            return null;
        }
    }

    /// <summary>Writes HTML as an RTF document.</summary>
    /// <param name="html">The HTML document.</param>
    /// <returns>The RTF document.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string ToRtf(string html) => ToRtf(html, ControlResourceLimits.Default);

    /// <summary>Writes HTML as an RTF document within the limits.</summary>
    /// <param name="html">The HTML document.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The RTF document.</returns>
    internal static string ToRtf(string html, ControlResourceLimits limits)
    {
        ArgumentExceptionHelper.ThrowIfNull(html);
        return new RtfContentWriter(limits).Write(html);
    }

    /// <summary>Attempts to export RTF while allowing richer HTML clipboard content to remain available.</summary>
    /// <param name="html">The HTML document.</param>
    /// <returns>The RTF document, or null when the document uses unsupported RTF features.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string? TryToRtf(string html) => TryToRtf(html, ControlResourceLimits.Default);

    /// <summary>Attempts to export RTF within the limits.</summary>
    /// <param name="html">The HTML document.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The RTF document, or null when it cannot be written.</returns>
    internal static string? TryToRtf(string html, ControlResourceLimits limits)
    {
        ArgumentExceptionHelper.ThrowIfNull(html);
        try
        {
            return ToRtf(html, limits);
        }
        catch (Exception exception) when (exception is NotSupportedException or InvalidDataException)
        {
            return null;
        }
    }

    /// <summary>Gets the RTF a copy puts beside the other clipboard formats, which go on even when the document cannot be written.</summary>
    /// <param name="html">The HTML document.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The RTF document, or null when it cannot be written.</returns>
    internal static string? TryToClipboardRtf(string html, ControlResourceLimits limits)
    {
        try
        {
            return TryToRtf(html, limits);
        }
        catch (FormatException)
        {
            // A span, a font name or image data in the document is not one RTF can hold.
            return null;
        }
    }
}
