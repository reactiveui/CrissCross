// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

namespace CrissCross.ControlRules.Tests;

/// <summary>Checks which label a search query opens in <see cref="NavigationSuggestions"/>.</summary>
public sealed class NavigationSuggestionsTests
{
    /// <summary>The menu labels in menu order.</summary>
    private static readonly string[] _labels = ["Home page", "Home", "Color picker", "Date picker"];

    /// <summary>An equal label wins over an earlier partial match, and words match in any order and case.</summary>
    /// <param name="query">The submitted query.</param>
    /// <param name="expected">The expected label.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Cultures]
    [Arguments("home", "Home")]
    [Arguments("hom", "Home page")]
    [Arguments("COLOR", "Color picker")]
    [Arguments("picker  date", "Date picker")]
    [Arguments(" page ", "Home page")]
    [Arguments("home picker", null)]
    [Arguments("", null)]
    [Arguments("   ", null)]
    [Arguments(null, null)]
    public async Task FindBest_FindsTheNamedLabel(string? query, string? expected) =>
        await Assert.That(NavigationSuggestions.FindBest(_labels, query)).IsEqualTo(expected);

    /// <summary>A capital I is the capital of a dotted i where the culture says so.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Cultures("en-US", "de-DE", "ja-JP")]
    public async Task FindBest_IgnoresCaseWithADottedI() =>
        await Assert.That(NavigationSuggestions.FindBest(_labels, "PICKER")).IsEqualTo("Color picker");

    /// <summary>Turkish pairs a dotted i with a dotted capital, so only that capital matches.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Cultures("tr-TR", "az-Latn-AZ")]
    public async Task FindBest_IgnoresCaseTheTurkishWay()
    {
        await Assert.That(NavigationSuggestions.FindBest(_labels, "P\u0130CKER")).IsEqualTo("Color picker");
        await Assert.That(NavigationSuggestions.FindBest(_labels, "PICKER")).IsNull();
    }

    /// <summary>An empty menu has no match.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Cultures]
    public async Task FindBest_WithoutLabels_FindsNothing() =>
        await Assert.That(NavigationSuggestions.FindBest([], "home")).IsNull();
}
