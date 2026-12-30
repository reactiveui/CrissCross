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

/// <summary>Property tests for <see cref="CssCompoundSelector"/>.</summary>
public sealed class CssCompoundSelectorPropertyTests
{
    /// <summary>The characters of the selector forms that are not supported.</summary>
    private static readonly System.Buffers.SearchValues<char> Unsupported = System.Buffers.SearchValues.Create(" >:[");

    /// <summary>Checks a class selector selects the elements whose class list holds the class.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Matches_AgreesWithTheClassList() =>
        await Assert.That(static () => Gen.Select(Gen.OneOf("a", "b", "ab").Array[0, 4], Gen.OneOf("a", "b", "ab"), Gen.OneOf(" ", "\t", "  "), Drawn.Of).Sample(static (classes, wanted, space) =>
        {
            var element = HtmlNode.CreateDocument().CreateElement("p");
            element.SetAttribute("class", string.Join(space, classes));
            return CssCompoundSelector.Parse($".{wanted}")!.Matches(element) == classes.Contains(wanted);
        })).ThrowsNothing();

    /// <summary>Checks any text is read or refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parse_AcceptsAnyText() =>
        await Assert.That(static () => Gen.String["ap1-_.#* >:["].Sample(static text => CssCompoundSelector.Parse(text) is null || text.AsSpan().IndexOfAny(Unsupported) < 0))
            .ThrowsNothing();
}
