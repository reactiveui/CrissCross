// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>DateTimeManual</c>.</summary>
public sealed class DateTimeManualTests
{
    /// <summary>Checks added dates show only while they are in view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ManualDates_ShowOnlyInView()
    {
        const string Label = "Start";
        const int DaysInView = 2;
        DateTimeManual generator = new([TickGeneratorCases.FirstDay], [Label]);
        generator.AddMinor(TickGeneratorCases.FirstDay.AddDays(1));
        generator.AddMajor(TickGeneratorCases.FirstDay.AddDays(TickGeneratorCases.MaximumSteps), Label);
        var ticks = TickGeneratorCases.Regenerate(generator, new(TickGeneratorCases.FirstDay.ToOADate(), TickGeneratorCases.FirstDay.AddDays(DaysInView).ToOADate()));

        await Assert.That(ticks.Length).IsEqualTo(DaysInView);
        await Assert.That(ticks[0].IsMajor && ticks[0].Label == Label).IsTrue();
        await Assert.That(ticks[1].IsMajor).IsFalse();
        await Assert.That(TickGeneratorCases.Regenerate(new DateTimeManual(ticks), new(0, 1)).Length).IsEqualTo(0);
        await Assert.That(static () => new DateTimeManual([TickGeneratorCases.FirstDay], [])).Throws<ArgumentException>();
    }
}
