// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using PlotStylesDark = CrissCross.Plot.PlotStyles.Dark;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Dark</c>.</summary>
public sealed partial class DarkPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<PlotStylesDark>(PlotStylesDarkCases.ApplySettings)).IsGreaterThan(0);
}
