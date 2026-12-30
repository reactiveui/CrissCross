// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Version</c>.</summary>
public sealed class VersionPropertyTests
{
    /// <summary>Checks the version parts are those of the version text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Version_MatchesItsText()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, SharedUtilityMemberCases.Most], static other =>
        {
            var parts = string.Create(CultureInfo.InvariantCulture, $"{Version.Major}.{Version.Minor}.{Version.Build}");
            Version.ShouldBe(Version.Major);
            Version.ShouldBe(Version.Major, Version.Minor);
            Version.ShouldBe(Version.Major, Version.Minor, Version.Build);
            return Version.VersionString.StartsWith(parts, StringComparison.Ordinal) && Version.LongString.EndsWith(Version.VersionString, StringComparison.Ordinal)
                && SharedUtilityMemberCases.Refuses(Version.Major + other);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
