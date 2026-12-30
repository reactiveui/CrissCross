// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlNesting"/>.</summary>
public sealed class HtmlNestingTests
{
    /// <summary>The depth the test documents may reach.</summary>
    private const int Depth = 2;

    /// <summary>Checks elements that close themselves or each other do not count as nesting.</summary>
    /// <param name="html">A document no deeper than two elements.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<ul><li>a<li>b<li>c</ul>")]
    [Arguments("<div><br><img><hr></div>")]
    [Arguments("<div><p>a<p>b</div>")]
    [Arguments("<div><!-- <b><b><b> --><script><b><b><b></script></div>")]
    public async Task Check_AllowsShallowDocuments(string html) =>
        await Assert.That(() => HtmlNesting.Check(html, new ControlResourceLimits { MaximumHtmlNestingDepth = Depth })).ThrowsNothing();

    /// <summary>Checks a document nested past the limit is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Check_RefusesDeepDocuments() =>
        await Assert.That(static () => HtmlNesting.Check("<div><div><div>x", new ControlResourceLimits { MaximumHtmlNestingDepth = Depth }))
            .Throws<InvalidDataException>();
}
