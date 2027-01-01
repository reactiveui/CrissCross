// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
#else
using CrissCross.Avalonia.UI.Controls.BBCode;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>BbCodeNode</c> and the way the parser fills it.</summary>
public sealed class BbCodeNodeTests
{
    /// <summary>Attributes made on first use stay with their node.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Attributes_AreKeptOnceAsked()
    {
        var node = new BbCodeNode("b", null, null, "[b]");

        node.Attributes["Key"] = "value";

        await Assert.That(node.Attributes["key"]).IsEqualTo("value");
    }

    /// <summary>A node equals only itself.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Equals_ComparesTheNodeItself()
    {
        var node = new BbCodeNode("text");
        var twin = new BbCodeNode("text");

        await Assert.That(node.Equals(node)).IsTrue();
        await Assert.That(node.Equals(twin)).IsFalse();
        await Assert.That(node.GetHashCode()).IsEqualTo(node.GetHashCode());
    }

    /// <summary>A tag with nothing inside has no text, and text nodes hold no children.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetText_IsEmptyForAnEmptyTag()
    {
        await Assert.That(new BbCodeNode("b", null, null, "[b]").GetText()).IsEqualTo(string.Empty);
        await Assert.That(new BbCodeNode("text").Children.Count).IsEqualTo(0);
    }

    /// <summary>Text around tags, and brackets that are not tags, are kept in order.</summary>
    /// <param name="source">The source.</param>
    /// <param name="expected">The top level nodes, joined by bars.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("a[b]c[/b]d", "a|<b>c|d")]
    [Arguments("a[ ]b[", "a[ ]b[")]
    [Arguments("x[/i]y", "x|[/i]|y")]
    [Arguments("[br/]z", "<br>|z")]
    [Arguments("[url=http://a.example/]go[/URL]", "<url>go")]
    public async Task Parse_SlicesTheSource(string source, string expected)
    {
        var nodes = new BbCodeParser(source).Parse().Children;

        var parts = new string?[nodes.Count];
        for (var i = 0; i < parts.Length; i++)
        {
            parts[i] = nodes[i].IsText ? nodes[i].Text : $"<{nodes[i].Name}>{nodes[i].GetText()}";
        }

        var shown = string.Join('|', parts);

        await Assert.That(shown).IsEqualTo(expected);
    }

    /// <summary>Shorthand values and named attributes are read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_ReadsValuesAndAttributes()
    {
        var nodes = new BbCodeParser("[color='red']a[/color][img width=3 alt=\"b c\"]d[/img][b =]e[/b]").Parse().Children;

        await Assert.That(nodes[0].Value).IsEqualTo("red");
        await Assert.That(nodes[1].Attributes["width"]).IsEqualTo("3");
        await Assert.That(nodes[1].Attributes["alt"]).IsEqualTo("b c");
        await Assert.That(nodes[2].Value).IsEqualTo(string.Empty);
    }
}
