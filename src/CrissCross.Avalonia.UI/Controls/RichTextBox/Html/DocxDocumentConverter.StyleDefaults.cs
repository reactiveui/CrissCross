// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Linq;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Applies Word document defaults before named and direct paragraph formatting.</summary>
internal static partial class DocxDocumentConverter
{
    /// <summary>The internal lookup key for document formatting defaults.</summary>
    private const string DocumentDefaultsKey = "crisscross:document-defaults";

    /// <summary>The internal lookup key for the default paragraph style.</summary>
    private const string DefaultParagraphStyleKey = "crisscross:paragraph-default";

    /// <summary>Registers document and default paragraph formatting.</summary>
    /// <param name="root">The styles document root.</param>
    /// <param name="styles">The style lookup.</param>
    private static void AddStyleDefaults(XElement root, Dictionary<string, XElement> styles)
    {
        var defaults = root.Element(Word + "docDefaults");
        if (defaults is not null)
        {
            styles[DocumentDefaultsKey] = new(
                Word + "style",
                defaults.Element(Word + "pPrDefault")?.Element(Word + "pPr"),
                defaults.Element(Word + "rPrDefault")?.Element(Word + "rPr"));
        }

        foreach (var style in root.Elements(Word + "style"))
        {
            if (Value(style, "default") == "1" && Value(style, "type") == "paragraph")
            {
                styles[DefaultParagraphStyleKey] = style;
            }
        }
    }

    /// <summary>Resolves defaults and the explicitly selected paragraph style in precedence order.</summary>
    /// <param name="identifier">The explicit paragraph style identifier.</param>
    /// <param name="styles">The named styles.</param>
    /// <param name="css">The CSS destination.</param>
    private static void ReadParagraphNamedStyles(string? identifier, Dictionary<string, XElement> styles, StringBuilder css)
    {
        var key = identifier ?? DefaultParagraphStyleKey;
        ref var known = ref CollectionsMarshal.GetValueRefOrAddDefault(((DocxStyles)styles).ParagraphCss, key, out _);
        if (known is null)
        {
            var style = new StringBuilder();
            ReadNamedStyle(DocumentDefaultsKey, styles, style, [with(StringComparer.Ordinal)]);
            ReadNamedStyle(key, styles, style, [with(StringComparer.Ordinal)]);
            known = style.ToString();
        }

        _ = css.Append(known);
    }

    /// <summary>Adds the CSS of the selected run style.</summary>
    /// <param name="identifier">The run style identifier, or <see langword="null"/> for no style.</param>
    /// <param name="styles">The named styles.</param>
    /// <param name="css">The CSS destination.</param>
    private static void ReadRunNamedStyle(string? identifier, Dictionary<string, XElement> styles, StringBuilder css)
    {
        if (identifier is null)
        {
            return;
        }

        ref var known = ref CollectionsMarshal.GetValueRefOrAddDefault(((DocxStyles)styles).RunCss, identifier, out _);
        if (known is null)
        {
            var style = new StringBuilder();
            ReadNamedStyle(identifier, styles, style, [with(StringComparer.Ordinal)]);
            known = style.ToString();
        }

        _ = css.Append(known);
    }
}
