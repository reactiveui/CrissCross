// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.UserActionCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>StandardMouseButtons</c>.</summary>
public sealed partial class StandardMouseButtonsPropertyTests
{
    /// <summary>Checks every action says where, what and when.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Actions_SayWhatHappened()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, UserActionCases.Kinds - 1], Gen.Int[0, UserActionCases.Largest], Gen.Int[0, UserActionCases.Largest], Drawn.Of), static input =>
        {
            var (which, x, y) = input;
            return Actions[which](new(x, y), DateTime.FromOADate(x + y));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
