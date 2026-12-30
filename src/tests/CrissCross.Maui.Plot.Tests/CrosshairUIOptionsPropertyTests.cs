// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="CrosshairUIOptions"/>.</summary>
public sealed class CrosshairUIOptionsPropertyTests
{
    /// <summary>Checks the options keep what they are made with, and need a clock.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Options_KeepWhatTheyAreMadeWith()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(static (isDate, autoScale, manualScale, hasPointer) =>
        {
            using var pointer = new Signal<Coordinates>();
            var observed = hasPointer ? pointer : null;
            var options = new CrosshairUIOptions(isDate, autoScale, manualScale, observed, TimeProvider.System);
            return options.IsXAxisDateTime == isDate && options.AutoScale == autoScale && options.ManualScale == manualScale
                && ReferenceEquals(options.CoordinatesObservable, observed) && ReferenceEquals(options.TimeProvider, TimeProvider.System);
        });

        await Assert.That(static () => new CrosshairUIOptions(false, false, false, null, null!)).Throws<ArgumentNullException>();
    }
}
