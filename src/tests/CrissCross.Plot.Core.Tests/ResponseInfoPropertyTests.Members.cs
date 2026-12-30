// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ResponseInfo</c>.</summary>
public sealed class ResponseInfoPropertyTests
{
    /// <summary>Checks the two ready-made answers, and that the text names each flag that is set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RefreshAndIsPrimary_ShowInTheText()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.Bool, static (a, b) => new FlagCase(a, b)), static input =>
        {
            var info = new ResponseInfo { RefreshNeeded = input.Refresh, IsPrimary = input.Primary };
            var text = info.ToString();
            return text.Contains("[REFRESH]", StringComparison.Ordinal) == input.Refresh
                && text.Contains("[PRIMARY]", StringComparison.Ordinal) == input.Primary
                && !ResponseInfo.NoActionRequired.RefreshNeeded && !ResponseInfo.NoActionRequired.IsPrimary
                && ResponseInfo.Refresh.RefreshNeeded && !ResponseInfo.Refresh.IsPrimary;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>The two flags.</summary>
    /// <param name="Refresh">Whether to refresh.</param>
    /// <param name="Primary">Whether the answer is primary.</param>
    private readonly record struct FlagCase(bool Refresh, bool Primary);
}
