// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the duplicate registration exception.</summary>
public sealed class NavigationRegistrationExceptionPropertyTests
{
    /// <summary>Checks the exception describes the registration and keeps its message and cause.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Exception_DescribesTheRegistration()
    {
        var inputs = Gen.Select(Gen.Enum<NavigationSourceKind>(), Generators.OptionalText, Generators.RequiredText, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (kind, contract, message) = input;
            var cause = new InvalidOperationException(message);
            var shown = string.IsNullOrWhiteSpace(contract) ? "<default>" : contract;
            var registration = new NavigationRegistrationException(kind, typeof(string), contract);
            var wrapped = new NavigationRegistrationException(message, cause);
            return registration.SourceKind == kind
                && registration.ServiceType == typeof(string)
                && registration.Contract == (string.IsNullOrWhiteSpace(contract) ? null : contract)
                && registration.Message == $"A {kind} navigation registration already exists for 'System.String' with contract '{shown}'."
                && wrapped.Message == message
                && ReferenceEquals(wrapped.InnerException, cause)
                && wrapped is { ServiceType: not null, Contract: null }
                && new NavigationRegistrationException(message) is { InnerException: null } plain && plain.Message == message
                && new NavigationRegistrationException().ServiceType == typeof(object);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the registration details require a service type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullServiceType_IsRejected()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Enum<NavigationSourceKind>(), Generators.OptionalText, Drawn.Of), static input =>
        {
            var (kind, contract) = input;
            return Nulls.Rejected(() => _ = new NavigationRegistrationException(kind, null!, contract), Nulls.ServiceType);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
