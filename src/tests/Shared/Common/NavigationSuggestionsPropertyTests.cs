// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Checks the rules of <c>NavigationSuggestions</c>.</summary>
public sealed class NavigationSuggestionsPropertyTests
{
    /// <summary>A label that equals the query wins, else the first label with every word of it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task FindBest_MatchesAPlainSearch() =>
        await Assert.That(static () => Gen.Select(Gen.String[Gen.Char["ab "], 0, 5].Array[0, 6], Gen.String[Gen.Char["ab "], 0, 4], Drawn.Of).Sample(static (labels, query) =>
        {
            string? expected = null;
            if (!string.IsNullOrWhiteSpace(query))
            {
                var words = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                expected = Array.Find(labels, label => string.Equals(label, query, StringComparison.CurrentCultureIgnoreCase))
                    ?? Array.Find(labels, label => Array.TrueForAll(words, word => label.Contains(word, StringComparison.CurrentCultureIgnoreCase)));
            }

            return string.Equals(NavigationSuggestions.FindBest(labels, query), expected, StringComparison.Ordinal);
        })).ThrowsNothing();
}
