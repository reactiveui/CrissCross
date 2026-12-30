// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Version</c>.</summary>
public sealed class VersionTests
{
    /// <summary>Checks the version numbers agree with the version text, and wrong expectations are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Version_MatchesItsText()
    {
        var parts = Array.ConvertAll(Version.VersionString.Split('-')[0].Split('.'), static part => int.Parse(part, CultureInfo.InvariantCulture));

        Version.ShouldBe(parts[0]);
        Version.ShouldBe(parts[0], parts[1]);
        Version.ShouldBe(parts[0], parts[1], parts[2]);

        await Assert.That(Drawn.Of(Version.Major, Version.Minor, Version.Build)).IsEqualTo(Drawn.Of(parts[0], parts[1], parts[2]));
        await Assert.That(Version.LongString).EndsWith(Version.VersionString);
        await Assert.That(static () => Version.ShouldBe(Version.Major + 1)).Throws<InvalidOperationException>();
        await Assert.That(static () => Version.ShouldBe(Version.Major, Version.Minor + 1)).Throws<InvalidOperationException>();
        await Assert.That(static () => Version.ShouldBe(Version.Major, Version.Minor, Version.Build + 1)).Throws<InvalidOperationException>();
    }
}
