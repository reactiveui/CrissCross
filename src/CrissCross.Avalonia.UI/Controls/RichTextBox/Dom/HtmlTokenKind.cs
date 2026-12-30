// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// What the tokenizer read. The kinds that the rules of a mode are chosen by come first, and the two that never reach those
/// rules come last, so that a choice between kinds has no place for one that cannot arrive.
/// </summary>
internal enum HtmlTokenKind
{
    /// <summary>A start tag.</summary>
    StartTag = 0,

    /// <summary>An end tag.</summary>
    EndTag = 1,

    /// <summary>The end of the source.</summary>
    EndOfFile = 2,

    /// <summary>A document type declaration.</summary>
    DocumentType = 3,

    /// <summary>A comment, which goes where the mode puts it without being handled by the rules of the mode.</summary>
    Comment = 4,

    /// <summary>A run of text, which is handled apart from the other kinds.</summary>
    Characters = 5,
}
