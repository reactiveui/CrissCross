// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the html text projection edit tests share.</summary>
internal static class HtmlTextProjectionEditPropertyFixtures
{
    /// <summary>The most characters one edit removes.</summary>
    internal const int MostRemoved = 3;

    /// <summary>The most pieces in one document.</summary>
    internal const int MostPieces = 3;

    /// <summary>Words, and the starts of references that more letters can finish.</summary>
    internal static readonly Gen<string> Words = Gen.OneOf(
        Gen.OneOf(Gen.Const("alpha"), Gen.Const("beta gamma"), Gen.Const("pumps and valves"), Gen.Const("x y")),
        Gen.OneOf(Gen.Const("&amp"), Gen.Const("&no"), Gen.Const("&notin"), Gen.Const("&#x4"), Gen.Const("&lt;ab&gt;")),
        Gen.OneOf(Gen.Const("<table><tr>lost<td>kept</td></tr>moved</table>"), Gen.Const("<b>bo<i>th</b>end</i>"), Gen.Const("<pre>\nkeep</pre>")),
        Gen.OneOf(Gen.Const("<p>end of a line</p>"), Gen.Const("<ul><li>one</li><li>two </li></ul>"), Gen.Const("<table><tr><td>cell</td><td>next</td></tr></table>")),
        Gen.OneOf(Gen.Const("<p>lead <b>bold</b> tail<br></p>"), Gen.Const("<h2>head</h2>"), Gen.Const("a <3 <img src=a> b<![CDATA[c]]>")));

    /// <summary>What one edit types.</summary>
    internal static readonly Gen<string> Typed = Gen.OneOf(
        Gen.Const(string.Empty),
        Gen.Const("e"),
        Gen.Const("tin"),
        Gen.Const("9"),
        Gen.Const(" "),
        Gen.Const("an d"),
        Gen.Const(" a "),
        Gen.Const("."),
        Gen.Const("t;"),
        Gen.Const("<i>"));

    /// <summary>Determines whether a character is a letter or a space.</summary>
    /// <param name="character">The character.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    internal static bool IsLetterOrSpace(char character) => char.IsAsciiLetter(character) || character == ' ';

    /// <summary>Makes one edit inside a word and compares what is carried across it with what reading the result finds.</summary>
    /// <param name="source">The source before the edit.</param>
    /// <param name="pick">Chooses the place of the edit.</param>
    /// <param name="removed">The most characters to remove.</param>
    /// <param name="typed">The characters to type.</param>
    /// <returns><see langword="true"/> when they agree.</returns>
    internal static bool Matches(string source, int pick, int removed, string typed)
    {
        var places = new List<int>();
        for (var index = 1; index < source.Length; index++)
        {
            if (IsLetterOrSpace(source[index - 1]) && (IsLetterOrSpace(source[index]) || source[index] == '<'))
            {
                places.Add(index);
            }
        }

        if (places.Count == 0)
        {
            return true;
        }

        var place = places[pick % places.Count];
        var length = 0;
        while (length < removed && place + length < source.Length && IsLetterOrSpace(source[place + length]))
        {
            length++;
        }

        var edited = new StringBuilder(source).Remove(place, length).Insert(place, typed).ToString();
        var limits = ControlResourceLimits.Default;
        var previous = HtmlTextProjection.Create(source, limits);
        _ = previous.GetSourceInsertionOffset(0);
        return Describe(HtmlTextProjection.Create(edited, limits, previous)) == Describe(HtmlTextProjection.Create(edited, limits));
    }

    /// <summary>Writes out everything a projection answers.</summary>
    /// <param name="projection">The projection.</param>
    /// <returns>The text with the positions of each character.</returns>
    internal static string Describe(HtmlTextProjection projection)
    {
        var described = new StringBuilder(projection.Text);
        for (var index = 0; index <= projection.Length; index++)
        {
            _ = described.Append(projection.GetSourceRange(index, 1)).Append(projection.GetSourceInsertionOffset(index));
        }

        for (var offset = 0; offset <= projection.Source.Length; offset++)
        {
            _ = described.Append(projection.GetTextOffset(offset)).Append(',');
        }

        return described.ToString();
    }
}
