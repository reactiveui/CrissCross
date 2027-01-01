// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Parses HTML as a browser with scripting off does: missing tags are implied, unclosed and misnested tags are recovered from, and no
/// input is refused. The source is read as it is held, in UTF-16, so that nothing is converted on the way in or out.
/// </summary>
internal static class HtmlDocumentParser
{
    /// <summary>
    /// The most elements that are open at once unless a caller asks for another limit. An element past it is put beside the innermost
    /// one rather than inside it.
    /// </summary>
    internal const int DefaultMaximumDepth = 4096;

    /// <summary>The elements in whose content only character references and their own end tag are read.</summary>
    private static readonly HtmlTagSet ReadsReferencesOnly = new(HtmlTag.Title, HtmlTag.Textarea);

    /// <summary>The elements in whose content only their own end tag is read.</summary>
    private static readonly HtmlTagSet ReadsNothing = new(HtmlTag.Style, HtmlTag.Xmp, HtmlTag.Iframe, HtmlTag.Noembed, HtmlTag.Noframes);

    /// <summary>Parses a document. The position of each element's tag is given as an index into the source.</summary>
    /// <param name="html">The source.</param>
    /// <param name="maximumDepth">The most elements that are open at once.</param>
    /// <returns>The document.</returns>
    internal static HtmlNode Parse(string html, int maximumDepth = DefaultMaximumDepth)
    {
        ArgumentExceptionHelper.ThrowIfNull(html);
        return Parse(html.AsSpan(), maximumDepth);
    }

    /// <summary>Parses a document. The position of each element's tag is given as an index into the source.</summary>
    /// <param name="html">The source. The document keeps nothing of it.</param>
    /// <param name="maximumDepth">The most elements that are open at once.</param>
    /// <returns>The document.</returns>
    internal static HtmlNode Parse(ReadOnlySpan<char> html, int maximumDepth = DefaultMaximumDepth)
    {
        var builder = new HtmlTreeBuilder(maximumDepth);
        var tokenizer = new HtmlTokenizer(html);
        Run(ref tokenizer, builder);
        return builder.Document;
    }

    /// <summary>
    /// Parses a document whose source is all in its body, as if a body tag was written before it. White space and comments at the
    /// start, which come before the body of any other document, are then part of it, and so is a byte order mark.
    /// </summary>
    /// <param name="html">The source. The document keeps nothing of it.</param>
    /// <returns>The document.</returns>
    internal static HtmlNode ParseBodyContent(ReadOnlySpan<char> html)
    {
        var builder = new HtmlTreeBuilder(DefaultMaximumDepth);
        builder.Process(new HtmlToken { Kind = HtmlTokenKind.StartTag, Name = HtmlName.Get("body"), SourceIndex = -1 });
        var tokenizer = new HtmlTokenizer(html, skipsByteOrderMark: false);
        Run(ref tokenizer, builder);
        return builder.Document;
    }

    /// <summary>Parses the content of an element, as setting its markup does.</summary>
    /// <param name="html">The content.</param>
    /// <param name="context">The element the content is read as part of. It is not changed.</param>
    /// <returns>An element that holds the nodes that were read.</returns>
    internal static HtmlNode ParseFragment(ReadOnlySpan<char> html, HtmlNode context)
    {
        ArgumentExceptionHelper.ThrowIfNull(context);
        var builder = new HtmlTreeBuilder(DefaultMaximumDepth);
        var root = builder.StartFragment(context);
        var tokenizer = new HtmlTokenizer(html);
        if (context.IsHtmlElement)
        {
            tokenizer.ContentModel = GetContentModel(context.Tag);
        }

        Run(ref tokenizer, builder);
        return root;
    }

    /// <summary>Gets how the content of an element of HTML is read.</summary>
    /// <param name="tag">The element.</param>
    /// <returns>The content model.</returns>
    private static HtmlContentModel GetContentModel(HtmlTag tag)
    {
        if (ReadsReferencesOnly.Contains(tag))
        {
            return HtmlContentModel.RcData;
        }

        if (ReadsNothing.Contains(tag))
        {
            return HtmlContentModel.RawText;
        }

        if (tag == HtmlTag.Script)
        {
            return HtmlContentModel.Script;
        }

        return tag == HtmlTag.Plaintext ? HtmlContentModel.PlainText : HtmlContentModel.Data;
    }

    /// <summary>Passes every token to the tree builder.</summary>
    /// <param name="tokenizer">The tokenizer.</param>
    /// <param name="builder">The tree builder.</param>
    private static void Run(ref HtmlTokenizer tokenizer, HtmlTreeBuilder builder)
    {
        var token = new HtmlToken();
        do
        {
            tokenizer.AllowCharacterData = builder.IsForeign;
            tokenizer.Read(token);
            if (token.Kind == HtmlTokenKind.Characters)
            {
                builder.ProcessCharacters(tokenizer.Characters);
                continue;
            }

            builder.Process(token);
            if (builder.RequestedContentModel is { } content)
            {
                tokenizer.ContentModel = content;
                builder.RequestedContentModel = null;
            }
        }
        while (token.Kind != HtmlTokenKind.EndOfFile);
    }
}
