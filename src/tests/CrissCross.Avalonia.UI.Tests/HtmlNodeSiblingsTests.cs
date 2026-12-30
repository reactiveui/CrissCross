// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlNodeSiblings"/>.</summary>
public sealed class HtmlNodeSiblingsTests
{
    /// <summary>The elements of the sample.</summary>
    private const int Elements = 2;

    /// <summary>The nodes of the sample.</summary>
    private const int AllNodes = 4;

    /// <summary>Checks nodes or elements are given, and one may be removed while it is looked at.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetEnumerator_GivesNodesAndAllowsRemoval()
    {
        var div = HtmlDocumentParser.Parse("<div>a<b></b><!--c--><i></i></div>").Body!.FirstElementChild!;

        await Assert.That(div.ChildNodes.Count).IsEqualTo(AllNodes);
        await Assert.That(div.Children.Count).IsEqualTo(Elements);
        await Assert.That(HtmlTreeText.Names(div.Children)).IsEqualTo("b,i");
        var untyped = ((System.Collections.IEnumerable)div.ChildNodes).GetEnumerator();
        await Assert.That(untyped.MoveNext()).IsTrue();
        await Assert.That(untyped.Current).IsSameReferenceAs(div.FirstChild);
        foreach (var child in div.ChildNodes)
        {
            child.Remove();
        }

        await Assert.That(div.FirstChild).IsNull();
    }

    /// <summary>Checks an enumerator cannot be reset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Reset_IsNotSupported()
    {
        var document = HtmlDocumentParser.Parse("a");

        await Assert.That(() =>
        {
            using var enumerator = document.ChildNodes.GetEnumerator();
            _ = enumerator.MoveNext();
            _ = enumerator.Current;
            enumerator.Reset();
        }).Throws<NotSupportedException>();
    }
}
