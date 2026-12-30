// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>CsCheck properties for <see cref="PersonText"/>.</summary>
public sealed class PersonTextPropertyTests
{
    /// <summary>The first number too large to write in full.</summary>
    private const int FirstCapped = 100;

    /// <summary>A positive number is written in full up to 99 and capped above it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Badge_CapsPositiveNumbers() =>
        await Assert.That(static () => Gen.Int[1, 1000].Sample(static number =>
            PersonText.Badge(number, null) == (number < FirstCapped ? number.ToString(CultureInfo.CurrentCulture) : "99+"))).ThrowsNothing();

    /// <summary>The result is the initials given unless they are blank.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Initials_KeepsAnyThatAreNotBlank() =>
        await Assert.That(static () => Gen.Select(Gen.String[" AB"], Gen.String["CD"], Drawn.Of).Sample(static (given, fromName) =>
            PersonText.Initials(given, fromName) == (string.IsNullOrWhiteSpace(given) ? fromName : given))).ThrowsNothing();
}
