// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// The insertion modes of the tree construction rules of the HTML standard. The order matters to the choices made by mode: the
/// modes whose text is handled before the body come first, and the body, whose rules are the fallback of every choice, comes last,
/// so that no choice has a place for a mode that cannot reach it.
/// </summary>
internal enum HtmlInsertionMode
{
    /// <summary>Before the document type.</summary>
    Initial = 0,

    /// <summary>Before the root element.</summary>
    BeforeHtml = 1,

    /// <summary>Before the head.</summary>
    BeforeHead = 2,

    /// <summary>In the head.</summary>
    InHead = 3,

    /// <summary>In a noscript element of the head.</summary>
    InHeadNoScript = 4,

    /// <summary>After the head.</summary>
    AfterHead = 5,

    /// <summary>In a column group.</summary>
    InColumnGroup = 6,

    /// <summary>In an element whose content is text.</summary>
    Text = 7,

    /// <summary>In a table.</summary>
    InTable = 8,

    /// <summary>In a caption.</summary>
    InCaption = 9,

    /// <summary>In a table body.</summary>
    InTableBody = 10,

    /// <summary>In a table row.</summary>
    InRow = 11,

    /// <summary>In a table cell.</summary>
    InCell = 12,

    /// <summary>In a template.</summary>
    InTemplate = 13,

    /// <summary>After the body.</summary>
    AfterBody = 14,

    /// <summary>In a frameset.</summary>
    InFrameset = 15,

    /// <summary>After a frameset.</summary>
    AfterFrameset = 16,

    /// <summary>After the root element of a document with a body.</summary>
    AfterAfterBody = 17,

    /// <summary>After the root element of a document with a frameset.</summary>
    AfterAfterFrameset = 18,

    /// <summary>In text that is directly in a table.</summary>
    InTableText = 19,

    /// <summary>In the body.</summary>
    InBody = 20,
}
