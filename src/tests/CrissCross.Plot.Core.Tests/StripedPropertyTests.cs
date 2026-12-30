// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Hatches;
using CrissCross.Tests;
using CsCheck;
using StripeDirection = CrissCross.Plot.Hatches.StripeDirection;
using Striped = CrissCross.Plot.Hatches.Striped;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="Striped"/>.</summary>
public sealed partial class StripedPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new Striped(),
                SettingCheck.Of<Striped, StripeDirection>(
                    nameof(Striped.StripeDirection),
                    Gen.Enum<StripeDirection>(),
                    static (owner, value) => owner.StripeDirection = value,
                    static owner => owner.StripeDirection)) > 0).IsTrue();
}
