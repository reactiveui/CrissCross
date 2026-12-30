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

/// <summary>Property tests for <see cref="HtmlMatch"/>.</summary>
public sealed class HtmlMatchPropertyTests
{
    /// <summary>Checks a match agrees with looking at the name and attribute.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Matches_AgreesWithTheElement() =>
        await Assert.That(static () => Gen.Select(Gen.OneOf("a", "b"), Gen.Bool, Gen.OneOf(null, "a", "b"), Gen.OneOf(null, "x"), Drawn.Of).Sample(static (name, has, wanted, attribute) =>
        {
            var element = HtmlNode.CreateDocument().CreateElement(name);
            if (has)
            {
                element.SetAttribute("x", "1");
            }

            return new HtmlMatch(wanted, attribute).Matches(element) == ((wanted is null || wanted == name) && (attribute is null || has));
        })).ThrowsNothing();
}
