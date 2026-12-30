// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="BreadcrumbTrail"/>.</summary>
public sealed class BreadcrumbTrailPropertyTests
{
    /// <summary>Checks going back to a crumb keeps the trail up to its first appearance.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IndexOfAndRemoveAfter_MatchAPlainList() =>
        await Assert.That(static () => Gen.Int[0, 3].Array[0, 8].Sample(static picks =>
        {
            Type[] types = [typeof(int), typeof(string), typeof(bool), typeof(char)];
            List<Type> trail = [];
            foreach (var pick in picks)
            {
                trail.Add(types[pick]);
            }

            var index = BreadcrumbTrail.IndexOf(trail, trail.Count, static (items, i) => items[i], typeof(string));
            if (index != trail.IndexOf(typeof(string)))
            {
                return false;
            }

            if (index < 0)
            {
                return true;
            }

            var expected = trail.GetRange(0, index + 1);
            BreadcrumbTrail.RemoveAfter(trail, trail.Count, index, static (items, i) => items.RemoveAt(i));
            return trail.SequenceEqual(expected);
        })).ThrowsNothing();

    /// <summary>Checks showing a type leaves a trail that ends at it: cut back to it, or with it added.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_LeavesTheTrailEndingAtTheType() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, 3].Array[0, 8], Gen.Int[0, 3], Drawn.Of).Sample(static (picks, shown) =>
        {
            Type[] types = [typeof(int), typeof(string), typeof(bool), typeof(char)];
            List<Type> trail = [];
            foreach (var pick in picks)
            {
                trail.Add(types[pick]);
            }

            var index = trail.IndexOf(types[shown]);
            var expected = index < 0 ? new List<Type>(trail) { types[shown] } : trail.GetRange(0, index + 1);
            BreadcrumbTrail.Show(
                trail,
                trail.Count,
                types[shown],
                null,
                static (items, i) => items[i],
                static (items, i) => items.RemoveAt(i),
                static (items, type, _) => items.Add(type));
            return trail.SequenceEqual(expected);
        })).ThrowsNothing();
}
