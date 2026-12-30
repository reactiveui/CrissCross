// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the immutable navigation request.</summary>
public sealed class NavigationRequestPropertyTests
{
    /// <summary>Checks a request keeps its values and drops a blank contract.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Request_NormalizesTheContract()
    {
        var inputs = Gen.Select(Gen.Enum<NavigationSourceKind>(), Generators.OptionalText, Gen.OneOf((object?)null, "parameter"), Gen.Enum<NavigationType>(), Gen.Bool, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (kind, contract, parameter, type, cancelled) = input;
            var source = new object();
            var request = new NavigationRequest(kind, source, typeof(string), contract, parameter, type, new(cancelled));
            return request.SourceKind == kind
                && ReferenceEquals(request.SourceInstance, source)
                && request.SourceKey == typeof(string)
                && request.Contract == (string.IsNullOrWhiteSpace(contract) ? null : contract)
                && ReferenceEquals(request.Parameter, parameter)
                && request.NavigationType == type
                && request.CancellationToken.IsCancellationRequested == cancelled;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a request requires its source key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullSourceKey_IsRejected()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Enum<NavigationSourceKind>(), Gen.Enum<NavigationType>(), Drawn.Of), static input =>
        {
            var (kind, type) = input;
            return Nulls.Rejected(() => _ = new NavigationRequest(kind, null, null!, null, null, type, CancellationToken.None), Nulls.SourceKey);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
