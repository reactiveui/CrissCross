// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Property tests for <see cref="ActionViews"/>.</summary>
public sealed class ActionViewsPropertyTests
{
    /// <summary>Checks the root holds the parts it is given, in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateRoot_HoldsThePartsInOrder() =>
        await Assert.That(static () => Gen.Int[0, 6].Sample(HoldsInOrder, threads: 1)).ThrowsNothing();

    /// <summary>Checks a root built from a number of parts holds each at its own position.</summary>
    /// <param name="count">The number of parts.</param>
    /// <returns><see langword="true"/> when the root matches.</returns>
    private static bool HoldsInOrder(int count)
    {
        var parts = new View[count];
        for (var i = 0; i < count; i++)
        {
            parts[i] = new Label();
        }

        var root = ActionViews.CreateRoot(1D, parts);
        var matches = root.Children.Count == count;
        for (var i = 0; matches && i < count; i++)
        {
            matches = ReferenceEquals(root.Children[i], parts[i]);
        }

        return matches;
    }
}
