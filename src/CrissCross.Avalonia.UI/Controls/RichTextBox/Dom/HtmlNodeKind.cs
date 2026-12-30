// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>What a node of a document is.</summary>
internal enum HtmlNodeKind
{
    /// <summary>A document.</summary>
    Document = 0,

    /// <summary>The document type.</summary>
    DocumentType = 1,

    /// <summary>An element.</summary>
    Element = 2,

    /// <summary>A text node.</summary>
    Text = 3,

    /// <summary>A comment.</summary>
    Comment = 4,

    /// <summary>The content of a template, which is kept apart from the document.</summary>
    Fragment = 5,
}
