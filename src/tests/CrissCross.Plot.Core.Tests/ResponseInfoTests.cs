// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>ResponseInfo</c>.</summary>
public sealed class ResponseInfoTests
{
    /// <summary>Checks a response lists what it asks for.</summary>
    /// <param name="refresh">Whether a redraw is wanted.</param>
    /// <param name="primary">Whether the response wants the following actions too.</param>
    /// <param name="expected">The text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false, false, "PlotResponseResult")]
    [Arguments(true, false, "PlotResponseResult [REFRESH]")]
    [Arguments(false, true, "PlotResponseResult [PRIMARY]")]
    [Arguments(true, true, "PlotResponseResult [REFRESH] [PRIMARY]")]
    public async Task ResponseInfo_ListsItsFlags(bool refresh, bool primary, string expected)
    {
        var info = new ResponseInfo { RefreshNeeded = refresh, IsPrimary = primary };

        await Assert.That(info.ToString()).IsEqualTo(expected);
        await Assert.That(ResponseInfo.Refresh.RefreshNeeded).IsTrue();
        await Assert.That(ResponseInfo.NoActionRequired.RefreshNeeded).IsFalse();
    }
}
