// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Decides from the identifiers of a document type whether a document is read in quirks mode.</summary>
internal static class HtmlQuirks
{
    /// <summary>The number of quotes around a value.</summary>
    private const int Quotes = 2;

    /// <summary>The starts of the public identifiers of old document types.</summary>
    private static readonly string[] PublicStarts =
    [
        "+//Silmaril//dtd html Pro v0r11 19970101//", "-//AS//DTD HTML 3.0 asWedit + extensions//", "-//AdvaSoft Ltd//DTD HTML 3.0 asWedit + extensions//",
        "-//IETF//DTD HTML 2.0", "-//IETF//DTD HTML 2.1E//", "-//IETF//DTD HTML 3.0//", "-//IETF//DTD HTML 3.2", "-//IETF//DTD HTML 3//",
        "-//IETF//DTD HTML Level", "-//IETF//DTD HTML Strict", "-//IETF//DTD HTML//", "-//Metrius//DTD Metrius Presentational//",
        "-//Microsoft//DTD Internet Explorer", "-//Netscape Comm. Corp.//DTD", "-//O'Reilly and Associates//DTD HTML", "-//SQ//DTD HTML 2.0",
        "-//SoftQuad", "-//Spyglass//DTD HTML 2.0 Extended//", "-//Sun Microsystems Corp.//DTD HotJava", "-//W3C//DTD HTML 3 1995-03-24//",
        "-//W3C//DTD HTML 3.2", "-//W3C//DTD HTML 4.0 Frameset//", "-//W3C//DTD HTML 4.0 Transitional//", "-//W3C//DTD HTML Experimental",
        "-//W3C//DTD W3 HTML//", "-//W3O//DTD W3 HTML 3.0//", "-//WebTechs//DTD Mozilla HTML",
    ];

    /// <summary>The starts that mean quirks mode only without a system identifier.</summary>
    private static readonly string[] PublicStartsWithoutSystem = ["-//W3C//DTD HTML 4.01 Frameset//", "-//W3C//DTD HTML 4.01 Transitional//"];

    /// <summary>Determines whether what follows the name of an HTML document type puts the document in quirks mode.</summary>
    /// <param name="identifiers">The text after the name.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    internal static bool IsQuirks(ReadOnlySpan<char> identifiers)
    {
        if (identifiers.IsEmpty)
        {
            return false;
        }

        var isPublic = StartsWith(identifiers, "PUBLIC");
        if (!isPublic && !StartsWith(identifiers, "SYSTEM"))
        {
            return true;
        }

        var rest = identifiers["PUBLIC".Length..];
        if (!TryReadQuoted(ref rest, out var first))
        {
            return true;
        }

        var publicId = isPublic ? first : default;
        var systemId = first;
        var hasSystem = !isPublic || TryReadQuoted(ref rest, out systemId);
        if (hasSystem && Ascii.EqualsIgnoreCase(systemId, "http://www.ibm.com/data/dtd/v11/ibmxhtml1-transitional.dtd"))
        {
            return true;
        }

        return isPublic && IsOldPublicIdentifier(publicId, hasSystem);
    }

    /// <summary>Determines whether a public identifier is one of an old document type.</summary>
    /// <param name="identifier">The identifier.</param>
    /// <param name="hasSystem">Whether there is a system identifier too.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private static bool IsOldPublicIdentifier(ReadOnlySpan<char> identifier, bool hasSystem) =>
        Ascii.EqualsIgnoreCase(identifier, "-//W3O//DTD W3 HTML Strict 3.0//EN//")
        || Ascii.EqualsIgnoreCase(identifier, "-/W3C/DTD HTML 4.0 Transitional/EN")
        || Ascii.EqualsIgnoreCase(identifier, "HTML")
        || StartsWithAny(identifier, PublicStarts)
        || (!hasSystem && StartsWithAny(identifier, PublicStartsWithoutSystem));

    /// <summary>Determines whether an identifier starts with some text, in either case.</summary>
    /// <param name="identifier">The identifier.</param>
    /// <param name="start">The text.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool StartsWith(ReadOnlySpan<char> identifier, string start) =>
        identifier.Length >= start.Length && Ascii.EqualsIgnoreCase(identifier[..start.Length], start);

    /// <summary>Determines whether an identifier starts with any of some texts.</summary>
    /// <param name="identifier">The identifier.</param>
    /// <param name="starts">The texts.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool StartsWithAny(ReadOnlySpan<char> identifier, string[] starts)
    {
        foreach (var start in starts)
        {
            if (StartsWith(identifier, start))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Reads a quoted identifier.</summary>
    /// <param name="rest">The text, which is moved past the identifier.</param>
    /// <param name="value">Receives the identifier.</param>
    /// <returns><see langword="false"/> when there is none or it does not end.</returns>
    private static bool TryReadQuoted(ref ReadOnlySpan<char> rest, out ReadOnlySpan<char> value)
    {
        value = default;
        var text = HtmlAscii.TrimStart(rest);
        if (text is not ['"' or '\'', ..])
        {
            return false;
        }

        var length = text[1..].IndexOf(text[0]);
        if (length < 0)
        {
            return false;
        }

        value = text.Slice(1, length);
        rest = text[(length + Quotes)..];
        return true;
    }
}
