// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the description of a subclass.</summary>
public sealed class DerivedControlXamlTypePropertyTests
{
    /// <summary>Verifies that no member name is found when the base type has no information.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetMember_WithoutBaseInformation_ReturnsNull()
    {
        var information = new DerivedControlXamlType(typeof(Uri), typeof(object), static _ => null);
        var passed = 0;
        Gen.String.Sample(
            name =>
            {
                passed++;
                return information.GetMember(name) is null;
            },
            threads: 1);

        await Assert.That(passed).IsGreaterThan(0);
    }
}
