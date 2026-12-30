// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>NavigationRegistrationException</c>.</summary>
public sealed class NavigationRegistrationExceptionTests
{
    /// <summary>Provides whitespace-padded contract text for normalization scenarios.</summary>
    private const string PaddedPrimaryContract = " primary ";

    /// <summary>Checks the cause is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InnerException_IsKept()
    {
        var inner = new InvalidOperationException("inner");
        var registrationException = new NavigationRegistrationException("registration", inner);
        await Assert.That(registrationException.InnerException).IsEqualTo(inner);
    }

    /// <summary>Checks each constructor's defaults and details and rejects a missing type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepDefaultsAndDetails()
    {
        var defaultRegistration = new NavigationRegistrationException();
        var messageRegistration = new NavigationRegistrationException("message");
        var detailedRegistration = new NavigationRegistrationException(NavigationSourceKind.View, typeof(string), PaddedPrimaryContract);

        await Assert.That(defaultRegistration.ServiceType).IsEqualTo(typeof(object));
        await Assert.That(messageRegistration.SourceKind).IsEqualTo(NavigationSourceKind.ViewModel);
        await Assert.That(detailedRegistration.Contract).IsEqualTo(PaddedPrimaryContract);
        await Assert.That(detailedRegistration.Message).Contains("View navigation registration");
        await Assert.That(static () => new NavigationRegistrationException(NavigationSourceKind.View, null!, null)).Throws<ArgumentNullException>();
    }
}
