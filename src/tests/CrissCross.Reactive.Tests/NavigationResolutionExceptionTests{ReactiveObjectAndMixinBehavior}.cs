// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Reactive.Tests;

/// <summary>Tests <see cref="NavigationResolutionException"/>.</summary>
public sealed class NavigationResolutionExceptionTests
{
    /// <summary>Provides the expected number of distinct normalized contracts.</summary>
    private const int KnownContractCount = 3;

    /// <summary>Provides a shared exception message.</summary>
    private const string Message = "message";

    /// <summary>Provides the padded contract used to verify normalization.</summary>
    private const string PaddedContract = " contract ";

    /// <summary>Provides the normalized navigation contract.</summary>
    private const string Contract = "contract";

    /// <summary>Verifies navigation value objects retain normalized exception and equality details.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationValueObjects_ProjectExceptionAndLookupStates()
    {
        var inner = new InvalidOperationException("inner");
        var resolutionDefault = new NavigationResolutionException();
        var resolutionMessage = new NavigationResolutionException(Message);
        var resolutionInner = new NavigationResolutionException(Message, inner);
        var resolution = new NavigationResolutionException(
            NavigationSourceKind.View,
            typeof(RxObject),
            PaddedContract,
            [Contract, PaddedContract, null]);
        var registrationDefault = new NavigationRegistrationException();
        var registrationMessage = new NavigationRegistrationException(Message);
        var registrationInner = new NavigationRegistrationException(Message, inner);
        var registration = new NavigationRegistrationException(NavigationSourceKind.ViewModel, typeof(RxObject), PaddedContract);
        var first = new NavigationLookupKey(NavigationSourceKind.ViewModel, typeof(RxObject), Contract);
        var matching = new NavigationLookupKey(NavigationSourceKind.ViewModel, typeof(RxObject), Contract);
        var different = new NavigationLookupKey(NavigationSourceKind.View, typeof(RxObject), Contract);

        await Assert.That(resolutionDefault.SourceKey).IsEqualTo(typeof(object));
        await Assert.That(resolutionMessage.Message).IsEqualTo(Message);
        await Assert.That(resolutionInner.InnerException).IsEqualTo(inner);
        await Assert.That(resolution.Contract).IsEqualTo(PaddedContract);
        await Assert.That(resolution.KnownContracts).Count().IsEqualTo(KnownContractCount);
        await Assert.That(registrationDefault.ServiceType).IsEqualTo(typeof(object));
        await Assert.That(registrationMessage.Message).IsEqualTo(Message);
        await Assert.That(registrationInner.InnerException).IsEqualTo(inner);
        await Assert.That(registration.Contract).IsEqualTo(PaddedContract);
        await Assert.That(first == matching).IsTrue();
        await Assert.That(first != different).IsTrue();
        await Assert.That(first.Equals((object)matching)).IsTrue();
    }
}
