// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MouseButton</c>.</summary>
public sealed class MouseButtonPropertyTests
{
    /// <summary>Checks buttons are equal exactly when their names are, and describe themselves with the name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NameAndToString_SayWhichButton()
    {
        var checks = PropertyCheck.Holds(Gen.String[Gen.Char['a', 'z'], 1, Six], static input =>
        {
            var button = new MouseButton(input);
            return button.Name == input && button == new MouseButton(input) && button != new MouseButton($"{input}x") && button.ToString().Contains(input, StringComparison.Ordinal);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
