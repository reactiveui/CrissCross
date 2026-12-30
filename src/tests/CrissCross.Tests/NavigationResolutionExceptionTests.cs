// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>NavigationResolutionException</c>.</summary>
public sealed class NavigationResolutionExceptionTests
{
    /// <summary>Provides the primary contract used by navigation scenarios.</summary>
    private const string PrimaryContract = "primary";

    /// <summary>Provides whitespace-padded contract text for normalization scenarios.</summary>
    private const string PaddedPrimaryContract = " primary ";

    /// <summary>Provides a second contract for distinct-contract scenarios.</summary>
    private const string SecondaryContract = "secondary";

    /// <summary>Checks the cause is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InnerException_IsKept()
    {
        var inner = new InvalidOperationException("inner");
        var resolutionException = new NavigationResolutionException("resolution", inner);
        await Assert.That(resolutionException.InnerException).IsEqualTo(inner);
    }

    /// <summary>Checks each constructor, the unique known contracts and missing arguments.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepDefaultsDetailsAndUniqueContracts()
    {
        var defaultResolution = new NavigationResolutionException();
        var messageResolution = new NavigationResolutionException("message");
        var detailedResolution = new NavigationResolutionException(
            NavigationSourceKind.View,
            typeof(string),
            PaddedPrimaryContract,
            [null, PaddedPrimaryContract, PrimaryContract, SecondaryContract, SecondaryContract]);
        await Assert.That(defaultResolution.SourceKey).IsEqualTo(typeof(object));
        await Assert.That(messageResolution.KnownContracts).IsEmpty();
        await Assert.That(detailedResolution.Contract).IsEqualTo(PaddedPrimaryContract);
        await Assert.That(detailedResolution.KnownContracts).IsEquivalentTo([null, PaddedPrimaryContract, PrimaryContract, SecondaryContract]);
        await Assert.That(static () => new NavigationResolutionException(NavigationSourceKind.View, null!, null, [])).Throws<ArgumentNullException>();
        await Assert.That(static () => new NavigationResolutionException(NavigationSourceKind.View, typeof(string), null, null!)).Throws<ArgumentNullException>();
    }
}
