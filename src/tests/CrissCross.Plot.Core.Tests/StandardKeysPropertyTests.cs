// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>StandardKeys</c>.</summary>
public sealed partial class StandardKeysPropertyTests
{
    /// <summary>Checks a response's answer, a button's name and the standard keys.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Answers_ButtonsAndKeys_DescribeThemselves()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.Bool, Gen.String[Gen.Char.AlphaNumeric, 1, UserActionCases.Drag], Gen.Int[0, UserActionCases.Drag], Drawn.Of), static input =>
        {
            var (refresh, primary, name, which) = input;
            var answer = new ResponseInfo { RefreshNeeded = refresh, IsPrimary = primary };
            var text = answer.ToString();
            var button = new MouseButton(name);
            Key[] keys = [StandardKeys.Down, StandardKeys.Up, StandardKeys.Left, StandardKeys.Right, StandardKeys.A, StandardKeys.Unknown];
            return answer.RefreshNeeded == refresh && answer.IsPrimary == primary
                && text.Contains("[REFRESH]", StringComparison.Ordinal) == refresh
                && text.Contains("[PRIMARY]", StringComparison.Ordinal) == primary
                && !ResponseInfo.NoActionRequired.RefreshNeeded && ResponseInfo.Refresh.RefreshNeeded && !ResponseInfo.Refresh.IsPrimary
                && button.Name == name && button.Name == name && button.ToString() == name
                && StandardKeys.IsArrowKey(keys[which]) == (which < UserActionCases.Drag - 1);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
