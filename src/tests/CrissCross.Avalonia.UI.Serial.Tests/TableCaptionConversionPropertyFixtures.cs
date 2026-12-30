// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the table caption conversion tests share.</summary>
internal static class TableCaptionConversionPropertyFixtures
{
    /// <summary>The number of documents each property is given.</summary>
    internal const int Samples = 25;

    /// <summary>Documents with a caption, as bare or paragraph content, with or without a cell after it.</summary>
    internal static readonly Gen<Drawn<string, string>> Documents = Gen.Select(Gen.Char['a', 'z'].Array[1, 8], Gen.Bool, Gen.Bool, Drawn.Of).Select(
        static (letters, isParagraph, hasCell) =>
        {
            var caption = new string(letters);
            var content = isParagraph ? $"<p>{caption}</p>" : caption;
            var rows = hasCell ? "<tr><td>cell</td></tr>" : string.Empty;
            return new Drawn<string, string>($"<p>before</p><table><caption>{content}</caption>{rows}</table>", caption);
        });

    /// <summary>Determines whether the caption is drawn once, before any cell.</summary>
    /// <param name="html">The converted document.</param>
    /// <param name="caption">The caption.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    internal static bool IsKept(string html, string caption)
    {
        var text = HtmlTextProjection.Create(html).Text;
        var found = text.IndexOf(caption, StringComparison.Ordinal);
        var cell = text.IndexOf("cell", StringComparison.Ordinal);
        return found >= 0 && (cell < 0 || found < cell);
    }
}
