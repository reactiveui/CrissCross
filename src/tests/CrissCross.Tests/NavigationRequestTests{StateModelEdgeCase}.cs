// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="NavigationRequest"/>.</summary>
public sealed partial class NavigationRequestTests
{
    /// <summary>Provides the navigation request parameter.</summary>
    private const int NavigationParameter = 42;

    /// <summary>Provides a contract that requires normalization.</summary>
    private const string PaddedDetailContract = " detail ";

    /// <summary>Provides the normalized detail contract.</summary>
    private const string DetailContract = "detail";

    /// <summary>Verifies navigation data objects preserve normalized contracts and diagnostic exception metadata.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigationValueObjects_NormalizeContractsAndPreserveExceptionContext()
    {
        using var cancellation = new CancellationTokenSource();
        var request = new NavigationRequest(
            NavigationSourceKind.View,
            "instance",
            typeof(NavigationRequestTests),
            PaddedDetailContract,
            NavigationParameter,
            NavigationType.Refresh,
            cancellation.Token);
        var registrationDefault = new NavigationRegistrationException();
        var registrationMessage = new NavigationRegistrationException("duplicate", new InvalidOperationException("inner"));
        var registration = new NavigationRegistrationException(NavigationSourceKind.View, typeof(string), PaddedDetailContract);
        var resolutionDefault = new NavigationResolutionException();
        var resolutionMessage = new NavigationResolutionException("missing", new InvalidOperationException("inner"));
        var resolution = new NavigationResolutionException(
            NavigationSourceKind.ViewModel,
            typeof(int),
            PaddedDetailContract,
            [null, PaddedDetailContract, DetailContract, "other"]);

        await Assert.That(request.SourceKind).IsEqualTo(NavigationSourceKind.View);
        await Assert.That(request.Contract).IsEqualTo(PaddedDetailContract);
        await Assert.That(request.Parameter).IsEqualTo(NavigationParameter);
        await Assert.That(request.CancellationToken).IsEqualTo(cancellation.Token);
        await Assert.That(registrationDefault.ServiceType).IsEqualTo(typeof(object));
        await Assert.That(registrationMessage.Message).IsEqualTo("duplicate");
        await Assert.That(registration.ServiceType).IsEqualTo(typeof(string));
        await Assert.That(registration.Contract).IsEqualTo(PaddedDetailContract);
        await Assert.That(resolutionDefault.KnownContracts).Count().IsEqualTo(0);
        await Assert.That(resolutionMessage.Message).IsEqualTo("missing");
        await Assert.That(resolution.SourceKey).IsEqualTo(typeof(int));
        await Assert.That(resolution.Contract).IsEqualTo(PaddedDetailContract);
        await Assert.That(resolution.KnownContracts).IsEquivalentTo([null, PaddedDetailContract, DetailContract, "other"]);
    }
}
