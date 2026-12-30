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

/// <summary>Property tests for <see cref="HtmlNode"/>.</summary>
public sealed class HtmlNodePropertyTests
{
    /// <summary>The most moves of a sample.</summary>
    private const int MostMoves = 30;

    /// <summary>The number of nodes that are moved.</summary>
    private const int Nodes = 6;

    /// <summary>Checks moving nodes keeps each list of children the same as a list that is changed in the same way.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InsertBefore_AgreesWithAList() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, Nodes - 1], Gen.Int[0, Nodes - 1], Gen.Int[0, Nodes], Drawn.Of).Array[0, MostMoves].Sample(static moves =>
        {
            var document = HtmlNode.CreateDocument();
            var parent = document.CreateElement("div");
            var nodes = new HtmlNode[Nodes];
            for (var index = 0; index < nodes.Length; index++)
            {
                nodes[index] = document.CreateElement("b");
            }

            var model = new List<HtmlNode>();
            foreach (var (first, second, kind) in moves)
            {
                var child = nodes[first];
                var reference = model.Contains(nodes[second]) ? nodes[second] : null;
                if (kind == 0)
                {
                    child.Remove();
                    _ = model.Remove(child);
                    continue;
                }

                _ = parent.InsertBefore(child, reference);
                if (child == reference)
                {
                    continue;
                }

                _ = model.Remove(child);
                model.Insert(reference is null ? model.Count : model.IndexOf(reference), child);
            }

            var backwards = new List<HtmlNode>();
            for (var node = parent.LastChild; node is not null; node = node.PreviousSibling)
            {
                backwards.Insert(0, node);
            }

            return parent.ChildNodes.SequenceEqual(model) && backwards.SequenceEqual(model) && model.TrueForAll(node => node.Parent == parent);
        })).ThrowsNothing();

    /// <summary>Checks a copy of any document is written the same.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Clone_IsWrittenAsTheOriginalIs() =>
        await Assert.That(static () => HtmlMarkupGenerators.Markup.Sample(static html =>
        {
            var document = HtmlDocumentParser.Parse(html);
            return HtmlTreeText.Write(document.Clone(true)) == HtmlTreeText.Write(document);
        })).ThrowsNothing();
}
