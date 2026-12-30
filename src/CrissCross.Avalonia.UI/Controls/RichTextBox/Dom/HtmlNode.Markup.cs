// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Reading and writing a node as markup.</summary>
internal sealed partial class HtmlNode
{
    /// <summary>Gets or sets the markup of what an element holds. Of a template it is the markup of its content.</summary>
    internal string InnerHtml
    {
        get => HtmlWriter.WriteString(this, includeSelf: false);
        set
        {
            var target = TemplateContent ?? this;
            var parsed = HtmlDocumentParser.ParseFragment(value, this);
            target.RemoveChildren();
            while (parsed.FirstChild is { } child)
            {
                target.Link(child, null);
            }
        }
    }

    /// <summary>Gets the markup of the node with what it holds.</summary>
    internal string OuterHtml => HtmlWriter.WriteString(this, includeSelf: true);

    /// <summary>Writes the node as markup.</summary>
    /// <returns>The markup: of a document or the content of a template, everything it holds.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal string ToHtml() => OuterHtml;
}
