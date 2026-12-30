// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks edits of a document by the positions of its visible text.</summary>
public sealed partial class RichTextDocumentTests
{
    /// <summary>The HTML of the document.</summary>
    private const string Html = "ab<strong>cd</strong>ef";

    /// <summary>The visible text of the document.</summary>
    private const string Visible = "abcdef";

    /// <summary>Creates a document with bold text in the middle.</summary>
    /// <returns>The document.</returns>
    private static RichTextDocument Create()
    {
        var document = new RichTextDocument();
        document.SetText(Html);
        return document;
    }
}
