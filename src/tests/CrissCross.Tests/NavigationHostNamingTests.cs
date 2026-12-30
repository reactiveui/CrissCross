// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Checks the choice of navigation host names.</summary>
public sealed class NavigationHostNamingTests
{
    /// <summary>The element name used by the tests.</summary>
    private const string Element = "element";

    /// <summary>The owner kind used by the tests.</summary>
    private const string Kind = "Window";

    /// <summary>The instance hash used by the tests.</summary>
    private const int Hash = 0xAB;

    /// <summary>The name made up for <see cref="Kind"/> and <see cref="Hash"/>.</summary>
    private const string Generated = "__crisscross_navhost_Window_000000AB";

    /// <summary>Checks a stored name wins over the element name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Choose_StoredName_Wins() =>
        await Assert.That(NavigationHostNaming.Choose("stored", Element, Kind, Hash)).IsEqualTo("stored");

    /// <summary>Checks a blank stored name leaves the element name.</summary>
    /// <param name="stored">The blank stored name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments(" ")]
    public async Task Choose_BlankStoredName_TakesTheElementName(string? stored) =>
        await Assert.That(NavigationHostNaming.Choose(stored, Element, Kind, Hash)).IsEqualTo(Element);

    /// <summary>Checks a name is made up when neither is given.</summary>
    /// <param name="element">The blank element name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null)]
    [Arguments("\t")]
    public async Task Choose_NoName_MakesOneUp(string? element) =>
        await Assert.That(NavigationHostNaming.Choose(null, element, Kind, Hash)).IsEqualTo(Generated);

    /// <summary>Checks settling records that a name was made up, and keeps the record when settled again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settle_MadeUpName_StaysMarked()
    {
        NavigationHostNameState state = default;

        var first = NavigationHostNaming.Settle(ref state, null, Kind, Hash);
        var second = NavigationHostNaming.Settle(ref state, Element, Kind, Hash);

        await Assert.That(first).IsEqualTo(Generated);
        await Assert.That(second).IsEqualTo(Generated);
        await Assert.That(state).IsEqualTo(new(Generated, true));
    }

    /// <summary>Checks a name taken from the element is not marked as made up.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settle_ElementName_IsNotMarked()
    {
        NavigationHostNameState state = default;

        _ = NavigationHostNaming.Settle(ref state, Element, Kind, Hash);

        await Assert.That(state).IsEqualTo(new(Element, false));
    }
}
