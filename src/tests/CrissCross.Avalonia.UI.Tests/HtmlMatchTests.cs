// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlMatch"/>.</summary>
public sealed class HtmlMatchTests
{
    /// <summary>Checks elements are matched by name, attribute or both, and other nodes never.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Matches_MatchesNameAndAttribute()
    {
        var body = HtmlDocumentParser.Parse("<a href=x>t</a>").Body!;
        var link = body.FirstElementChild!;

        await Assert.That(new HtmlMatch(null).Matches(link)).IsTrue();
        await Assert.That(new HtmlMatch("a", "href").Matches(link)).IsTrue();
        await Assert.That(new HtmlMatch("b").Matches(link)).IsFalse();
        await Assert.That(new HtmlMatch("a", "name").Matches(link)).IsFalse();
        await Assert.That(new HtmlMatch(null).Matches(link.FirstChild!)).IsFalse();
    }
}
