// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Border = Avalonia.Controls.Border;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text table style tests share.</summary>
internal static class RichTextTableStyleFixtures
{
    /// <summary>The table width used for measurement.</summary>
    internal const double TableWidth = 240;

    /// <summary>The authored border width.</summary>
    internal const double BorderWidth = 3;

    /// <summary>The authored content padding.</summary>
    internal const double ContentPadding = 8;

    /// <summary>The independent border widths in CSS side order.</summary>
    internal static readonly Thickness EdgeWidths = new(1, 2, 3, 4);

    /// <summary>Reads the style of a table cell.</summary>
    /// <param name="style">The style.</param>
    /// <returns>The settings that could be read.</returns>
    internal static RichTableCellStyle ReadCell(string style)
    {
        var cell = HtmlDocumentParser.Parse(string.Empty).CreateElement("td");
        cell.SetAttribute(nameof(style), style);
        return RichTableCellStyle.Read(cell);
    }

    /// <summary>Finds the actual cell border created by the table renderer.</summary>
    /// <param name="presenter">The measured document presenter.</param>
    /// <returns>The rendered table cell border.</returns>
    /// <exception cref="InvalidOperationException">The table renderer did not create a cell border.</exception>
    internal static Border FindCellBorder(FormattedTextPresenter presenter)
    {
        foreach (var visual in presenter.GetVisualDescendants())
        {
            if (visual is Border { Child: FormattedTextPresenter } border)
            {
                return border;
            }
        }

        throw new InvalidOperationException("The table renderer did not create a cell border.");
    }
}
