// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Linq;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.DocxListFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DocxDocumentConverter</c>.</summary>
public sealed partial class DocxDocumentConverterTests
{
    /// <summary>Checks a list is the same after it was saved to a Word document and opened again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task List_IsKept()
    {
        Lists.Sample(static list => Describe(Open(DocxDocumentConverter.ToDocx(Write(list)))) == Describe(list), print: Describe);
        await Assert.That(Describe(Open(DocxDocumentConverter.ToDocx("<ul><li>a</li></ul>")))).IsEqualTo($"{Bullet}[a]");
    }

    /// <summary>Checks the numbers go on after a paragraph that interrupts a list, as they do in Word.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task InterruptedList_GoesOn()
    {
        const int start = 4;
        const int interruption = 2;
        var package = DocxDocumentConverter.ToDocx(Write(new("decimal", start, [new("a", null), new("b", null), new("text", null), new("c", null)])));
        var lists = Parse(DocxDocumentConverter.ToHtml(RemoveNumber(package, interruption))).QuerySelectorAll("ol");

        await Assert.That(lists.Count).IsEqualTo(interruption);
        await Assert.That(Describe(lists[0])).IsEqualTo("decimal 4[a,b]");
        await Assert.That(Describe(lists[1])).IsEqualTo("decimal 6[c]");
    }

    /// <summary>Checks a nested list starts again under each item, even after the list was interrupted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NestedList_StartsAgainUnderEachItem()
    {
        const int interruption = 2;
        var package = DocxDocumentConverter.ToDocx("<ol><li>a</li><li>b</li><li>text</li><li>c</li><li>d</li><li>e</li></ol>");
        package = RemoveNumber(package, interruption, nested: [1, interruption + interruption]);
        var lists = Parse(DocxDocumentConverter.ToHtml(package)).QuerySelectorAll("ol:not(li ol)");

        await Assert.That(Describe(lists[0])).IsEqualTo("decimal 1[a decimal 1[b]]");
        await Assert.That(Describe(lists[1])).IsEqualTo("decimal 2[c decimal 1[d],e]");
    }
}
