// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.ControlRules;

/// <summary>Finds menu labels that match the text in the search box.</summary>
internal static class NavigationSuggestions
{
    /// <summary>Finds the label that a submitted query names.</summary>
    /// <param name="labels">The menu labels.</param>
    /// <param name="query">The submitted query.</param>
    /// <returns>The equal label, or the first one that contains every word. Null means a blank query or no match.</returns>
    internal static string? FindBest(IReadOnlyList<string> labels, string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return null;
        }

        var words = GetWords(query!);
        string? first = null;
        for (var index = 0; index < labels.Count; index++)
        {
            var label = labels[index];
            if (string.Equals(label, query, StringComparison.CurrentCultureIgnoreCase))
            {
                return label;
            }

            if (first is null && ContainsAll(label, words))
            {
                first = label;
            }
        }

        return first;
    }

    /// <summary>Splits a query into words.</summary>
    /// <param name="query">The query.</param>
    /// <returns>The words without spaces.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string[] GetWords(string query) =>
        query.Split(default(char[]), StringSplitOptions.RemoveEmptyEntries);

    /// <summary>Checks whether a label contains every word.</summary>
    /// <param name="label">The label.</param>
    /// <param name="words">The words.</param>
    /// <returns>True if no word is missing.</returns>
    private static bool ContainsAll(string label, string[] words)
    {
        foreach (var word in words)
        {
            if (label.IndexOf(word, StringComparison.CurrentCultureIgnoreCase) < 0)
            {
                return false;
            }
        }

        return true;
    }
}
