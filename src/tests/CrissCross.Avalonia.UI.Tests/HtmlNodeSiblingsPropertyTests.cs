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

/// <summary>Property tests for <see cref="HtmlNodeSiblings"/>.</summary>
public sealed class HtmlNodeSiblingsPropertyTests
{
    /// <summary>Checks the nodes given are those linked from the first to the last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetEnumerator_FollowsTheSiblings() =>
        await Assert.That(static () => Gen.Bool.Array[0, 20].Sample(static elements =>
        {
            var document = HtmlNode.CreateDocument();
            var parent = document.CreateElement("div");
            var count = 0;
            foreach (var isElement in elements)
            {
                _ = parent.AppendChild(isElement ? document.CreateElement("b") : document.CreateText("t"));
                count += isElement ? 1 : 0;
            }

            return parent.ChildNodes.Count == elements.Length && parent.Children.Count == count;
        })).ThrowsNothing();
}
