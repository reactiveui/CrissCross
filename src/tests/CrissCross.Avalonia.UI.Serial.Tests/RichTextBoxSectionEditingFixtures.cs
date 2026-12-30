// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
#if REACTIVELIST_REACTIVE
using RichTextBox = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using RichTextBox = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box section editing tests share.</summary>
internal static class RichTextBoxSectionEditingFixtures
{
    /// <summary>Two paragraphs.</summary>
    internal const string TwoParagraphs = "<p>One</p><p>Two</p>";

    /// <summary>The name of a paragraph style.</summary>
    internal const string StyleName = "Quote";

    /// <summary>The look of a paragraph style.</summary>
    internal const string StyleCss = "color:red";

    /// <summary>The identifier of the section.</summary>
    internal const string SectionId = "wide";

    /// <summary>The first number of a restarted list.</summary>
    internal const int RestartedNumber = 5;

    /// <summary>The size of the section's pages.</summary>
    internal static readonly Size PageSize = new(600, 300);

    /// <summary>The space around the text of the section's pages.</summary>
    internal static readonly Thickness PagePadding = new(10, 20, 30, 40);

    /// <summary>Creates an editor.</summary>
    /// <param name="html">The document.</param>
    /// <returns>The editor.</returns>
    internal static RichTextBox CreateEditor(string html)
    {
        var editor = new RichTextBox();
        editor.SetHtml(html);
        return editor;
    }
}
