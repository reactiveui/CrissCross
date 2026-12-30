// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>CsCheck properties for <see cref="NavigationPages"/>.</summary>
public sealed class NavigationPagesPropertyTests
{
    /// <summary>Any run of visits matches a model that keeps only pages that were made and are to be kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Remember_MatchesAModelOfKeptPages() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, 2], Gen.Bool, Gen.Bool, Drawn.Of).Array[0, 12].Sample(static visits =>
        {
            Type[] types = [typeof(int), typeof(string), typeof(bool)];
            Dictionary<Type, object> pages = [];
            Dictionary<Type, object> model = [];
            foreach (var (index, isKept, isMade) in visits)
            {
                var type = types[index];
                var made = isMade ? new object() : null;
                var expected = isKept && model.TryGetValue(type, out var kept) ? kept : made;
                if (isKept && expected is not null)
                {
                    model[type] = expected;
                }

                if (!ReferenceEquals(NavigationPages.Remember(pages, type, isKept, () => made), expected))
                {
                    return false;
                }
            }

            return pages.Count == model.Count;
        })).ThrowsNothing();
}
