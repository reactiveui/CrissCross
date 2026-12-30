// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Property checks for <c>RouteNames</c>.</summary>
public sealed class RouteNamesPropertyTests
{
    /// <summary>Checks the result is the first name that is not blank.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Select_ReturnsFirstNameThatIsNotBlank()
    {
        var name = Gen.OneOf(Gen.Const((string?)null), Gen.Const((string?)string.Empty), Gen.Const((string?)" "), Gen.String.Select(static x => (string?)x));

        await Gen.Select(name, name, Gen.String[Gen.Char.AlphaNumeric, 1, 8], Drawn.Of)
            .SampleAsync(static names =>
            {
                var (hostName, controlName, fallback) = names;
                var expected = Array.Find([hostName, controlName, fallback], static x => !string.IsNullOrWhiteSpace(x));
                return Task.FromResult(RouteNames.Select(hostName, controlName, fallback) == expected);
            });
    }
}
