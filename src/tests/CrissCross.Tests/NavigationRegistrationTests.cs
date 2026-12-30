// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>NavigationRegistration</c>.</summary>
public sealed class NavigationRegistrationTests
{
    /// <summary>Verifies registration validates required factories and exposes typed public keys.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigationRegistration_RequiresFactoriesAndProjectsLookupTypes()
    {
        var registration = new NavigationRegistration<
            TestNavigationViewModel,
            TestNavigationViewModel,
            TestNavigationView,
            TestNavigationView>(
            static _ => new(),
            static _ => new());

        await Assert.That(registration.ViewModelKey).IsEqualTo(typeof(TestNavigationViewModel));
        await Assert.That(registration.ViewKey).IsEqualTo(typeof(TestNavigationView));
        await Assert.That(static () => new NavigationRegistration<
                TestNavigationViewModel,
                TestNavigationViewModel,
                TestNavigationView,
                TestNavigationView>(null!, static _ => new()))
            .Throws<ArgumentNullException>();
        await Assert.That(static () => new NavigationRegistration<
                TestNavigationViewModel,
                TestNavigationViewModel,
                TestNavigationView,
                TestNavigationView>(static _ => new(), null!))
            .Throws<ArgumentNullException>();
    }
}
