// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="StreamerUIOptions"/>.</summary>
public sealed class StreamerUIOptionsPropertyTests
{
    /// <summary>Checks each option keeps what it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Options_KeepWhatTheyAreSetTo()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(static (autoScale, manualScale, fixedPoints) =>
        {
            var options = new StreamerUIOptions { AutoScale = autoScale, ManualScale = manualScale, FixedPoints = fixedPoints };
            return options.AutoScale == autoScale && options.ManualScale == manualScale && options.FixedPoints == fixedPoints;
        });

        var usual = new StreamerUIOptions();
        await Assert.That(usual.AutoScale).IsTrue();
        await Assert.That(usual.ManualScale).IsFalse();
        await Assert.That(usual.FixedPoints).IsFalse();
    }
}
