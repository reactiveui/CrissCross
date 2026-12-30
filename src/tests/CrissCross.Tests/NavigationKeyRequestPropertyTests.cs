// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Checks the typed key request.</summary>
public sealed class NavigationKeyRequestPropertyTests
{
    /// <summary>Checks a request names its key type and keeps its options.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Request_NamesItsKey()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.OptionalText, static contract =>
        {
            var options = new NavigationRequestOptions { Contract = contract };
            var request = new NavigationKeyRequest<RecordingViewModel> { Options = options };
            return ReferenceEquals(request.Options, options)
                && request.Key == typeof(RecordingViewModel)
                && new NavigationKeyRequest<string>() is { Options.Contract: null } empty
                && empty.Key == typeof(string);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
