// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;

namespace CrissCross.ControlRules;

/// <summary>Selects the suggestions that fit a search text.</summary>
internal static class SuggestionFilter
{
    /// <summary>The character between the words.</summary>
    private const char WordSeparator = ' ';

    /// <summary>Gets the items whose text contains every word of the search text. Case is ignored.</summary>
    /// <param name="items">All items.</param>
    /// <param name="text">The search text, with spaces between its words.</param>
    /// <param name="getText">Gets the text of an item.</param>
    /// <returns>The items that fit, in their original order. A search text without words returns the original list.</returns>
    internal static IList Filter(IList items, string text, Func<object, string> getText)
    {
        var words = text.AsSpan().Trim(WordSeparator);
        if (words.IsEmpty)
        {
            return items;
        }

        var matches = new List<object>();
        for (var i = 0; i < items.Count; i++)
        {
            if (items[i] is not { } item || !ContainsAll(getText(item).AsSpan(), words))
            {
                continue;
            }

            matches.Add(item);
        }

        return matches;
    }

    /// <summary>Checks whether a text contains all words. The words are read in place.</summary>
    /// <param name="text">The text.</param>
    /// <param name="words">The words, separated by spaces.</param>
    /// <returns>True if the text contains each word; otherwise, false.</returns>
    private static bool ContainsAll(ReadOnlySpan<char> text, ReadOnlySpan<char> words)
    {
        while (!words.IsEmpty)
        {
            var end = words.IndexOf(WordSeparator);
            var word = end < 0 ? words : words[..end];
            words = end < 0 ? default : words[(end + 1)..];
            if (!word.IsEmpty && text.IndexOf(word, StringComparison.OrdinalIgnoreCase) < 0)
            {
                return false;
            }
        }

        return true;
    }
}
