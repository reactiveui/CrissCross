// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="CssCompoundSelector"/>.</summary>
public sealed class CssCompoundSelectorTests
{
    /// <summary>Checks which selectors are supported.</summary>
    /// <param name="selector">The selector.</param>
    /// <param name="supported">Whether it is.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("p", true)]
    [Arguments("*", true)]
    [Arguments(".a", true)]
    [Arguments("#a", true)]
    [Arguments("*.a", true)]
    [Arguments("p.a.b#c", true)]
    [Arguments("h1", true)]
    [Arguments("-a", true)]
    [Arguments("._a", true)]
    [Arguments("", false)]
    [Arguments("1", false)]
    [Arguments("-", false)]
    [Arguments("-1", false)]
    [Arguments(".", false)]
    [Arguments(".1", false)]
    [Arguments("p.", false)]
    [Arguments("p q", false)]
    [Arguments("p*", false)]
    [Arguments("?", false)]
    public async Task Parse_ReadsCompoundSelectors(string selector, bool supported) =>
        await Assert.That(CssCompoundSelector.Parse(selector) is not null).IsEqualTo(supported);

    /// <summary>Checks which elements a selector selects.</summary>
    /// <param name="selector">The selector.</param>
    /// <param name="expected">Whether it selects the paragraph.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("p", true)]
    [Arguments("P", true)]
    [Arguments("*", true)]
    [Arguments("div", false)]
    [Arguments(".one", true)]
    [Arguments(".two", true)]
    [Arguments("p.one.two", true)]
    [Arguments(".One", false)]
    [Arguments(".on", false)]
    [Arguments("#id", true)]
    [Arguments("#ID", false)]
    [Arguments("p#id.two", true)]
    public async Task Matches_SelectsElements(string selector, bool expected)
    {
        var paragraph = HtmlDocumentParser.Parse("<p id=id class=' one\ttwo '>").Body!.FirstElementChild!;

        await Assert.That(CssCompoundSelector.Parse(selector)!.Matches(paragraph)).IsEqualTo(expected);
    }

    /// <summary>Checks an element of a drawing is named in its own case, and an element with no classes has none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Matches_KeepsTheCaseOfDrawingNames()
    {
        var clip = HtmlDocumentParser.Parse("<svg><clippath/>").Body!.FirstElementChild!.FirstElementChild!;

        await Assert.That(CssCompoundSelector.Parse("clipPath")!.Matches(clip)).IsTrue();
        await Assert.That(CssCompoundSelector.Parse("clippath")!.Matches(clip)).IsFalse();
        await Assert.That(CssCompoundSelector.Parse(".a")!.Matches(clip)).IsFalse();
        await Assert.That(CssCompoundSelector.Parse("#a")!.Matches(clip)).IsFalse();
    }
}
