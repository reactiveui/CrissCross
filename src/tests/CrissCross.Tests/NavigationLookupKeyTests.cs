// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>NavigationLookupKey</c>.</summary>
public sealed class NavigationLookupKeyTests
{
    /// <summary>Provides the primary contract used by navigation scenarios.</summary>
    private const string PrimaryContract = "primary";

    /// <summary>Checks keys with the same parts are equal and others are not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MatchingKeys_AreEqual()
    {
        var lookup = new NavigationLookupKey(
            NavigationSourceKind.ViewModel,
            typeof(TestNavigationViewModel),
            null);
        var sameLookup = new NavigationLookupKey(
            NavigationSourceKind.ViewModel,
            typeof(TestNavigationViewModel),
            null);
        var differentLookup = new NavigationLookupKey(
            NavigationSourceKind.View,
            typeof(TestNavigationViewModel),
            null);
        await Assert.That(lookup.Equals((object?)sameLookup)).IsTrue();
        await Assert.That(lookup == sameLookup).IsTrue();
        await Assert.That(lookup != differentLookup).IsTrue();
        await Assert.That(lookup.GetHashCode()).IsEqualTo(sameLookup.GetHashCode());
    }

    /// <summary>Checks equality between keys and against nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Equality_UsesKindTypeAndContract()
    {
        var lookup = new NavigationLookupKey(NavigationSourceKind.View, typeof(string), PrimaryContract);
        var sameLookup = new NavigationLookupKey(NavigationSourceKind.View, typeof(string), PrimaryContract);
        var differentLookup = new NavigationLookupKey(NavigationSourceKind.ViewModel, typeof(string), PrimaryContract);
        await Assert.That(lookup == sameLookup).IsTrue();
        await Assert.That(lookup != differentLookup).IsTrue();
        await Assert.That(lookup.Equals((object?)null)).IsFalse();
    }
}
