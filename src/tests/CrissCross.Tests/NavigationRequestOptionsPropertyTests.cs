// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the navigation request options.</summary>
public sealed class NavigationRequestOptionsPropertyTests
{
    /// <summary>Checks the options keep what they are given and start empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Options_KeepTheirValues()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Generators.OptionalText, Generators.OptionalText, Gen.Bool, Drawn.Of), static input =>
        {
            var (host, contract, cancelled) = input;
            var parameter = new object();
            var options = new NavigationRequestOptions { HostName = host, Contract = contract, Parameter = parameter, CancellationToken = new(cancelled) };
            return options.HostName == host
                && options.Contract == contract
                && ReferenceEquals(options.Parameter, parameter)
                && options.CancellationToken.IsCancellationRequested == cancelled
                && new NavigationRequestOptions() is { HostName: null, Contract: null, Parameter: null, CancellationToken.CanBeCanceled: false };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
