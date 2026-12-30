// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Reactive.Tests;

/// <summary>Tests <see cref="NavigationLookupKey"/>.</summary>
public sealed class NavigationLookupKeyTests
{
    /// <summary>Provides the requested page size for value-object coverage.</summary>
    private const int PageSize = 10;

    /// <summary>Provides the normalized navigation contract used for normalization coverage.</summary>
    private const string Contract = "contract";

    /// <summary>Provides the padded navigation contract used for normalization coverage.</summary>
    private const string PaddedContract = " contract ";

    /// <summary>Provides an alternate contract used for normalization coverage.</summary>
    private const string OtherContract = "other";

    /// <summary>Provides the shared status field key.</summary>
    private const string StatusField = "status";

    /// <summary>Verifies navigation and filter value objects retain fallback, normalization, and display states.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationAndFilterValueObjects_ProjectFallbackAndDistinctStates()
    {
        var lookup = new NavigationLookupKey(NavigationSourceKind.View, typeof(string), null);
        var sameLookup = new NavigationLookupKey(NavigationSourceKind.View, typeof(string), null);
        var otherLookup = new NavigationLookupKey(NavigationSourceKind.ViewModel, typeof(string), null);
        var registration = new NavigationRegistrationException("registration");
        var resolution = new NavigationResolutionException(
            NavigationSourceKind.View,
            typeof(string),
            PaddedContract,
            [null, Contract, PaddedContract, OtherContract, OtherContract]);
        var inactiveExpression = new FilterExpression(StatusField, FilterOperator.Equals, " ", "Status");
        var activeExpression = new FilterExpression(StatusField, FilterOperator.Equals, "Open");
        var token = activeExpression.ToToken();
        var query = new SearchQueryState(" ", resultCount: 3, filters: [token]);
        var request = new PageRequest(0, PageSize, null, false, query);

        await Assert.That(lookup == sameLookup).IsTrue();
        await Assert.That(lookup != otherLookup).IsTrue();
        await Assert.That(lookup.Equals((object?)null)).IsFalse();
        await Assert.That(registration.ServiceType).IsEqualTo(typeof(object));
        await Assert.That(resolution.Contract).IsEqualTo(PaddedContract);
        await Assert.That(resolution.KnownContracts).IsEquivalentTo([null, Contract, PaddedContract, OtherContract]);
        await Assert.That(inactiveExpression.IsActive).IsFalse();
        await Assert.That(activeExpression.IsActive).IsTrue();
        await Assert.That(token.DisplayText).Contains("status");
        await Assert.That(query.ResultSummary).IsEqualTo("3 results");
        await Assert.That(request.FilterSnapshotKey).IsEqualTo(token.Key);
    }
}
